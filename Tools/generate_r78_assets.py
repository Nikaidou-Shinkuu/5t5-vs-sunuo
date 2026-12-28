"""
Standalone Blender 5.x generator for Rounds 7 & 8 FBX assets (Miguel, Larue & Choso).
Exports directly into E:\\1AAA\\shinjuku-showdown-unity\\Assets\\Resources\\Models\\.
Run via: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_r78_assets.py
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


def set_smooth_and_uv(obj, uv_scale=0.8):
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


def add_subsurf(obj, levels=1):
    mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
    mod.levels = levels
    mod.render_levels = levels
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)


def new_mesh_obj(name, bm):
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    return obj


def export_unity_fbx(obj, filename, uv_scale=0.8):
    for o in bpy.context.selected_objects:
        o.select_set(False)
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    obj.name = os.path.splitext(filename)[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    set_smooth_and_uv(obj, uv_scale=uv_scale)

    bm_cnt = bmesh.new()
    bm_cnt.from_mesh(obj.data)
    bmesh.ops.triangulate(bm_cnt, faces=bm_cnt.faces)
    tri_count = len(bm_cnt.faces)
    vert_count = len(bm_cnt.verts)
    bm_cnt.free()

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
    print(f"[R78_FBX] {filename:<32} verts={vert_count:<6} tris={tri_count}")


def add_tube(bm, pts_r, segs=12, cap_ends=True):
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
            p = pos + (u * math.cos(a) + v * math.sin(a)) * max(0.004, rad)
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


def add_uv_sphere(bm, center, rx, ry, rz, segs=14, rings=10):
    mat = Matrix.Translation(center) @ Matrix.Diagonal((rx, ry, rz, 1.0))
    bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0, matrix=mat)


def add_box(bm, center, sx, sy, sz, rot_euler=(0.0, 0.0, 0.0)):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot @ Matrix.Diagonal((sx, sy, sz, 1.0))
    bmesh.ops.create_cube(bm, size=1.0, matrix=mat)


def add_torus(bm, major_r, minor_r, major_segs=32, minor_segs=10, center=(0.0, 0.0, 0.0), rot_euler=(0.0, 0.0, 0.0)):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    base = Matrix.Translation(center) @ rot
    rings = []
    for i in range(major_segs):
        a = (i / major_segs) * math.tau
        ca, sa = math.cos(a), math.sin(a)
        c = Vector((ca * major_r, sa * major_r, 0.0))
        radial = Vector((ca, sa, 0.0))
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


# ---------------------------------------------------------------------------
# 1. Larue's Spectral Giant Hand (Heart Catch ~1.6m expressive 5-finger palm)
#    Palm faces down (-Z in Blender -> -Y? Wait: Unity Y is Blender Z)
#    Exported upright with palm facing Blender -Y (Unity +Z) for slams & grabs
# ---------------------------------------------------------------------------
def build_larue_hand():
    clear_scene()
    bm = bmesh.new()

    # Wrist & spectral cuff
    add_tube(bm, [
        (Vector((0.0, 0.0, -0.78)), 0.34),
        (Vector((0.0, 0.0, -0.45)), 0.30),
        (Vector((0.0, 0.0, -0.22)), 0.36),
    ], segs=14)
    add_torus(bm, 0.37, 0.055, major_segs=24, minor_segs=8, center=(0.0, 0.0, -0.60))

    # Sculpted palm pad + slight concave cup
    add_uv_sphere(bm, Vector((0.0, 0.02, 0.16)), 0.48, 0.16, 0.44, segs=16, rings=12)
    add_uv_sphere(bm, Vector((-0.26, -0.05, 0.02)), 0.22, 0.14, 0.24, segs=12, rings=8)  # Thenar thumb mount
    add_uv_sphere(bm, Vector((0.28, -0.04, 0.08)), 0.16, 0.12, 0.28, segs=12, rings=8)   # Hypothenar pad

    # Heart relief medallion on palm center
    add_uv_sphere(bm, Vector((-0.07, -0.14, 0.19)), 0.085, 0.045, 0.095, segs=10, rings=8)
    add_uv_sphere(bm, Vector((0.07, -0.14, 0.19)), 0.085, 0.045, 0.095, segs=10, rings=8)
    add_tube(bm, [
        (Vector((0.0, -0.14, 0.02)), 0.015),
        (Vector((0.0, -0.14, 0.15)), 0.095),
    ], segs=10)

    # 4 splayed curved fingers (index, middle, ring, pinky)
    finger_specs = [
        (-0.33, 0.48, 0.72, 0.105, -0.18),  # Index
        (-0.11, 0.54, 0.84, 0.110, -0.04),  # Middle
        (0.12, 0.52, 0.76, 0.102, 0.09),    # Ring
        (0.32, 0.44, 0.58, 0.086, 0.22),    # Pinky
    ]
    for fx, fz0, flen, frad, spread in finger_specs:
        dx = math.sin(spread)
        pts = [
            (Vector((fx, 0.0, fz0)), frad),
            (Vector((fx + dx * flen * 0.36, -0.07, fz0 + flen * 0.36)), frad * 0.90),
            (Vector((fx + dx * flen * 0.72, -0.18, fz0 + flen * 0.72)), frad * 0.78),
            (Vector((fx + dx * flen, -0.30, fz0 + flen * 0.96)), frad * 0.56),
        ]
        add_tube(bm, pts, segs=10)

    # Expressive opposed thumb
    add_tube(bm, [
        (Vector((-0.38, -0.04, 0.04)), 0.125),
        (Vector((-0.58, -0.16, 0.18)), 0.112),
        (Vector((-0.72, -0.30, 0.38)), 0.094),
        (Vector((-0.78, -0.44, 0.54)), 0.068),
    ], segs=10)

    # Scale up slightly for menacing Heart Catch silhouette (~1.9m tall)
    bmesh.ops.scale(bm, vec=(1.15, 1.15, 1.15), verts=bm.verts)
    obj = new_mesh_obj("LarueHand", bm)
    add_subsurf(obj, levels=1)
    export_unity_fbx(obj, "jjk_larue_hand.fbx", uv_scale=0.65)


# ---------------------------------------------------------------------------
# 2. Miguel's Iconic Flat-Top Patterned Beret Hat + Goggles/Band (fits 0.31m head)
# ---------------------------------------------------------------------------
def build_miguel_gear():
    clear_scene()
    bm = bmesh.new()

    # Snug ribbed headband ring around forehead
    add_torus(bm, 0.175, 0.032, major_segs=28, minor_segs=10, center=(0.0, 0.0, 0.085))
    # Tilted flat-top woven beret crown
    rot = Euler((-0.14, 0.12, 0.0), "XYZ").to_matrix().to_4x4()
    crown_mat = Matrix.Translation((0.0, 0.015, 0.155)) @ rot @ Matrix.Diagonal((0.235, 0.245, 0.095, 1.0))
    bmesh.ops.create_uvsphere(bm, u_segments=24, v_segments=12, radius=1.0, matrix=crown_mat)
    # Soft upper beret brim ridge
    add_torus(bm, 0.215, 0.030, major_segs=28, minor_segs=10, center=(0.0, 0.012, 0.142), rot_euler=(-0.14, 0.12, 0.0))
    # Front woven crest button & center pip
    add_uv_sphere(bm, Vector((0.0, -0.02, 0.245)), 0.034, 0.034, 0.024, segs=12, rings=8)
    # Subtle side emblem bands (prayer rhythm charm studs)
    for i in range(8):
        a = (i / 8.0) * math.tau
        add_box(bm, (math.cos(a) * 0.205, math.sin(a) * 0.210, 0.095), 0.032, 0.032, 0.048, rot_euler=(0.0, 0.0, a))

    obj = new_mesh_obj("MiguelGear", bm)
    add_subsurf(obj, levels=1)
    export_unity_fbx(obj, "jjk_miguel_gear.fbx", uv_scale=1.6)


# ---------------------------------------------------------------------------
# 3. Choso's Iconic Dark Hair Cap + Twin Curved Upright Side Ponytails
# ---------------------------------------------------------------------------
def build_choso_hair():
    clear_scene()
    bm = bmesh.new()

    # Smooth fitted hair cap slightly above cranium
    add_uv_sphere(bm, Vector((0.0, 0.02, 0.075)), 0.172, 0.176, 0.145, segs=18, rings=12)

    # Swept messy bangs along Blender -Y (Unity +Z front)
    bangs = [
        (-0.11, -0.145, 0.095, -0.13, -0.165, -0.02),
        (-0.05, -0.162, 0.110, -0.06, -0.176, 0.01),
        (0.01, -0.165, 0.110, 0.00, -0.176, 0.00),
        (0.07, -0.158, 0.105, 0.08, -0.170, -0.01),
        (0.12, -0.142, 0.095, 0.13, -0.156, -0.03),
    ]
    for x0, y0, z0, x1, y1, z1 in bangs:
        add_tube(bm, [
            (Vector((x0, y0, z0)), 0.038),
            (Vector(((x0 + x1) * 0.5, (y0 + y1) * 0.5 - 0.01, (z0 + z1) * 0.5)), 0.028),
            (Vector((x1, y1, z1)), 0.008),
        ], segs=8)

    # Twin iconic curved upright ponytails (left & right!)
    for side in (-1.0, 1.0):
        # Hair tie band
        add_torus(bm, 0.044, 0.016, major_segs=16, minor_segs=8,
                  center=(side * 0.155, 0.02, 0.165), rot_euler=(0.0, side * 0.55, 0.0))
        # Sweeping upright horn-like ponytail
        add_tube(bm, [
            (Vector((side * 0.145, 0.02, 0.155)), 0.048),
            (Vector((side * 0.215, 0.04, 0.245)), 0.052),
            (Vector((side * 0.275, 0.06, 0.355)), 0.042),
            (Vector((side * 0.305, 0.09, 0.455)), 0.024),
            (Vector((side * 0.315, 0.11, 0.515)), 0.008),
        ], segs=10)
        # Secondary layered tail wisp
        add_tube(bm, [
            (Vector((side * 0.160, 0.03, 0.160)), 0.032),
            (Vector((side * 0.245, 0.02, 0.230)), 0.030),
            (Vector((side * 0.320, 0.03, 0.310)), 0.018),
            (Vector((side * 0.355, 0.04, 0.365)), 0.007),
        ], segs=8)

    # Back neck wisps
    for i in range(5):
        a = (i / 4.0 - 0.5) * 1.4
        add_tube(bm, [
            (Vector((math.sin(a) * 0.14, 0.14, 0.05)), 0.040),
            (Vector((math.sin(a) * 0.16, 0.18, -0.04)), 0.026),
            (Vector((math.sin(a) * 0.17, 0.19, -0.10)), 0.008),
        ], segs=7)

    obj = new_mesh_obj("ChosoHair", bm)
    add_subsurf(obj, levels=1)
    export_unity_fbx(obj, "jjk_choso_hair.fbx", uv_scale=1.5)


# ---------------------------------------------------------------------------
# 4. Choso's Sacrifice Coagulated Blood Shield Dome (~3.4m radius, open base)
# ---------------------------------------------------------------------------
def build_blood_shield_dome():
    clear_scene()
    bm = bmesh.new()

    R = 3.2
    # Main ribbed open hemisphere
    segs = 28
    rings = 10
    grid = []
    for ri in range(rings + 1):
        v = ri / rings
        elev = v * (math.pi * 0.49)
        rr = math.cos(elev) * R
        zz = math.sin(elev) * R
        row = []
        for si in range(segs):
            a = (si / segs) * math.tau
            # Organic pulsing coagulated blood ripple
            ripple = 1.0 + 0.045 * math.sin(a * 6.0 + v * 5.0)
            row.append(bm.verts.new(Vector((math.cos(a) * rr * ripple, math.sin(a) * rr * ripple, zz))))
        grid.append(row)

    for ri in range(rings):
        for si in range(segs):
            sn = (si + 1) % segs
            bm.faces.new((grid[ri][si], grid[ri][sn], grid[ri + 1][sn], grid[ri + 1][si]))

    # Crossing thick blood-vein structural ribs arching across dome
    for rib in range(6):
        ang = (rib / 6.0) * math.pi
        ca, sa = math.cos(ang), math.sin(ang)
        pts = []
        for k in range(13):
            t = (k / 12.0) * math.pi
            hr = math.cos(t) * (R * 1.02)
            hz = math.sin(t) * (R * 1.03)
            pts.append((Vector((ca * hr, sa * hr, max(0.0, hz))), 0.13))
        add_tube(bm, pts, segs=8, cap_ends=False)

    # Heavy ground anchor ring
    add_torus(bm, R * 1.01, 0.16, major_segs=32, minor_segs=8, center=(0.0, 0.0, 0.12))

    obj = new_mesh_obj("BloodShieldDome", bm)
    export_unity_fbx(obj, "jjk_blood_shield_dome.fbx", uv_scale=0.35)


if __name__ == "__main__":
    build_larue_hand()
    build_miguel_gear()
    build_choso_hair()
    build_blood_shield_dome()
    print("[R78_FBX] ALL 4 ROUND 7-8 ASSETS EXPORTED SUCCESSFULLY!")
