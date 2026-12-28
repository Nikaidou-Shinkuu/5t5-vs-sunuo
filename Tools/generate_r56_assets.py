"""
Standalone Blender 5.x generator for Rounds 5 & 6 FBX assets (Maki Zenin & Atsuya Kusakabe).
Exports directly into E:\1AAA\shinjuku-showdown-unity\Assets\Resources\Models\.
Run via: E:\Blender\blender.exe --background --python Tools/generate_r56_assets.py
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
    print(f"[R56_FBX] {filename:<32} verts={vert_count:<6} tris={tri_count}")


def add_tube(bm, pts_r, segs=10, cap_ends=True):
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


def add_uv_sphere(bm, center, rx, ry, rz, segs=12, rings=8):
    mat = Matrix.Translation(center) @ Matrix.Diagonal((rx, ry, rz, 1.0))
    bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0, matrix=mat)


def add_box(bm, center, sx, sy, sz, rot_euler=(0.0, 0.0, 0.0)):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot @ Matrix.Diagonal((sx, sy, sz, 1.0))
    bmesh.ops.create_cube(bm, size=1.0, matrix=mat)


def add_torus(bm, major_r, minor_r, major_segs=36, minor_segs=10, z=0.0):
    rings = []
    for i in range(major_segs):
        a = (i / major_segs) * math.tau
        ca, sa = math.cos(a), math.sin(a)
        center = Vector((ca * major_r, sa * major_r, z))
        radial = Vector((ca, sa, 0.0))
        up = Vector((0.0, 0.0, 1.0))
        ring = []
        for j in range(minor_segs):
            b = (j / minor_segs) * math.tau
            p = center + (radial * math.cos(b) + up * math.sin(b)) * minor_r
            ring.append(bm.verts.new(p))
        rings.append(ring)
    for i in range(major_segs):
        r0 = rings[i]
        r1 = rings[(i + 1) % major_segs]
        for j in range(minor_segs):
            jn = (j + 1) % minor_segs
            bm.faces.new((r0[j], r1[j], r1[jn], r0[jn]))


# ---------------------------------------------------------------------------
# 1. Maki Zenin Windswept High Ponytail Hair (facing Blender -Y -> Unity +Z)
# ---------------------------------------------------------------------------
def build_maki_hair():
    clear_scene()
    bm = bmesh.new()

    # Swept hair cap
    add_uv_sphere(bm, Vector((0.0, 0.02, 0.08)), 0.195, 0.21, 0.18, segs=16, rings=10)

    # Sharp front bangs framing face (-Y)
    for i in range(-3, 4):
        u = i / 3.0
        add_tube(bm, [
            (Vector((u * 0.13, -0.05, 0.19)), 0.036),
            (Vector((u * 0.145, -0.17, 0.10)), 0.026),
            (Vector((u * 0.155, -0.20, 0.01 - abs(u) * 0.03)), 0.010),
        ], segs=6, cap_ends=True)

    # Side locks
    for side in (-1.0, 1.0):
        add_tube(bm, [
            (Vector((side * 0.16, -0.02, 0.12)), 0.038),
            (Vector((side * 0.19, -0.10, -0.02)), 0.028),
            (Vector((side * 0.17, -0.11, -0.15)), 0.010),
        ], segs=6, cap_ends=True)

    # High ponytail knot & dynamic flowing multi-strand tail (+Y)
    add_uv_sphere(bm, Vector((0.0, 0.18, 0.20)), 0.075, 0.075, 0.075, segs=10, rings=8)
    for strand in range(-2, 3):
        su = strand / 2.0
        add_tube(bm, [
            (Vector((su * 0.03, 0.20, 0.21)), 0.055),
            (Vector((su * 0.08, 0.36, 0.26 - abs(su) * 0.04)), 0.058),
            (Vector((su * 0.14, 0.56, 0.10 - abs(su) * 0.05)), 0.045),
            (Vector((su * 0.18, 0.68, -0.16 - abs(su) * 0.06)), 0.028),
            (Vector((su * 0.20, 0.72, -0.34 - abs(su) * 0.05)), 0.010),
        ], segs=7, cap_ends=True)

    obj = new_mesh_obj("MakiHair", bm)
    add_subsurf(obj, levels=1)
    export_unity_fbx(obj, "jjk_maki_hair.fbx", uv_scale=1.6)


# ---------------------------------------------------------------------------
# 2. Split Soul Katana (释魂刀) — along +Z, iconic sculpted white fur guard
# ---------------------------------------------------------------------------
def build_maki_ssk():
    clear_scene()
    bm = bmesh.new()

    # Wrapped handle extending back (-Z)
    add_tube(bm, [
        (Vector((0.0, 0.0, -0.34)), 0.028),
        (Vector((0.0, 0.0, -0.14)), 0.026),
        (Vector((0.0, 0.0, 0.04)), 0.028),
    ], segs=10, cap_ends=True)

    # Iconic thick fluffy fur-tuft tsuba collar at z = 0.06
    add_uv_sphere(bm, Vector((0.0, 0.0, 0.06)), 0.135, 0.135, 0.068, segs=14, rings=8)
    for k in range(12):
        a = (k / 12.0) * math.tau
        ca, sa = math.cos(a), math.sin(a)
        add_tube(bm, [
            (Vector((ca * 0.11, sa * 0.11, 0.06)), 0.036),
            (Vector((ca * 0.19, sa * 0.19, 0.05 + (k % 2) * 0.025)), 0.018),
        ], segs=6, cap_ends=True)

    # Long slender slightly curved blade (~1.62m along +Z)
    blade_pts = []
    for s in range(9):
        u = s / 8.0
        z = 0.08 + u * 1.56
        y = math.sin(u * 1.15) * 0.065
        rad = 0.028 * (1.0 - u * 0.62)
        blade_pts.append((Vector((0.0, y, z)), rad))
    add_tube(bm, blade_pts, segs=6, cap_ends=True)

    # Sharp spine ridge plates along the blade edge for crisp silhouette
    for s in range(6):
        u = s / 5.5
        z = 0.22 + u * 1.24
        y = math.sin(u * 1.15) * 0.065
        add_box(bm, Vector((0.0, y, z)), 0.018, 0.068 * (1.0 - u * 0.35), 0.22)

    obj = new_mesh_obj("MakiSplitSoulKatana", bm)
    export_unity_fbx(obj, "jjk_maki_ssk.fbx", uv_scale=1.2)


# ---------------------------------------------------------------------------
# 3. Atsuya Kusakabe Uchigatana (武士太刀, along +Z)
# ---------------------------------------------------------------------------
def build_kusakabe_katana():
    clear_scene()
    bm = bmesh.new()

    # Handle (-Z)
    add_tube(bm, [
        (Vector((0.0, 0.0, -0.32)), 0.026),
        (Vector((0.0, 0.0, 0.03)), 0.024),
    ], segs=10, cap_ends=True)

    # Traditional circular tsuba guard
    bmesh.ops.create_cone(
        bm, cap_ends=True, cap_tris=False, segments=18,
        radius1=0.095, radius2=0.095, depth=0.024,
        matrix=Matrix.Translation((0.0, 0.0, 0.045))
    )

    # Curved steel blade (~1.36m along +Z)
    pts = []
    for s in range(8):
        u = s / 7.0
        z = 0.06 + u * 1.32
        y = math.sin(u * 1.05) * 0.055
        pts.append((Vector((0.0, y, z)), 0.024 * (1.0 - u * 0.65)))
    add_tube(bm, pts, segs=6, cap_ends=True)

    for s in range(5):
        u = s / 4.5
        z = 0.18 + u * 1.02
        y = math.sin(u * 1.05) * 0.055
        add_box(bm, Vector((0.0, y, z)), 0.015, 0.054 * (1.0 - u * 0.30), 0.21)

    obj = new_mesh_obj("KusakabeKatana", bm)
    export_unity_fbx(obj, "jjk_kusakabe_katana.fbx", uv_scale=1.2)


# ---------------------------------------------------------------------------
# 4. New Shadow Style Simple Domain Ring (新阴流 · 简易领域, unit radius ~1.0m)
# ---------------------------------------------------------------------------
def build_simple_domain_ring():
    clear_scene()
    bm = bmesh.new()

    add_torus(bm, major_r=1.0, minor_r=0.024, major_segs=48, minor_segs=8, z=0.04)
    add_torus(bm, major_r=0.82, minor_r=0.015, major_segs=40, minor_segs=8, z=0.035)
    add_torus(bm, major_r=0.38, minor_r=0.012, major_segs=32, minor_segs=6, z=0.03)

    # 8 cardinal talisman / iai directional notches radiating across the ring
    for i in range(8):
        a = (i / 8.0) * math.tau
        ca, sa = math.cos(a), math.sin(a)
        add_box(bm, Vector((ca * 0.91, sa * 0.91, 0.045)), 0.22, 0.032, 0.022, rot_euler=(0.0, 0.0, a))
        add_box(bm, Vector((ca * 1.05, sa * 1.05, 0.06)), 0.048, 0.048, 0.075, rot_euler=(0.0, 0.0, a))

    obj = new_mesh_obj("SimpleDomainRing", bm)
    export_unity_fbx(obj, "jjk_simple_domain_ring.fbx", uv_scale=0.6)


if __name__ == "__main__":
    build_maki_hair()
    build_maki_ssk()
    build_kusakabe_katana()
    build_simple_domain_ring()
    print("[R56_FBX] ALL 4 STANDALONE MODELS GENERATED SUCCESSFULLY!")
