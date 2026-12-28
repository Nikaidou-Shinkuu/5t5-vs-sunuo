"""
Standalone Blender 5.x generator for Round 9 FBX assets (Aoi Todo & Cursed Energy Swap Rocks).
Exports directly into E:\\1AAA\\shinjuku-showdown-unity\\Assets\\Resources\\Models\\.
Run via: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_r9_assets.py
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
    print(f"[R9_FBX] {filename:<32} verts={vert_count:<6} tris={tri_count}")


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


def add_uv_sphere(bm, center, rx, ry, rz, segs=14, rings=10):
    mat = Matrix.Translation(center) @ Matrix.Diagonal((rx, ry, rz, 1.0))
    bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0, matrix=mat)


def add_box(bm, center, sx, sy, sz, rot_euler=(0.0, 0.0, 0.0)):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot @ Matrix.Diagonal((sx, sy, sz, 1.0))
    bmesh.ops.create_cube(bm, size=1.0, matrix=mat)


def add_torus(bm, major_r, minor_r, major_segs=24, minor_segs=8, center=(0.0, 0.0, 0.0), rot_euler=(0.0, 0.0, 0.0)):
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
# 1. Aoi Todo's Swept-Back Hair + Iconic Tall Topknot Bun (fits 0.32m head)
# ---------------------------------------------------------------------------
def build_todo_hair():
    clear_scene()
    bm = bmesh.new()

    # Swept-back fitted crown
    add_uv_sphere(bm, Vector((0.0, 0.025, 0.085)), 0.175, 0.180, 0.145, segs=18, rings=12)
    # Slicked-back ridge strands leading up to the topknot
    for i in range(7):
        a = (i / 6.0 - 0.5) * 1.8
        add_tube(bm, [
            (Vector((math.sin(a) * 0.145, -0.105, 0.125)), 0.032),
            (Vector((math.sin(a) * 0.095, 0.020, 0.210)), 0.030),
            (Vector((math.sin(a) * 0.045, 0.115, 0.245)), 0.022),
        ], segs=8)
    # Tight hair-tie cuff
    add_torus(bm, 0.056, 0.018, major_segs=18, minor_segs=8, center=(0.0, 0.120, 0.248), rot_euler=(-0.55, 0.0, 0.0))
    # Iconic thick curved topknot bun rising upward & flaring back
    add_tube(bm, [
        (Vector((0.0, 0.115, 0.245)), 0.058),
        (Vector((0.0, 0.165, 0.335)), 0.068),
        (Vector((0.0, 0.220, 0.415)), 0.052),
        (Vector((0.0, 0.265, 0.465)), 0.028),
        (Vector((0.0, 0.295, 0.490)), 0.010),
    ], segs=12)
    # Spiky flared bun side wisps
    for side in (-1.0, 1.0):
        add_tube(bm, [
            (Vector((side * 0.035, 0.145, 0.285)), 0.036),
            (Vector((side * 0.088, 0.205, 0.375)), 0.028),
            (Vector((side * 0.120, 0.245, 0.430)), 0.009),
        ], segs=8)

    obj = new_mesh_obj("TodoHair", bm)
    add_subsurf(obj, levels=1)
    export_unity_fbx(obj, "jjk_todo_hair.fbx", uv_scale=1.5)


# ---------------------------------------------------------------------------
# 2. Aoi Todo's Iconic Vibraslap Prosthesis (颤音琴义手)
#    Bandaged stump cuff + bent spring-steel wire + wooden chamber + metal ball
# ---------------------------------------------------------------------------
def build_todo_vibraslap():
    clear_scene()
    bm = bmesh.new()

    # Bandaged prosthetic mounting cuff on forearm stump (along -Z downward)
    add_tube(bm, [
        (Vector((0.0, 0.0, 0.10)), 0.115),
        (Vector((0.0, 0.0, -0.06)), 0.105),
        (Vector((0.0, 0.0, -0.18)), 0.095),
    ], segs=14)
    for z in (0.06, -0.02, -0.10):
        add_torus(bm, 0.112, 0.014, major_segs=20, minor_segs=8, center=(0.0, 0.0, z))

    # Iconic U-bent spring steel wire rod extending from cuff
    add_tube(bm, [
        (Vector((0.0, 0.0, -0.16)), 0.020),
        (Vector((0.0, 0.0, -0.34)), 0.018),
        (Vector((0.0, -0.10, -0.44)), 0.018),
        (Vector((0.0, -0.22, -0.42)), 0.018),
        (Vector((0.0, -0.28, -0.28)), 0.018),
        (Vector((0.0, -0.24, -0.10)), 0.018),
        (Vector((0.0, -0.18, 0.02)), 0.018),
    ], segs=10)

    # Secondary striker wire branch holding the wooden striker ball
    add_tube(bm, [
        (Vector((0.0, 0.0, -0.32)), 0.016),
        (Vector((0.0, 0.14, -0.42)), 0.016),
        (Vector((0.0, 0.24, -0.34)), 0.016),
    ], segs=10)
    # Striker ball (for slapping!)
    add_uv_sphere(bm, Vector((0.0, 0.27, -0.30)), 0.095, 0.095, 0.095, segs=16, rings=12)

    # Wooden trapezoidal resonance chamber (jaw box) at top of main wire
    add_box(bm, (0.0, -0.18, 0.08), 0.14, 0.26, 0.18, rot_euler=(0.18, 0.0, 0.0))
    add_box(bm, (0.0, -0.22, 0.16), 0.12, 0.22, 0.06, rot_euler=(0.30, 0.0, 0.0))
    # Internal rattle pin rings accent
    add_torus(bm, 0.055, 0.012, major_segs=16, minor_segs=8, center=(0.0, -0.18, 0.08), rot_euler=(0.0, math.pi * 0.5, 0.0))

    bmesh.ops.scale(bm, vec=(1.25, 1.25, 1.25), verts=bm.verts)
    obj = new_mesh_obj("TodoVibraslap", bm)
    add_subsurf(obj, levels=1)
    export_unity_fbx(obj, "jjk_todo_vibraslap.fbx", uv_scale=1.8)


# ---------------------------------------------------------------------------
# 3. Jagged Shinjuku Cursed Energy Swap Rock (~0.85m faceted rubble stone)
# ---------------------------------------------------------------------------
def build_cursed_rock():
    clear_scene()
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=2, radius=0.52)
    for v in bm.verts:
        p = v.co
        n = 1.0 + 0.24 * math.sin(p.x * 5.2 + p.z * 3.7) + 0.16 * math.cos(p.y * 6.4 - p.x * 4.1)
        v.co = Vector((p.x * n * 1.12, p.y * n * 0.94, p.z * n * 0.88 + 0.36))
    obj = new_mesh_obj("CursedRock", bm)
    export_unity_fbx(obj, "jjk_cursed_rock.fbx", uv_scale=0.9)


if __name__ == "__main__":
    build_todo_hair()
    build_todo_vibraslap()
    build_cursed_rock()
    print("[R9_FBX] ALL 3 ROUND 9 ASSETS EXPORTED SUCCESSFULLY!")
