"""
Shared Blender 5.x high-detail anime character sculpting & multi-part FBX export library
for the standalone Shinjuku Showdown 3D cast overhaul (17 canon-faithful JJK characters).

Coordinate Convention (matches verified generate_r56/r78/r9_assets.py):
  Blender -Y = Character Front (Unity +Z)
  Blender +Y = Character Back  (Unity -Z)
  Blender +Z = Up              (Unity +Y)
  Export: axis_forward='-Z', axis_up='Y', bake_space_transform=True, apply_scale_options='FBX_SCALE_ALL'

Naming Convention:
  Each object is named '<Slot>__<MatKey>' where Slot is one of:
    Body, Head, ArmL, ArmR, ArmL2, ArmR2, ArmLHand, LegL, LegR
  and placed directly in that ShinjukuCharRig slot's LOCAL coordinate space around (0,0,0)
  so Unity's AttachCharParts(...) attaches every mesh at zero offset and keeps ALL animations intact!
"""
import math
import os
import bpy
import bmesh
from mathutils import Vector, Matrix, Euler

_REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
OUT_DIR = os.environ.get("SHINJUKU_MODEL_OUT", os.path.join(_REPO_ROOT, "Assets", "Resources", "Models"))
os.makedirs(OUT_DIR, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_bmesh_dict(keys):
    return {k: bmesh.new() for k in keys}


def add_tube(bm, pts_r, segs=12, cap_ends=True, rx_scale=1.0, ry_scale=1.0):
    """Lofted smooth organic tube along 3D path [(Vector, radius), ...]."""
    rings = []
    n_pts = len(pts_r)
    for idx, (pos, rad) in enumerate(pts_r):
        if idx == 0:
            tan = (pts_r[1][0] - pos).normalized()
        elif idx == n_pts - 1:
            tan = (pos - pts_r[idx - 1][0]).normalized()
        else:
            tan = (pts_r[idx + 1][0] - pts_r[idx - 1][0]).normalized()
        if tan.length < 1e-5:
            tan = Vector((0, 0, 1))
        ref = Vector((1, 0, 0)) if abs(tan.dot(Vector((1, 0, 0)))) < 0.85 else Vector((0, 1, 0))
        u = tan.cross(ref).normalized()
        v = tan.cross(u).normalized()
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            p = pos + (u * (math.cos(a) * rx_scale) + v * (math.sin(a) * ry_scale)) * max(0.003, rad)
            ring.append(bm.verts.new(p))
        rings.append(ring)
    for r in range(n_pts - 1):
        r0, r1 = rings[r], rings[r + 1]
        for s in range(segs):
            sn = (s + 1) % segs
            bm.faces.new((r0[s], r0[sn], r1[sn], r1[s]))
    if cap_ends:
        bm.faces.new(list(reversed(rings[0])))
        bm.faces.new(rings[-1])


def add_loft(bm, section_rings, cap_bottom=True, cap_top=True):
    """Loft list of vertex rings (same segment count) into a watertight sculpted form."""
    bm_rings = [[bm.verts.new(p) for p in ring] for ring in section_rings]
    segs = len(bm_rings[0])
    for i in range(len(bm_rings) - 1):
        r0, r1 = bm_rings[i], bm_rings[i + 1]
        for s in range(segs):
            sn = (s + 1) % segs
            bm.faces.new((r0[s], r0[sn], r1[sn], r1[s]))
    if cap_bottom:
        bm.faces.new(list(reversed(bm_rings[0])))
    if cap_top:
        bm.faces.new(bm_rings[-1])


def add_ellipsoid(bm, center, rx, ry, rz, segs=16, rings=10, rot_euler=(0.0, 0.0, 0.0)):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot @ Matrix.Diagonal((rx, ry, rz, 1.0))
    bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0, matrix=mat)


