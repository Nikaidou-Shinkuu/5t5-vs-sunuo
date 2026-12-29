"""
Shared Blender 5.x high-detail anime character sculpting & multi-part FBX export library
for the standalone Shinjuku Showdown 3D cast overhaul (High-Poly Subsurf L2 + Elbow/Knee
Deformation Rings + Baked Per-Vertex Cavity/AO).

Coordinate Convention (matches verified generate_r56/r78/r9_assets.py):
  Blender -Y = Character Front (Unity +Z)
  Blender +Y = Character Back  (Unity -Z)
  Blender +Z = Up              (Unity +Y)
  Export: axis_forward='-Z', axis_up='Y', bake_space_transform=True, apply_scale_options='FBX_SCALE_ALL'

Naming Convention:
  Each object is named '<Slot>__<MatKey>' where Slot is one of:
    Body, Head, ArmL, ArmR, ArmL2, ArmR2, ArmLHand, LegL, LegR
  and placed directly in that ShinjukuCharRig slot's LOCAL coordinate space around (0,0,0)
  so Unity's AttachCharParts(...) attaches every mesh at zero offset and builds true
  2-bone SkinnedMeshRenderer limbs seamlessly!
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


def add_tube(bm, pts_r, segs=16, cap_ends=True, rx_scale=1.0, ry_scale=1.0):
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


def add_ellipsoid(bm, center, rx, ry, rz, segs=18, rings=12, rot_euler=(0.0, 0.0, 0.0)):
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
        bmesh.ops.bevel(bm, geom=edges, offset=bevel, segments=2, affect="EDGES", clamp_overlap=True)


def add_torus(bm, major_r, minor_r, major_segs=28, minor_segs=10, center=(0.0, 0.0, 0.0), rot_euler=(0.0, 0.0, 0.0), sx=1.0, sy=1.0):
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


def add_hair_strand(bm, pts_w, segs=8):
    """Curved tapered anime hair ribbon with crisp faceted ridge from [(Vector, width, thickness), ...]."""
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
            ca, sa = math.cos(a), math.sin(a)
            # Subtle diamond-crest ridge along front face of each anime hair blade
            crest = 1.15 if sa > 0.6 else 1.0
            p = pos + side * (ca * w) + out * (sa * th * crest)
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
# High-Detail Sculpted Anatomical Torso (Muscular OR Layered Clothing Folds)
# ---------------------------------------------------------------------------
def build_sculpted_torso(bm, z_hip=0.84, z_shoulder=1.42, w_hip=0.17, w_waist=0.145, w_chest=0.225,
                         d_hip=0.115, d_waist=0.105, d_chest=0.14, muscular=False, flared_bottom=0.0,
                         segs=28, pleat_amp=0.0, pleat_count=8):
    """Sculpts a high-res V-taper anatomical torso with clavicles/pecs/abs or natural draped cloth folds."""
    segs = max(segs, 26)
    levels = [
        (0.00, w_hip * (1.0 + flared_bottom), d_hip * (1.0 + flared_bottom * 0.7), 0.000, 0.000),
        (0.09, w_hip * (0.98 + flared_bottom * 0.45), d_hip * (0.97 + flared_bottom * 0.35), 0.002, 0.002),
        (0.20, w_hip * 0.94, d_hip * 0.93, 0.003, 0.004),
        (0.32, w_waist, d_waist, 0.005, 0.005),
        (0.44, w_waist * 1.07, d_waist * 1.05, 0.012 if muscular else 0.006, 0.006),
        (0.56, w_waist * 1.18, d_waist * 1.12, 0.020 if muscular else 0.009, 0.009),
        (0.68, w_chest * 0.95, d_chest * 0.99, 0.030 if muscular else 0.013, 0.012),
        (0.78, w_chest * 1.00, d_chest * 0.98, 0.028 if muscular else 0.012, 0.016),
        (0.86, w_chest * 0.99, d_chest * 0.93, 0.018 if muscular else 0.009, 0.016),
        (0.92, w_chest * 0.88, d_chest * 0.82, 0.010 if muscular else 0.006, 0.012),
        (0.97, w_chest * 0.66, d_chest * 0.68, 0.004, 0.006),
        (1.00, w_chest * 0.42, d_chest * 0.54, 0.000, 0.000),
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
            if sa < 0.0:
                chest_lobe = math.sin(abs(ca) * math.pi)
                y -= pec_bump * chest_lobe * (-sa)
                if muscular:
                    # Crisp sternum separation & lower pectoral shelf
                    if 0.60 <= t <= 0.86:
                        sternum = math.exp(-(ca * 6.0) ** 2)
                        y += 0.014 * sternum * (-sa)
                    # Sculpted 6-pack & oblique contours
                    if 0.20 <= t <= 0.58:
                        mid_groove = math.exp(-(ca * 7.5) ** 2)
                        y += 0.013 * mid_groove * (-sa)
                        y -= 0.016 * math.sin((t - 0.20) / 0.38 * math.pi * 3.0) * chest_lobe * (-sa)
                    # Clavicle collar ridge
                    if 0.87 <= t <= 0.95:
                        clav = math.sin(abs(ca) * math.pi) * (1.0 - abs(t - 0.91) / 0.045)
                        y -= 0.011 * max(0.0, clav) * (-sa)
                else:
                    # Subtle diagonal/vertical tailored fabric tension folds on clothed torsos
                    fold = 0.0055 * math.sin(a * 5.0 + t * 2.4) * math.sin(t * math.pi)
                    y += fold * (-sa)
                    x += fold * ca * 0.6
            else:
                spine_dip = math.exp(-(ca * 4.2) ** 2)
                y += back_bump * (1.0 - 0.72 * spine_dip) * sa
                if not muscular:
                    bfold = 0.005 * math.cos(a * 4.0 - t * 2.0) * math.sin(t * math.pi)
                    y += bfold * sa
            if pleat_amp > 0.0 and t < 0.48:
                pf = (1.0 - t / 0.48) * pleat_amp * math.cos(a * pleat_count)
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
            (Vector((side * width * 0.54, y_front * 1.06, z_top * 0.68 + z_bottom * 0.32)), thick * 0.93),
            (Vector((side * width * 0.28, y_front * 1.12, (z_top + z_bottom) * 0.50)), thick * 0.92),
            (Vector((-side * width * 0.06, y_front * 1.08, z_bottom)), thick * 0.85),
        ], segs=10, rx_scale=1.35, ry_scale=0.62)
    if wrap_back:
        add_tube(bm, [
            (Vector((-width * 0.62, y_front * 0.20, z_top + 0.02)), thick),
            (Vector((-width * 0.45, abs(y_front) * 0.68, z_top + 0.045)), thick * 1.05),
            (Vector((0.0, abs(y_front) * 0.82, z_top + 0.055)), thick * 1.08),
            (Vector((width * 0.45, abs(y_front) * 0.68, z_top + 0.045)), thick * 1.05),
            (Vector((width * 0.62, y_front * 0.20, z_top + 0.02)), thick),
        ], segs=10, rx_scale=1.1, ry_scale=0.72)


def add_obi_sash(bm, z_center=0.92, rx=0.185, ry=0.130, height=0.14, knot_back=True):
    """Layered wrapped obi/sash belt with optional back knot."""
    for zi in (-0.36, 0.0, 0.36):
        add_torus(bm, 1.0, height * 0.26, major_segs=28, minor_segs=10,
                  center=(0.0, 0.0, z_center + zi * height), sx=rx, sy=ry)
    if knot_back:
        add_ellipsoid(bm, Vector((0.0, ry + 0.04, z_center)), 0.075, 0.048, 0.065, segs=14, rings=10)
        for side in (-1.0, 1.0):
            add_hair_strand(bm, [
                (Vector((side * 0.025, ry + 0.05, z_center - 0.01)), 0.036, 0.015),
                (Vector((side * 0.065, ry + 0.08, z_center - 0.14)), 0.042, 0.014),
                (Vector((side * 0.085, ry + 0.09, z_center - 0.26)), 0.032, 0.010),
            ], segs=8)


def add_pleated_skirt(bm, z_top=0.92, z_bot=0.64, rx_top=0.185, rx_bot=0.265, ry_top=0.125, ry_bot=0.195,
                      pleats=12, amp=0.018, open_front=False):
    """Sculpted coat hem or kimono skirt with radial pleats and smooth vertical drape."""
    segs = pleats * 2
    rings = []
    for k in range(6):
        t = k / 5.0
        z = z_top + (z_bot - z_top) * t
        ease = t * (0.85 + 0.15 * t)
        rx = rx_top + (rx_bot - rx_top) * ease
        ry = ry_top + (ry_bot - ry_top) * ease
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            if open_front:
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
# High-Detail Anime Head, Jaw, Nose, Ears & Conformal 20x20 UV Face Plate
# ---------------------------------------------------------------------------
def build_anime_head_and_face(skin_bm, face_bm, scale=1.0, neck_len=0.14):
    """Builds sculpted 32-seg anime head + sharp jawline + cheekbones + nose + helix ears + 20x20 curved UV face patch."""
    segs = 32
    levels = [
        (-0.158, 0.036, 0.048, -0.054),  # sharp anime chin tip
        (-0.130, 0.078, 0.092, -0.044),  # lower jaw curve
        (-0.095, 0.110, 0.118, -0.030),  # jaw corner / lower lip level
        (-0.055, 0.128, 0.133, -0.016),  # cheeks / malar arch
        (-0.015, 0.138, 0.140, -0.005),  # under-eye / upper cheek
        (0.022,  0.141, 0.143,  0.001),  # eye / temple plane
        (0.062,  0.144, 0.147,  0.004),  # brow ridge overhang
        (0.105,  0.138, 0.142,  0.008),  # forehead dome
        (0.145,  0.114, 0.120,  0.011),  # upper cranium
        (0.175,  0.060, 0.064,  0.012),  # crown
    ]
    rings = []
    for z, rx, ry, yoff in levels:
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            ca, sa = math.cos(a), math.sin(a)
            x = ca * rx * scale
            y = (sa * ry + yoff) * scale
            if sa < 0.0:
                # Subtle anime jawline taper & sculpted cheekbone prominence
                if z < -0.02:
                    y += 0.013 * (-sa) * scale
                if -0.06 <= z <= -0.01:
                    cheek = math.sin(abs(ca) * math.pi)
                    y -= 0.006 * cheek * (-sa) * scale
                if 0.05 <= z <= 0.08:
                    # Slight brow arch prominence
                    y -= 0.005 * (-sa) * scale
            ring.append(Vector((x, y, z * scale)))
        rings.append(ring)
    add_loft(skin_bm, rings, cap_bottom=True, cap_top=True)

    # Sculpted neck with sternocleidomastoid taper into torso
    add_tube(skin_bm, [
        (Vector((0.0, 0.015 * scale, -0.085 * scale)), 0.057 * scale),
        (Vector((0.0, 0.017 * scale, -(0.095 + neck_len * 0.35) * scale)), 0.054 * scale),
        (Vector((0.0, 0.019 * scale, -(0.100 + neck_len * 0.72) * scale)), 0.058 * scale),
        (Vector((0.0, 0.020 * scale, -(0.100 + neck_len) * scale)), 0.068 * scale),
    ], segs=16, rx_scale=0.96, ry_scale=1.04)

    # Refined sculpted anime nose bridge + delicate nostril wings
    add_tube(skin_bm, [
        (Vector((0.0, -0.141 * scale, 0.020 * scale)), 0.010 * scale),
        (Vector((0.0, -0.153 * scale, -0.010 * scale)), 0.011 * scale),
        (Vector((0.0, -0.158 * scale, -0.030 * scale)), 0.013 * scale),
        (Vector((0.0, -0.143 * scale, -0.048 * scale)), 0.009 * scale),
    ], segs=8, rx_scale=0.68, ry_scale=1.0)
    for side in (-1.0, 1.0):
        add_ellipsoid(skin_bm, Vector((side * 0.011 * scale, -0.146 * scale, -0.036 * scale)),
                      0.008 * scale, 0.007 * scale, 0.006 * scale, segs=8, rings=6)

    # Sculpted left & right anime ears with helix rim + lobe
    for side in (-1.0, 1.0):
        add_ellipsoid(skin_bm, Vector((side * 0.141 * scale, 0.008 * scale, -0.006 * scale)),
                      0.021 * scale, 0.032 * scale, 0.046 * scale, segs=14, rings=10,
                      rot_euler=(0.0, side * 0.18, -side * 0.25))
        add_ellipsoid(skin_bm, Vector((side * 0.136 * scale, 0.004 * scale, -0.044 * scale)),
                      0.014 * scale, 0.018 * scale, 0.018 * scale, segs=10, rings=8)

    # High-res 20x20 conformal curved UV-mapped face patch (flush with cranium, crisp 1024 face tex!)
    nu, nv = 20, 20
    half_w = 0.133 * scale
    z_min, z_max = -0.132 * scale, 0.126 * scale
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
            y = -(math.cos(ang_x) * math.cos(ang_z) * 0.1485 + 0.0135) * scale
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
            f = face_bm.faces.new((v00, v10, v11, v01))
            f.smooth = True
            uvs = [(u00, w00), (u10, w10), (u11, w11), (u01, w01)]
            for loop, uv in zip(f.loops, uvs):
                loop[uv_layer].uv = uv


# ---------------------------------------------------------------------------
# High-Detail Sculpted Arm (Elbow Deformation Rings) + 5-Finger Knuckle Hand
# ---------------------------------------------------------------------------
def build_sculpted_hand(bm, wrist_pos, side=1.0, scale=1.0, fist=False):
    """5-finger sculpted anime hand with knuckle ridge extending downward (-Z) from wrist_pos."""
    sections = (
        (0.028, 0.033, 0.031),
        (0.000, 0.036, 0.029),
        (-0.028, 0.043, 0.031),
        (-0.056, 0.047, 0.034),
        (-0.076, 0.044, 0.033),
        (-0.090, 0.032, 0.027),
        (-0.100, 0.018, 0.020),
    )
    angles = [i * math.tau / 14 for i in range(14)]
    add_loft(bm, [
        [wrist_pos + Vector((rx * math.cos(a), ry * math.sin(a), z)) * scale for a in angles]
        for z, rx, ry in sections
    ])
    # 4 Articulated 3-segment Fingers (index, middle, ring, pinky) + knuckle bumps
    curl = 0.038 if fist else 0.018
    offsets_y = (-0.024, -0.008, 0.008, 0.022)
    lengths = (0.059, 0.067, 0.061, 0.047)
    for oy, fl in zip(offsets_y, lengths):
        base = wrist_pos + Vector((0.0, oy * scale, -0.082 * scale))
        knuckle = wrist_pos + Vector((side * 0.008 * scale, oy * scale, -0.080 * scale))
        add_ellipsoid(bm, knuckle, 0.012 * scale, 0.010 * scale, 0.010 * scale, segs=8, rings=6)
        p1 = base + Vector((-side * curl * 0.65 * scale, 0.0, -fl * 0.42 * scale))
        p2 = p1 + Vector((-side * curl * 1.15 * scale, 0.0, -fl * 0.34 * scale))
        tip = p2 + Vector((-side * curl * 1.35 * scale, 0.0, -fl * 0.24 * scale))
        add_tube(bm, [
            (base, 0.0115 * scale),
            (p1, 0.0100 * scale),
            (p2, 0.0082 * scale),
            (tip, 0.0058 * scale),
        ], segs=8)
    # Opposable Thumb angled toward front (-Y)
    thumb_root = wrist_pos + Vector((0.0, -0.020 * scale, -0.038 * scale))
    t_mid = wrist_pos + Vector((-side * 0.022 * scale, -0.056 * scale, -0.066 * scale))
    t_tip = t_mid + Vector((-side * 0.014 * scale, -0.016 * scale, -0.024 * scale))
    add_tube(bm, [(thumb_root, 0.0135 * scale), (t_mid, 0.0105 * scale), (t_tip, 0.0072 * scale)], segs=8)


def build_sculpted_arm(sleeve_bm, skin_bm, cuff_bm, side=1.0, length=0.48, radius=0.072,
                       sleeve_frac=0.88, flare_cuff=False, hand_bm=None, cuff_hand_bm=None, fist=False):
    """Arm starting directly inside shoulder socket (0,0,0), hanging along -Z with elbow deformation rings."""
    add_ellipsoid(sleeve_bm if sleeve_frac > 0.25 else skin_bm,
                  Vector((-side * 0.035, 0.0, -0.025)), radius * 1.28, radius * 1.12, radius * 1.12, segs=16, rings=10)

    def ring(t, cloth):
        # Bicep fullness around t=0.28, slight elbow articulation cinch at t=0.49, forearm brachioradialis at t=0.65
        bicep = 0.08 * math.exp(-((t - 0.26) / 0.14) ** 2)
        forearm = 0.07 * math.exp(-((t - 0.64) / 0.15) ** 2)
        elbow_crease = -0.045 * math.exp(-((t - 0.49) / 0.06) ** 2)
        r = radius * (1.00 - 0.20 * t + bicep + forearm + elbow_crease)
        if cloth and flare_cuff and t > 0.45:
            r += (t - 0.45) * radius * 0.95
        radius_at_t = r * (1.05 if cloth else 0.87)
        if not cloth and t == 1.0:
            radius_at_t = radius * 0.54
        return Vector((side * 0.012 * t, 0.0, -t * length)), radius_at_t

    # Dense longitudinal samples with 4 rings concentrated across the elbow bend zone (t=0.40..0.58)
    samples = [0.0, 0.12, 0.24, 0.34, 0.41, 0.46, 0.51, 0.56, 0.65, 0.76, 0.88, 1.0]
    if sleeve_frac > 0.0:
        hem = min(sleeve_frac, 0.95)
        cloth = [t for t in samples if t < hem - 0.045]
        cloth.extend((hem - min(0.026, hem * 0.5), hem))
        add_tube(sleeve_bm, [ring(t, True) for t in cloth], segs=18)
        interior = [t for t in samples if hem + 0.06 < t < 1.0]
        skin_samples = [max(0.0, hem - 0.070), hem + 0.02] + interior + [1.0]
    else:
        skin_samples = samples
    add_tube(skin_bm, [ring(t, False) for t in skin_samples], segs=16)

    wrist_pos = Vector((side * 0.012, 0.0, -length))
    target_cuff = cuff_hand_bm if cuff_hand_bm is not None else cuff_bm
    if target_cuff is not None and sleeve_frac > 0.35:
        add_torus(target_cuff, radius * 0.80, radius * 0.18, major_segs=20, minor_segs=10,
                  center=(side * 0.012, 0.0, -length * min(0.95, sleeve_frac + 0.03)))

    target_hand = hand_bm if hand_bm is not None else skin_bm
    build_sculpted_hand(target_hand, wrist_pos, side=side, scale=radius / 0.070, fist=fist)


# ---------------------------------------------------------------------------
# High-Detail Sculpted Leg (Knee Deformation Rings + Folds) + Multi-Part Boot
# ---------------------------------------------------------------------------
def build_sculpted_leg(pant_bm, shoe_bm, sole_bm=None, length=0.78, radius=0.088,
                       hakama=False, baggy=False, boot_height=0.14):
    """Leg starting at hip pivot (0,0,0), hanging along -Z with dense knee deformation rings & detailed footwear."""
    segs = 22 if hakama else 18
    t_vals = [0.0, 0.10, 0.22, 0.34, 0.43, 0.49, 0.54, 0.59, 0.65, 0.73, 0.81, 0.88, 0.94, 0.98, 1.0]
    rings = []
    for t in t_vals:
        z = -t * (length - 0.11)
        if hakama:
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
            # Sculpted quad & calf curves with subtle knee articulation contour
            quad = 0.08 * math.exp(-((t - 0.24) / 0.18) ** 2)
            calf = 0.09 * math.exp(-((t - 0.74) / 0.14) ** 2)
            knee_cinch = -0.04 * math.exp(-((t - 0.53) / 0.07) ** 2)
            rx = radius * (1.00 - 0.34 * t + quad + calf + knee_cinch)
            ry = rx * 1.05
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            ca, sa = math.cos(a), math.sin(a)
            pf = (radius * 0.13 * math.sin(t * math.pi)) * (1.0 if (s % 2 == 0) else -1.0) if hakama else 0.0
            # Subtle knee cloth fold creases on front & back of trousers
            knee_fold = 0.0045 * math.cos(a * 3.0) * math.exp(-((t - 0.53) / 0.09) ** 2) if not hakama else 0.0
            ring.append(Vector((ca * (rx + pf + knee_fold), sa * (ry + pf + knee_fold), z)))
        rings.append(ring)
    add_loft(pant_bm, rings, cap_bottom=True, cap_top=True)

    # Multi-part sculpted footwear (boot shaft + collar cuff + vamp + grooved welt sole + heel)
    z_foot = -length + 0.015
    sc = radius / 0.088
    shaft = max(0.11, boot_height) * sc
    if shaft < 0.12:
        shaft = 0.14
    add_tube(shoe_bm, [
        (Vector((0.0, 0.0, -length + shaft)), 0.068 * sc),
        (Vector((0.0, 0.0, -length + shaft * 0.55)), 0.065 * sc),
        (Vector((0.0, 0.0, -length + 0.04 * sc)), 0.067 * sc),
        (Vector((0.0, -0.02 * sc, z_foot)), 0.072 * sc),
    ], segs=16)
    add_torus(shoe_bm, 0.068 * sc, 0.012 * sc, major_segs=16, minor_segs=8,
              center=(0.0, 0.0, -length + shaft - 0.012 * sc))
    add_ellipsoid(shoe_bm, Vector((0.0, -0.095 * sc, z_foot + 0.004 * sc)),
                  0.074 * sc, 0.155 * sc, 0.058 * sc, segs=16, rings=10)
    s_bm = sole_bm if sole_bm is not None else shoe_bm
    add_bevel_box(s_bm, (0.0, -0.088 * sc, z_foot - 0.036 * sc),
                  0.148 * sc, 0.288 * sc, 0.032 * sc, bevel=0.006 * sc)
    add_bevel_box(s_bm, (0.0, 0.030 * sc, z_foot - 0.041 * sc),
                  0.134 * sc, 0.092 * sc, 0.030 * sc, bevel=0.005 * sc)


# ---------------------------------------------------------------------------
# Planar UV + Per-Vertex Cavity & Ambient Occlusion Baker + FBX Exporter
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


def bake_vertex_cavity_ao(obj, strength=1.45, min_ao=0.44):
    """Bakes scale-invariant Laplacian crease concavity + subtle downward AO into mesh 'Col' vertex colors."""
    mesh = obj.data
    if len(mesh.vertices) == 0 or len(mesh.polygons) == 0:
        return
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bm.verts.ensure_lookup_table()
    bm.normal_update()

    vert_ao = [1.0] * len(bm.verts)
    for idx, v in enumerate(bm.verts):
        edges = v.link_edges
        if not edges:
            continue
        avg_nb = Vector((0.0, 0.0, 0.0))
        edge_len_sum = 0.0
        for e in edges:
            other = e.other_vert(v)
            avg_nb += other.co
            edge_len_sum += (other.co - v.co).length
        n_nb = len(edges)
        avg_nb /= n_nb
        avg_len = max(edge_len_sum / n_nb, 1e-4)
        # Positive concavity when neighbor ring wraps forward of vertex along normal (creases, pleats, armpits)
        concavity = (avg_nb - v.co).dot(v.normal) / avg_len
        ao_cavity = 1.0 - max(0.0, concavity) * strength
        # Gentle underside ambient shadow (under chin, lapels, skirt hems, soles)
        ao_hemi = 0.88 + 0.12 * max(-0.5, min(1.0, v.normal.z))
        vert_ao[idx] = max(min_ao, min(1.0, ao_cavity * ao_hemi))

    bm.free()

    if "Col" in mesh.color_attributes:
        mesh.color_attributes.remove(mesh.color_attributes["Col"])
    col_attr = mesh.color_attributes.new(name="Col", type="BYTE_COLOR", domain="CORNER")
    data = col_attr.data
    loops = mesh.loops
    for poly in mesh.polygons:
        for li in poly.loop_indices:
            a = vert_ao[loops[li].vertex_index]
            data[li].color = (a, a, a, 1.0)
    mesh.update()


def export_char_fbx(parts_dict, filename, subsurf_exclude=("face", "glow", "eye", "heart"), bake_ao=True):
    """parts_dict: {'Body__kimono': bm, 'Head__face': bm, ...} -> single multi-object FBX with Subsurf L2 & Vertex AO."""
    for o in bpy.context.selected_objects:
        o.select_set(False)

    created = []
    total_verts = 0
    total_tris = 0
    ao_skip_tags = ("face", "glow", "eye", "heart", "emissive", "visor")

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

        # Balanced anime-console Catmull-Clark Subdivision:
        # Level 2 on hero Body/Head silhouette parts (<440 base polys), Level 1 on dense multi-ring limbs/hands/hair
        skip_sub = any(("__" + tag) in name for tag in subsurf_exclude)
        poly_cnt = len(mesh.polygons)
        is_limb_slot = name.startswith(("Arm", "Leg"))
        if not skip_sub and poly_cnt < 2600:
            sub_lvl = 2 if (not is_limb_slot and poly_cnt < 440) else 1
            mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
            mod.levels = sub_lvl
            mod.render_levels = sub_lvl
            bpy.context.view_layer.objects.active = obj
            bpy.ops.object.modifier_apply(modifier=mod.name)

        if not is_face:
            apply_planar_uv(obj, uv_scale=1.2)

        if bake_ao and not any(("__" + tag) in name for tag in ao_skip_tags):
            bake_vertex_cavity_ao(obj)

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
        colors_type="SRGB",
        add_leaf_bones=False,
        bake_anim=False,
    )
    print(f"[CHAR_FBX] {filename:<34} parts={len(created):<2} verts={total_verts:<6} tris={total_tris}")


def export_prop_fbx(parts_dict, filename):
    """Exports a standalone prop/weapon FBX centered at its local grip/pivot."""
    export_char_fbx(parts_dict, filename, subsurf_exclude=("blade", "glow", "edge"))
