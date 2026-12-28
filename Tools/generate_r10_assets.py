"""
Standalone Blender 5.x generator for Round 10 FBX assets (Inumaki's Cursed Speech Recorder & Basketball Domain Dome).
Exports directly into E:\\1AAA\\shinjuku-showdown-unity\\Assets\\Resources\\Models\\.
Run via: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_r10_assets.py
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


def set_smooth_and_uv(obj, uv_scale=1.0):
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


def export_unity_fbx(obj, filename, uv_scale=1.0, recalc_normals=True):
    for o in bpy.context.selected_objects:
        o.select_set(False)
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    obj.name = os.path.splitext(filename)[0]
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if recalc_normals:
        set_smooth_and_uv(obj, uv_scale=uv_scale)
    else:
        mesh = obj.data
        bm = bmesh.new()
        bm.from_mesh(mesh)
        uv_layer = bm.loops.layers.uv.verify()
        for face in bm.faces:
            face.smooth = True
            for loop in face.loops:
                co = loop.vert.co
                loop[uv_layer].uv = (co.x * uv_scale, co.y * uv_scale)
        bm.to_mesh(mesh)
        bm.free()
        mesh.update()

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
    print(f"[R10_FBX] {filename:<32} verts={vert_count:<6} tris={tri_count}")


def add_box(bm, center, sx, sy, sz, rot_euler=(0.0, 0.0, 0.0), bevel=0.0):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot @ Matrix.Diagonal((sx, sy, sz, 1.0))
    ret = bmesh.ops.create_cube(bm, size=1.0, matrix=mat)
    if bevel > 0.0:
        verts = ret["verts"]
        edges = list({e for v in verts for e in v.link_edges})
        bmesh.ops.bevel(bm, geom=edges, offset=bevel, segments=2, affect="EDGES", clamp_overlap=True)


def add_cyl(bm, center, radius, depth, segs=18, rot_euler=(0.0, 0.0, 0.0)):
    rot = Euler(rot_euler, "XYZ").to_matrix().to_4x4()
    mat = Matrix.Translation(center) @ rot
    bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segs,
        radius1=radius,
        radius2=radius,
        depth=depth,
        matrix=mat,
    )


def add_torus(bm, major_r, minor_r, major_segs=32, minor_segs=8, center=(0.0, 0.0, 0.0), rot_euler=(0.0, 0.0, 0.0)):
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
# 1. Inumaki Toge's Cursed Speech Retro Cassette Recorder
# ---------------------------------------------------------------------------
def build_inumaki_recorder():
    clear_scene()
    bm = bmesh.new()

    # Main beveled retro handheld cassette recorder body
    add_box(bm, (0.0, 0.0, 0.0), 0.34, 0.14, 0.56, bevel=0.022)
    # Recessed dual-reel cassette window frame on front (-Y)
    add_box(bm, (0.0, -0.072, 0.08), 0.26, 0.025, 0.22, bevel=0.008)
    for sx in (-0.072, 0.072):
        add_torus(bm, 0.044, 0.011, major_segs=18, minor_segs=8, center=(sx, -0.084, 0.08), rot_euler=(math.pi * 0.5, 0.0, 0.0))
        add_cyl(bm, (sx, -0.082, 0.08), 0.024, 0.02, segs=12, rot_euler=(math.pi * 0.5, 0.0, 0.0))

    # Recessed speaker grille bars on lower front
    for i in range(5):
        z = -0.09 - i * 0.036
        add_box(bm, (0.0, -0.072, z), 0.22, 0.018, 0.016, bevel=0.004)

    # Top cassette control keys (Play, Rec, Stop, Fwd, Rew)
    for idx, bx in enumerate((-0.11, -0.055, 0.0, 0.055, 0.11)):
        h = 0.055 if idx == 1 else 0.042
        add_box(bm, (bx, 0.0, 0.28 + h * 0.5), 0.042, 0.085, h, bevel=0.006)

    # Side volume dial & lanyard strap loop
    add_cyl(bm, (0.175, 0.0, 0.14), 0.034, 0.026, segs=16, rot_euler=(0.0, math.pi * 0.5, 0.0))
    add_torus(bm, 0.042, 0.009, major_segs=18, minor_segs=8, center=(-0.18, 0.0, -0.18), rot_euler=(0.0, math.pi * 0.5, 0.0))

    # Floating concentric Cursed Speech sonic wave rings projecting outward
    add_torus(bm, 0.42, 0.016, major_segs=32, minor_segs=8, center=(0.0, -0.20, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))
    add_torus(bm, 0.58, 0.012, major_segs=36, minor_segs=8, center=(0.0, -0.34, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))

    bmesh.ops.scale(bm, vec=(1.35, 1.35, 1.35), verts=bm.verts)
    obj = new_mesh_obj("InumakiRecorder", bm)
    export_unity_fbx(obj, "jjk_inumaki_recorder.fbx", uv_scale=1.6)


# ---------------------------------------------------------------------------
# 2. Basketball-Sized Domain Exterior Cracked Barrier Dome (unit radius=1.0)
#    Double-sided geodesic shell + raised fracture seams & cosmic barrier ribs
# ---------------------------------------------------------------------------
def build_yujo_domain_dome():
    clear_scene()
    bm = bmesh.new()

    # Outer hemisphere shell (smooth dome)
    bmesh.ops.create_uvsphere(bm, u_segments=32, v_segments=18, radius=1.0)
    to_del = [v for v in bm.verts if v.co.z < -0.06]
    bmesh.ops.delete(bm, geom=to_del, context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)

    # Basketball-style curved seam ribs crossing the sphere (classic JJK Ch. 262 look!)
    add_torus(bm, 1.006, 0.014, major_segs=48, minor_segs=8, center=(0.0, 0.0, 0.02))
    add_torus(bm, 1.006, 0.014, major_segs=48, minor_segs=8, center=(0.0, 0.0, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))
    add_torus(bm, 1.006, 0.014, major_segs=48, minor_segs=8, center=(0.0, 0.0, 0.0), rot_euler=(math.pi * 0.5, 0.0, math.pi * 0.5))
    # Diagonal basketball panel ribs
    add_torus(bm, 1.006, 0.010, major_segs=48, minor_segs=6, center=(0.0, 0.0, 0.0), rot_euler=(0.78, 0.0, 0.78))
    add_torus(bm, 1.006, 0.010, major_segs=48, minor_segs=6, center=(0.0, 0.0, 0.0), rot_euler=(0.78, 0.0, -0.78))

    # Trim rib vertices below ground
    rib_del = [v for v in bm.verts if v.co.z < -0.08]
    bmesh.ops.delete(bm, geom=rib_del, context="VERTS")

    # Duplicate flipped interior faces so dome is cleanly double-sided from inside & outside
    orig_faces = list(bm.faces)
    ret = bmesh.ops.duplicate(bm, geom=orig_faces)
    dup_faces = [g for g in ret["geom"] if isinstance(g, bmesh.types.BMFace)]
    bmesh.ops.reverse_faces(bm, faces=dup_faces)

    obj = new_mesh_obj("YujoDomainDome", bm)
    export_unity_fbx(obj, "jjk_yujo_domain_dome.fbx", uv_scale=0.5, recalc_normals=False)


if __name__ == "__main__":
    build_inumaki_recorder()
    build_yujo_domain_dome()
    print("[R10_FBX] ALL 2 ROUND 10 ASSETS EXPORTED SUCCESSFULLY!")