def add_bevel_box(bm, center, sx, sy, sz, rot_euler=(0.0, 0.0, 0.0), bevel=0.0):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot @ Matrix.Diagonal((sx, sy, sz, 1.0))
    ret = bmesh.ops.create_cube(bm, size=1.0, matrix=mat)
    if bevel > 0.0:
        verts = ret["verts"]
        edges = list({e for v in verts for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=bevel, segments=1, affect="EDGES", clamp_overlap=True)


def add_torus(bm, major_r, minor_r, major_segs=24, minor_segs=8, center=(0.0, 0.0, 0.0), rot_euler=(0.0, 0.0, 0.0), sx=1.0, sy=1.0):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    base = Matrix.Translation(center) @ rot
    rings = []
    for i in range(major_segs):
        a = (i / major_segs) * math.tau
        ca, sa = math.cos(a), math.sin(a)
        c = Vector((ca * major_r * sx, sa * major_r * sy, 0.0))
        radial = Vector((ca * sx, sa * sy, 0.0)).normalized()
        up = Vector((0.0, 0.0, 1.0))
        ring = []
        for j in range(minor_segs):
            b = (j / minor_segs) * math.tau
            p = base @ (c + (radial * math.cos(b) + up * math.sin(b)) * minor_r)
            ring.append(bm.verts.new(p))
        rings.append(ring)
    for i in range(major_segs):
        r0 = rings[i]
        r1 = rings[(i + 1) % major_segs]
        for j in range(minor_segs):
            jn = (j + 1) % minor_segs
            bm.faces.new((r0[j], r1[j], r1[jn], r0[jn]))


def add_hair_strand(bm, pts_w, segs=6):
    """Curved tapered anime hair ribbon from [(Vector, width, thickness), ...]."""
    rings = []
    n = len(pts_w)
    for i, (pos, w, th) in enumerate(pts_w):
        if i == 0:
            tan = (pts_w[1][0] - pos).normalized()
        elif i == n - 1:
            tan = (pos - pts_w[i - 1][0]).normalized()
        else:
            tan = (pts_w[i + 1][0] - pts_w[i - 1][0]).normalized()
        if tan.length < 1e-5:
            tan = Vector((0, 0, -1))
        out = Vector((pos.x, pos.y, 0.0))
        if out.length < 1e-4:
            out = Vector((0, -1, 0))
        out.normalize()
        side = tan.cross(out).normalized()
        if side.length < 1e-4:
            side = Vector((1, 0, 0))
        out = side.cross(tan).normalized()
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            # Diamond-elliptical cross section for crisp anime hair blade!
            ca, sa = math.cos(a), math.sin(a)
            p = pos + side * (ca * w) + out * (sa * th)
            ring.append(bm.verts.new(p))
        rings.append(ring)
    for i in range(n - 1):
        r0, r1 = rings[i], rings[i + 1]
        for s in range(segs):
            sn = (s + 1) % segs
            bm.faces.new((r0[s], r0[sn], r1[sn], r1[s]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])


# ---------------------------------------------------------------------------
# High-Detail Sculpted Anatomical Torso (Muscular OR Layered Clothing)
# ---------------------------------------------------------------------------
def build_sculpted_torso(bm, z_hip=0.84, z_shoulder=1.42, w_hip=0.17, w_waist=0.145, w_chest=0.225,
                         d_hip=0.115, d_waist=0.105, d_chest=0.14, muscular=False, flared_bottom=0.0,
                         segs=20, pleat_amp=0.0, pleat_count=8):
    """Sculpts a V-taper anatomical torso with pectorals/lats/abs or draped fabric pleats."""
    levels = [
        (0.00, w_hip * (1.0 + flared_bottom), d_hip * (1.0 + flared_bottom * 0.7), 0.00, 0.00),
        (0.14, w_hip * 0.96, d_hip * 0.95, 0.00, 0.00),
        (0.32, w_waist, d_waist, 0.00, 0.00),
        (0.50, w_waist * 1.12, d_waist * 1.08, 0.015 if muscular else 0.005, 0.00),
        (0.68, w_chest * 0.96, d_chest * 0.98, 0.025 if muscular else 0.010, 0.008),
        (0.84, w_chest, d_chest * 0.95, 0.022 if muscular else 0.008, 0.014),
        (0.95, w_chest * 0.86, d_chest * 0.80, 0.005, 0.010),
        (1.00, w_chest * 0.44, d_chest * 0.56, 0.00, 0.00),
    ]
    rings = []
    for t, wx, dy, pec_bump, back_bump in levels:
        z = z_hip + (z_shoulder - z_hip) * t
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            ca, sa = math.cos(a), math.sin(a)
            x = ca * wx
            y = sa * dy
            # Sculpted front pectorals / abs (front = Blender -Y, so sa < 0)
            if sa < 0.0:
                chest_lobe = math.sin(abs(ca) * math.pi)
                y -= pec_bump * chest_lobe * (-sa)
                if muscular and 0.22 <= t <= 0.58:
                    # Subtle 6-pack separation groove at x=0
                    y += 0.012 * (1.0 - abs(ca)) * (-sa)
                    y -= 0.014 * math.sin((t - 0.22) / 0.36 * math.pi * 3.0) * chest_lobe * (-sa)
            else:
                # Subtle shoulder blade / spine dip at back (+Y)
                spine_dip = math.exp(-(ca * 3.5) ** 2)
                y += back_bump * (1.0 - 0.65 * spine_dip) * sa
            if pleat_amp > 0.0 and t < 0.45:
                pf = (1.0 - t / 0.45) * pleat_amp * math.cos(a * pleat_count)
                x += ca * pf
                y += sa * pf
            ring.append(Vector((x, y, z)))
        rings.append(ring)
    add_loft(bm, rings, cap_bottom=True, cap_top=True)


def add_sculpted_collar_v(bm, z_top=1.42, z_bottom=1.08, width=0.14, y_front=-0.125, thick=0.026, wrap_back=True):
    """Crisp kimono / jacket crossover V-collar and lapel bands."""
    for side in (-1.0, 1.0):
        add_tube(bm, [
            (Vector((side * width * 0.62, y_front * 0.20, z_top + 0.02)), thick),
            (Vector((side * width * 0.72, y_front * 0.90, z_top - 0.04)), thick * 0.95),
            (Vector((side * width * 0.32, y_front * 1.12, (z_top + z_bottom) * 0.52)), thick * 0.92),
            (Vector((-side * width * 0.06, y_front * 1.08, z_bottom)), thick * 0.85),
        ], segs=8, rx_scale=1.35, ry_scale=0.62)
    if wrap_back:
        add_tube(bm, [
            (Vector((-width * 0.62, y_front * 0.20, z_top + 0.02)), thick),
            (Vector((-width * 0.45, abs(y_front) * 0.68, z_top + 0.045)), thick * 1.05),
            (Vector((0.0, abs(y_front) * 0.82, z_top + 0.055)), thick * 1.08),
            (Vector((width * 0.45, abs(y_front) * 0.68, z_top + 0.045)), thick * 1.05),
            (Vector((width * 0.62, y_front * 0.20, z_top + 0.02)), thick),
        ], segs=8, rx_scale=1.1, ry_scale=0.72)


def add_obi_sash(bm, z_center=0.92, rx=0.185, ry=0.130, height=0.14, knot_back=True):
    """Layered wrapped obi/sash belt with optional back knot."""
    for zi in (-0.34, 0.0, 0.34):
        add_torus(bm, 1.0, height * 0.26, major_segs=24, minor_segs=8,
                  center=(0.0, 0.0, z_center + zi * height), sx=rx, sy=ry)
    if knot_back:
        add_ellipsoid(bm, Vector((0.0, ry + 0.04, z_center)), 0.075, 0.048, 0.065, segs=12, rings=8)
        for side in (-1.0, 1.0):
            add_hair_strand(bm, [
                (Vector((side * 0.025, ry + 0.05, z_center - 0.01)), 0.036, 0.015),
                (Vector((side * 0.065, ry + 0.08, z_center - 0.14)), 0.042, 0.014),
                (Vector((side * 0.085, ry + 0.09, z_center - 0.26)), 0.032, 0.010),
            ], segs=6)


def add_pleated_skirt(bm, z_top=0.92, z_bot=0.64, rx_top=0.185, rx_bot=0.265, ry_top=0.125, ry_bot=0.195,
                      pleats=10, amp=0.016, open_front=False):
    """Sculpted coat hem or kimono skirt with radial pleats."""
    segs = pleats * 2
    rings = []
    for k in range(4):
        t = k / 3.0
        z = z_top + (z_bot - z_top) * t
        rx = rx_top + (rx_bot - rx_top) * t
        ry = ry_top + (ry_bot - ry_top) * t
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            if open_front:
                # Gap near -Y (a ~ 1.5*pi)
                a_mapped = -0.34 * math.pi + (s / (segs - 1)) * (1.68 * math.pi)
                ca, sa = math.cos(a_mapped), math.sin(a_mapped)
            else:
                ca, sa = math.cos(a), math.sin(a)
            pf = (amp * t) * (1.0 if (s % 2 == 0) else -1.0)
            ring.append(Vector((ca * (rx + pf), sa * (ry + pf), z)))
        rings.append(ring)
    if open_front:
        bm_rings = [[bm.verts.new(p) for p in ring] for ring in rings]
        for i in range(len(bm_rings) - 1):
            r0, r1 = bm_rings[i], bm_rings[i + 1]
            for s in range(segs - 1):
                bm.faces.new((r0[s], r0[s + 1], r1[s + 1], r1[s]))
    else:
        add_loft(bm, rings, cap_bottom=False, cap_top=True)


# ---------------------------------------------------------------------------
# High-Detail Anime Head, Jaw, Nose, Ears & Conformal Curved UV Face Plate
# ---------------------------------------------------------------------------
def build_anime_head_and_face(skin_bm, face_bm, scale=1.0, neck_len=0.14):
    """Builds sculpted anime head + jawline + subtle nose + ears + curved UV face patch."""
    segs = 22
    levels = [
        (-0.155, 0.042, 0.052, -0.050),  # sharp anime chin
        (-0.115, 0.092, 0.105, -0.036),  # jaw taper
        (-0.050, 0.128, 0.132, -0.015),  # cheeks
        (0.015,  0.140, 0.142,  0.000),  # eyes / temples
        (0.085,  0.144, 0.146,  0.006),  # brow / forehead
        (0.140,  0.120, 0.125,  0.010),  # upper cranium
        (0.172,  0.068, 0.072,  0.012),  # crown
    ]
    rings = []
    for z, rx, ry, yoff in levels:
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            ca, sa = math.cos(a), math.sin(a)
            x = ca * rx * scale
            y = (sa * ry + yoff) * scale
            # Flatter cheekbones & gently tapered jaw on front (-Y)
            if sa < 0.0 and z < -0.02:
                y += 0.012 * (-sa) * scale
            ring.append(Vector((x, y, z * scale)))
        rings.append(ring)
    add_loft(skin_bm, rings, cap_bottom=True, cap_top=True)

    # Neck column extending down to meet torso collar
    add_tube(skin_bm, [
        (Vector((0.0, 0.015 * scale, -0.09 * scale)), 0.058 * scale),
        (Vector((0.0, 0.018 * scale, -(0.10 + neck_len * 0.55) * scale)), 0.056 * scale),
        (Vector((0.0, 0.020 * scale, -(0.10 + neck_len) * scale)), 0.066 * scale),
    ], segs=12, rx_scale=0.96, ry_scale=1.04)

    # Subtle sculpted anime nose bridge
    add_tube(skin_bm, [
        (Vector((0.0, -0.142 * scale, 0.015 * scale)), 0.011 * scale),
        (Vector((0.0, -0.156 * scale, -0.028 * scale)), 0.013 * scale),
        (Vector((0.0, -0.142 * scale, -0.048 * scale)), 0.010 * scale),
    ], segs=6, rx_scale=0.72, ry_scale=1.0)

    # Left & right sculpted ears
    for side in (-1.0, 1.0):
        add_ellipsoid(skin_bm, Vector((side * 0.140 * scale, 0.008 * scale, -0.008 * scale)),
                      0.022 * scale, 0.032 * scale, 0.044 * scale, segs=10, rings=8,
                      rot_euler=(0.0, side * 0.18, -side * 0.25))

    # Conformal curved UV-mapped face patch (slightly larger & cleaner wrap for crisp mid-distance reads!)
    nu, nv = 12, 12
    half_w = 0.132 * scale
    z_min, z_max = -0.130 * scale, 0.125 * scale
    uv_layer = face_bm.loops.layers.uv.verify()
    grid = []
    for j in range(nv + 1):
        v = j / nv
        z = z_min + (z_max - z_min) * v
        w_taper = 0.62 + 0.38 * math.sin(min(1.0, v * 1.15) * math.pi * 0.5)
        if v > 0.72:
            w_taper *= 1.0 - (v - 0.72) * 0.22
        row = []
        for i in range(nu + 1):
            u = i / nu
            x = (u - 0.5) * 2.0 * half_w * w_taper
            ang_x = (u - 0.5) * 1.48
            ang_z = (v - 0.48) * 1.28
            y = -(math.cos(ang_x) * math.cos(ang_z) * 0.148 + 0.013) * scale
            if v < 0.28:
                y += (0.28 - v) * 0.032 * scale
            row.append((face_bm.verts.new(Vector((x, y, z))), u, v))
        grid.append(row)

    for j in range(nv):
        for i in range(nu):
            v00, u00, w00 = grid[j][i]
            v10, u10, w10 = grid[j][i + 1]
            v11, u11, w11 = grid[j + 1][i + 1]
            v01, u01, w01 = grid[j + 1][i]
            # Face normal pointing toward Blender -Y (outward front!)
            f = face_bm.faces.new((v00, v10, v11, v01))
            f.smooth = True
            uvs = [(u00, w00), (u10, w10), (u11, w11), (u01, w01)]
            for loop, uv in zip(f.loops, uvs):
                loop[uv_layer].uv = uv


# ---------------------------------------------------------------------------
# High-Detail Sculpted Arm + Wrist Cuff + 5-Finger Anime Hand
# ---------------------------------------------------------------------------
def build_sculpted_hand(bm, wrist_pos, side=1.0, scale=1.0, fist=False):
    """5-finger sculpted anime hand extending downward (-Z) from wrist_pos."""
    # Seat the palm securely inside the forearm cap while preserving the
    # existing finger joints, fingertips and weapon grip coordinates.
    sections = (
        (0.028, 0.032, 0.030),
        (0.000, 0.035, 0.029),
        (-0.029, 0.042, 0.030),
        (-0.057, 0.045, 0.032),
        (-0.081, 0.038, 0.029),
        (-0.098, 0.019, 0.021),
    )
    angles = [i * math.tau / 10 for i in range(10)]
    add_loft(bm, [
        [wrist_pos + Vector((rx * math.cos(a), ry * math.sin(a), z)) * scale for a in angles]
        for z, rx, ry in sections
    ])
    # 4 Fingers (index, middle, ring, pinky) slightly curled inward
    curl = 0.036 if fist else 0.016
    offsets_y = (-0.024, -0.008, 0.008, 0.022)
    lengths = (0.058, 0.066, 0.060, 0.046)
    for oy, fl in zip(offsets_y, lengths):
        base = wrist_pos + Vector((0.0, oy * scale, -0.082 * scale))
        mid = base + Vector((-side * curl * scale, 0.0, -fl * 0.55 * scale))
        tip = mid + Vector((-side * curl * 1.4 * scale, 0.0, -fl * 0.45 * scale))
        add_tube(bm, [(base, 0.011 * scale), (mid, 0.009 * scale), (tip, 0.006 * scale)], segs=6)
    # Opposable Thumb angled toward front (-Y)
    t_base = wrist_pos + Vector((0.0, -0.032 * scale, -0.038 * scale))
    t_mid = t_base + Vector((-side * 0.022 * scale, -0.026 * scale, -0.028 * scale))
    t_tip = t_mid + Vector((-side * 0.012 * scale, -0.014 * scale, -0.022 * scale))
    thumb_root = wrist_pos + Vector((0.0, -0.020 * scale, -0.038 * scale))
    add_tube(bm, [(thumb_root, 0.013 * scale), (t_mid, 0.010 * scale), (t_tip, 0.007 * scale)], segs=6)


def build_sculpted_arm(sleeve_bm, skin_bm, cuff_bm, side=1.0, length=0.48, radius=0.072,
                       sleeve_frac=0.88, flare_cuff=False, hand_bm=None, cuff_hand_bm=None, fist=False):
    """Arm starting directly inside shoulder socket (0,0,0), hanging along -Z with seamless deltoid join."""
    # Inner-bridging deltoid shoulder cap tucked cleanly into torso (zero floating gap!)
    add_ellipsoid(sleeve_bm if sleeve_frac > 0.25 else skin_bm,
                  Vector((-side * 0.035, 0.0, -0.025)), radius * 1.28, radius * 1.12, radius * 1.12, segs=12, rings=8)

    def ring(t, cloth):
        r = radius * (1.02 - 0.16 * t + 0.10 * math.sin(t * math.pi * 2.0))
        if cloth and flare_cuff and t > 0.45:
            r += (t - 0.45) * radius * 0.95
        radius_at_t = r * (1.04 if cloth else 0.86)
        if not cloth and t == 1.0:
            radius_at_t = radius * 0.54
        return Vector((side * 0.012 * t, 0.0, -t * length)), radius_at_t

    # Sampling the sleeve and forearm on the same sixths left a missing
    # section at some hems. Sample the actual hem and overlap beneath it.
    samples = [i / 6.0 for i in range(7)]
    if sleeve_frac > 0.0:
        hem = min(sleeve_frac, 0.95)
        cloth = [t for t in samples if t < hem - 0.06]
        cloth.extend((hem - min(0.026, hem * 0.5), hem))
        add_tube(sleeve_bm, [ring(t, True) for t in cloth], segs=12)
        interior = [t for t in samples if hem + 0.10 < t < 1.0]
        samples = [max(0.0, hem - 0.070), hem + 0.03] + interior + [1.0]
    add_tube(skin_bm, [ring(t, False) for t in samples], segs=10)

    wrist_pos = Vector((side * 0.012, 0.0, -length))
    target_cuff = cuff_hand_bm if cuff_hand_bm is not None else cuff_bm
    if target_cuff is not None and sleeve_frac > 0.35:
        add_torus(target_cuff, radius * 0.80, radius * 0.18, major_segs=16, minor_segs=8,
                  center=(side * 0.012, 0.0, -length * min(0.95, sleeve_frac + 0.03)))

    target_hand = hand_bm if hand_bm is not None else skin_bm
    build_sculpted_hand(target_hand, wrist_pos, side=side, scale=radius / 0.070, fist=fist)


# ---------------------------------------------------------------------------
# High-Detail Sculpted Leg (Pleated Hakama / Baggy Pants / Tailored) + Shoe
# ---------------------------------------------------------------------------
def build_sculpted_leg(pant_bm, shoe_bm, sole_bm=None, length=0.78, radius=0.088,
                       hakama=False, baggy=False, boot_height=0.14):
    """Leg starting at hip pivot (0,0,0), hanging along -Z down to sculpted footwear."""
    segs = 18 if hakama else 14
    rings = []
    n_z = 8
    for k in range(n_z):
        t = k / (n_z - 1)
        z = -t * (length - 0.11)
        if hakama:
            # Wide flaring pleated samurai hakama ending cleanly above ankle boots
            rx = radius * (1.24 + 0.34 * math.sin(t * math.pi * 0.85))
            ry = radius * (1.16 + 0.24 * math.sin(t * math.pi * 0.85))
            if t > 0.78:
                rx *= 0.74
                ry *= 0.74
        elif baggy:
            rx = radius * (1.14 + 0.22 * math.sin(t * math.pi * 0.90))
            ry = radius * (1.10 + 0.18 * math.sin(t * math.pi * 0.90))
            if t > 0.78:
                rx *= 0.68
                ry *= 0.68
        else:
            rx = radius * (1.02 - 0.34 * t + 0.08 * math.sin(t * math.pi * 2.0))
            ry = rx * 1.04
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            ca, sa = math.cos(a), math.sin(a)
            pf = (radius * 0.12 * math.sin(t * math.pi)) * (1.0 if (s % 2 == 0) else -1.0) if hakama else 0.0
            ring.append(Vector((ca * (rx + pf), sa * (ry + pf), z)))
        rings.append(ring)
    add_loft(pant_bm, rings, cap_bottom=True, cap_top=True)

    # Distinct protruding footwear sitting cleanly above ground plane
    z_foot = -length + 0.015
    sc = radius / 0.088
    # The trouser hem is at a fixed height, independent of the boot width.
    # Keep short boot shafts inside the trouser leg after subdivision.
    shaft = max(0.11, boot_height) * sc
    if shaft < 0.12:
        shaft = 0.14
    add_tube(shoe_bm, [
        (Vector((0.0, 0.0, -length + shaft)), 0.068 * sc),
        (Vector((0.0, 0.0, -length + 0.04 * sc)), 0.066 * sc),
        (Vector((0.0, -0.02 * sc, z_foot)), 0.072 * sc),
    ], segs=12)
    add_ellipsoid(shoe_bm, Vector((0.0, -0.095 * sc, z_foot + 0.004 * sc)),
                  0.074 * sc, 0.155 * sc, 0.058 * sc, segs=14, rings=8)
    s_bm = sole_bm if sole_bm is not None else shoe_bm
    add_bevel_box(s_bm, (0.0, -0.088 * sc, z_foot - 0.036 * sc),
                  0.146 * sc, 0.285 * sc, 0.030 * sc, bevel=0.006 * sc)
    add_bevel_box(s_bm, (0.0, 0.030 * sc, z_foot - 0.040 * sc),
                  0.132 * sc, 0.090 * sc, 0.028 * sc, bevel=0.005 * sc)


# ---------------------------------------------------------------------------
# Multi-Part Character FBX Exporter (preserves custom UVs on *__face!)
# ---------------------------------------------------------------------------
def apply_planar_uv(obj, uv_scale=1.2):
    mesh = obj.data
    bm = bmesh.new()
    bm.from_mesh(mesh)
    uv_layer = bm.loops.layers.uv.verify()
    for face in bm.faces:
        face.smooth = True
        n = face.normal
        ax, ay, az = abs(n.x), abs(n.y), abs(n.z)
        for loop in face.loops:
            co = loop.vert.co
            if az >= ax and az >= ay:
                u, v = co.x * uv_scale, co.y * uv_scale
            elif ax >= ay and ax >= az:
                u, v = co.y * uv_scale, co.z * uv_scale
            else:
                u, v = co.x * uv_scale, co.z * uv_scale
            loop[uv_layer].uv = (u, v)
    bm.to_mesh(mesh)
    bm.free()
    mesh.update()


def export_char_fbx(parts_dict, filename, subsurf_exclude=("face", "glow", "eye", "heart")):
    """parts_dict: {'Body__kimono': bm, 'Head__face': bm, ...} -> single multi-object FBX."""
    for o in bpy.context.selected_objects:
        o.select_set(False)

    created = []
    total_verts = 0
    total_tris = 0
    for name, bm in parts_dict.items():
        if bm is None or len(bm.verts) == 0 or len(bm.faces) == 0:
            if bm is not None:
                bm.free()
            continue
        is_face = "__face" in name
        if not is_face:
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        mesh = bpy.data.meshes.new(name + "_Mesh")
        bm.to_mesh(mesh)
        bm.free()
        obj = bpy.data.objects.new(name, mesh)
        bpy.context.collection.objects.link(obj)

        for poly in mesh.polygons:
            poly.use_smooth = True

        # Optional Subsurf for ultra-smooth silhouette on non-face organic parts (keep budget tight!)
        skip_sub = any(("__" + tag) in name for tag in subsurf_exclude)
        if not skip_sub and len(mesh.polygons) < 900:
            mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
            mod.levels = 1
            mod.render_levels = 1
            bpy.context.view_layer.objects.active = obj
            bpy.ops.object.modifier_apply(modifier=mod.name)

        if not is_face:
            apply_planar_uv(obj, uv_scale=1.2)

        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj
        created.append(obj)

        bm_cnt = bmesh.new()
        bm_cnt.from_mesh(obj.data)
        bmesh.ops.triangulate(bm_cnt, faces=bm_cnt.faces)
        total_verts += len(bm_cnt.verts)
        total_tris += len(bm_cnt.faces)
        bm_cnt.free()

    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    path = os.path.join(OUT_DIR, filename)
    bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=True,
        axis_forward="-Z",
        axis_up="Y",
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL",
        bake_space_transform=True,
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        bake_anim=False,
    )
    print(f"[CHAR_FBX] {filename:<34} parts={len(created):<2} verts={total_verts:<6} tris={total_tris}")


def export_prop_fbx(parts_dict, filename):
    """Exports a standalone prop/weapon FBX centered at its local grip/pivot."""
    export_char_fbx(parts_dict, filename, subsurf_exclude=("blade", "glow", "edge"))
