"""
Blender 5.x Generator 4: Finale Chapter (Rounds 11-12) Canon-Faithful Character Rigs & Props.
Exports:
  - jjk_char_angel.fbx       (Hana Kurusu / Angel: wings, halo, robe, trumpet)
  - jjk_char_nobara.fbx      (Nobara Kugisaki: Ch. 267 eyepatch on LEFT eye (+X), hammer, uniform)
  - jjk_nobara_ritual.fbx    (Resonance straw doll + Sukuna's 20th finger + suspended black nail)
  - jjk_blobkuna.fbx         (Canon ending Blobkuna cursed sludge mass with crimson eyes & teeth)
  - jjk_yuji_domain_dome.fbx (Yuji Domain '神秘农家乐' bright misty sky dome + nostalgic wooden fence)
Run: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_chars_finale.py
"""
import math
import os
import sys
import bmesh
from mathutils import Vector

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

from char_sculpt_lib import (
    clear_scene, make_bmesh_dict, add_tube, add_ellipsoid, add_bevel_box, add_torus,
    add_hair_strand, build_sculpted_torso, add_sculpted_collar_v, add_obi_sash,
    add_pleated_skirt, build_anime_head_and_face, build_sculpted_arm, build_sculpted_leg,
    export_char_fbx, export_prop_fbx,
)


# ---------------------------------------------------------------------------
# 1. Hana Kurusu / Angel (来栖华 · 天使)
# ---------------------------------------------------------------------------
def build_angel():
    clear_scene()
    p = make_bmesh_dict([
        "Body__robe", "Body__sash", "Body__wings",
        "Head__skin", "Head__face", "Head__hair", "Head__halo",
        "ArmL__robe", "ArmL__skin", "ArmL__sash",
        "ArmR__robe", "ArmR__skin", "ArmR__sash", "ArmR__trumpet",
        "LegL__robe", "LegL__shoe", "LegR__robe", "LegR__shoe",
    ])
    # Flowing sleeveless-shoulder angelic white robe
    build_sculpted_torso(p["Body__robe"], z_hip=0.84, z_shoulder=1.40, w_hip=0.168, w_waist=0.132,
                         w_chest=0.195, d_hip=0.112, d_waist=0.094, d_chest=0.125, flared_bottom=0.20,
                         pleat_amp=0.015, pleat_count=10)
    add_pleated_skirt(p["Body__robe"], z_top=0.90, z_bot=0.34, rx_top=0.175, rx_bot=0.33,
                      ry_top=0.125, ry_bot=0.25, pleats=12, amp=0.022)
    add_sculpted_collar_v(p["Body__sash"], z_top=1.41, z_bottom=1.18, width=0.145, y_front=-0.105, thick=0.020)
    add_obi_sash(p["Body__sash"], z_center=0.94, rx=0.155, ry=0.112, height=0.095, knot_back=True)

    # Double-layered sculpted feathered angel wings on back (+Y)
    for side in (-1.0, 1.0):
        # Upper sweeping main arch feathers
        for fi in range(7):
            u = fi / 6.0
            base = Vector((side * (0.09 + u * 0.08), 0.16, 1.33 - u * 0.06))
            mid = Vector((side * (0.48 + u * 0.34), 0.28 + u * 0.06, 1.62 - u * 0.28))
            tip = Vector((side * (0.86 + u * 0.30), 0.38 + u * 0.08, 1.46 - u * 0.56))
            add_hair_strand(p["Body__wings"], [
                (base, 0.056, 0.022),
                (mid, 0.088 - u * 0.020, 0.026),
                (tip, 0.016, 0.008),
            ], segs=6)
        # Lower soft secondary covert feathers
        for fi in range(5):
            u = fi / 4.0
            base = Vector((side * (0.08 + u * 0.07), 0.15, 1.24 - u * 0.05))
            tip = Vector((side * (0.42 + u * 0.18), 0.26, 1.06 - u * 0.26))
            add_hair_strand(p["Body__wings"], [
                (base, 0.050, 0.020),
                (tip, 0.018, 0.009),
            ], segs=6)

    # Head + gentle bobbed wavy golden-brown hair + floating golden halo
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=0.98, neck_len=0.14)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.022, 0.058)), 0.154, 0.162, 0.132, segs=16, rings=10)
    # Soft wavy bangs & cheek locks
    for i in range(-4, 5):
        u = i / 4.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.095, -0.070, 0.132)), 0.036, 0.020),
            (Vector((u * 0.118, -0.146, 0.068 - abs(u) * 0.018)), 0.030, 0.016),
            (Vector((u * 0.132, -0.132, -0.005 - abs(u) * 0.035)), 0.014, 0.009),
        ], segs=6)
    for i in range(-5, 6):
        u = i / 5.0
        a = u * 1.18
        sx, sy = math.sin(a), math.cos(a)
        add_hair_strand(p["Head__hair"], [
            (Vector((sx * 0.138, sy * 0.138 + 0.018, 0.075)), 0.044, 0.024),
            (Vector((sx * 0.164, sy * 0.152 + 0.022, -0.045)), 0.048, 0.022),
            (Vector((sx * 0.148, sy * 0.136 + 0.020, -0.145)), 0.026, 0.014),
        ], segs=6)
    # Radiant floating golden halo above crown
    add_torus(p["Head__halo"], 0.195, 0.016, major_segs=32, minor_segs=8,
              center=(0.0, 0.03, 0.285), rot_euler=(0.12, 0.0, 0.0))

    # Left & Right arms (wide angel robe sleeves)
    build_sculpted_arm(p["ArmL__robe"], p["ArmL__skin"], p["ArmL__sash"], side=1.0,
                       length=0.45, radius=0.060, sleeve_frac=0.72, flare_cuff=True)
    build_sculpted_arm(p["ArmR__robe"], p["ArmR__skin"], p["ArmR__sash"], side=-1.0,
                       length=0.45, radius=0.060, sleeve_frac=0.72, flare_cuff=True)

    # Golden Jacob's Ladder trumpet held by right hand (Blender -X side, pointing forward -Y)
    add_tube(p["ArmR__trumpet"], [
        (Vector((-0.02, -0.06, -0.44)), 0.018),
        (Vector((-0.02, -0.26, -0.42)), 0.024),
        (Vector((-0.02, -0.48, -0.40)), 0.040),
        (Vector((-0.02, -0.62, -0.39)), 0.095),
        (Vector((-0.02, -0.67, -0.385)), 0.118),
    ], segs=16)
    add_torus(p["ArmR__trumpet"], 0.115, 0.014, major_segs=20, minor_segs=8,
              center=(-0.02, -0.665, -0.385), rot_euler=(math.pi * 0.5, 0.0, 0.0))

    # Legs tucked gracefully beneath robe
    build_sculpted_leg(p["LegL__robe"], p["LegL__shoe"], length=0.76, radius=0.072, boot_height=0.08)
    build_sculpted_leg(p["LegR__robe"], p["LegR__shoe"], length=0.76, radius=0.072, boot_height=0.08)

    # Moving the cuffs off the body drops its trim below the automatic
    # subdivision threshold. Keep that trim at its original resolution.
    export_char_fbx(p, "jjk_char_angel.fbx", subsurf_exclude=("face", "glow", "eye", "heart", "sash"))


# ---------------------------------------------------------------------------
# 2. Nobara Kugisaki (钉崎野蔷薇 · 267 话左眼黑眼罩回归版)
#    Blender +X = Character LEFT eye (matches ArmL=+X and UV u_centered > 0!)
# ---------------------------------------------------------------------------
def build_nobara():
    clear_scene()
    p = make_bmesh_dict([
        "Body__uniform", "Body__skirt", "Body__gold",
        "Head__skin", "Head__face", "Head__hair", "Head__eyepatch",
        "ArmL__uniform", "ArmL__skin", "ArmL__gold",
        "ArmR__uniform", "ArmR__skin", "ArmR__gold", "ArmR__hammer",
        "LegL__tights", "LegL__shoe", "LegR__tights", "LegR__shoe",
    ])
    # Jujutsu High female cropped jacket + high collar + gold buttons
    build_sculpted_torso(p["Body__uniform"], z_hip=0.88, z_shoulder=1.40, w_hip=0.162, w_waist=0.130,
                         w_chest=0.194, d_hip=0.112, d_waist=0.094, d_chest=0.126, flared_bottom=0.06)
    add_torus(p["Body__uniform"], 0.088, 0.032, major_segs=20, minor_segs=8, center=(0.0, 0.0, 1.44), sx=1.1, sy=1.0)
    add_obi_sash(p["Body__uniform"], z_center=0.92, rx=0.168, ry=0.116, height=0.055, knot_back=False)
    for z_btn in (1.10, 1.24, 1.36):
        add_ellipsoid(p["Body__gold"], Vector((0.0, -0.138, z_btn)), 0.015, 0.010, 0.015, segs=8, rings=6)
    # Pleated dark navy Jujutsu High skirt
    add_pleated_skirt(p["Body__skirt"], z_top=0.92, z_bot=0.58, rx_top=0.172, rx_bot=0.255,
                      ry_top=0.120, ry_bot=0.185, pleats=12, amp=0.018)

    # Head + crisp orange-brown bob hair
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=0.98, neck_len=0.14)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.022, 0.060)), 0.152, 0.160, 0.132, segs=16, rings=10)
    # Swept ginger-brown bangs framing right eye and grazing left eyepatch
    for i in range(-4, 5):
        u = i / 4.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.095, -0.072, 0.134)), 0.034, 0.018),
            (Vector((u * 0.114, -0.148, 0.074 - abs(u) * 0.014)), 0.028, 0.016),
            (Vector((u * 0.120, -0.144, 0.026 - abs(u) * 0.016)), 0.013, 0.008),
        ], segs=6)
    for i in range(-5, 6):
        u = i / 5.0
        a = u * 1.12
        sx, sy = math.sin(a), math.cos(a)
        add_hair_strand(p["Head__hair"], [
            (Vector((sx * 0.136, sy * 0.136 + 0.016, 0.065)), 0.042, 0.022),
            (Vector((sx * 0.154, sy * 0.146 + 0.022, -0.030)), 0.044, 0.020),
            (Vector((sx * 0.140, sy * 0.132 + 0.018, -0.105)), 0.022, 0.012),
        ], segs=6)

    # Iconic LEFT EYE black eyepatch (Blender +X side!) + diagonal strap over cranium
    add_ellipsoid(p["Head__eyepatch"], Vector((0.056, -0.154, 0.018)), 0.046, 0.020, 0.040,
                  segs=12, rings=8, rot_euler=(0.0, 0.0, -0.14))
    add_tube(p["Head__eyepatch"], [
        (Vector((-0.02, -0.146, 0.100)), 0.009),
        (Vector((0.056, -0.156, 0.018)), 0.010),
        (Vector((0.142, -0.040, -0.008)), 0.009),
        (Vector((0.120, 0.118, -0.024)), 0.009),
        (Vector((0.0, 0.150, -0.016)), 0.009),
        (Vector((-0.115, 0.120, 0.042)), 0.009),
    ], segs=6)

    # Arms + iconic steel carpenter hammer in RIGHT hand (-X)
    build_sculpted_arm(p["ArmL__uniform"], p["ArmL__skin"], p["ArmL__gold"], side=1.0,
                       length=0.45, radius=0.060, sleeve_frac=0.80, fist=True)
    build_sculpted_arm(p["ArmR__uniform"], p["ArmR__skin"], p["ArmR__gold"], side=-1.0,
                       length=0.45, radius=0.060, sleeve_frac=0.80, fist=True)

    # Nobara's hammer extending cleanly from right fist along forward (-Y)
    add_tube(p["ArmR__hammer"], [
        (Vector((-0.01, 0.04, -0.45)), 0.018),
        (Vector((-0.01, -0.34, -0.45)), 0.021),
    ], segs=10)
    add_bevel_box(p["ArmR__hammer"], (-0.01, -0.35, -0.45), 0.145, 0.068, 0.068, bevel=0.010)
    add_ellipsoid(p["ArmR__hammer"], Vector((0.068, -0.35, -0.45)), 0.016, 0.036, 0.036, segs=10, rings=8)

    build_sculpted_leg(p["LegL__tights"], p["LegL__shoe"], length=0.76, radius=0.072, boot_height=0.09)
    build_sculpted_leg(p["LegR__tights"], p["LegR__shoe"], length=0.76, radius=0.072, boot_height=0.09)

    export_char_fbx(p, "jjk_char_nobara.fbx")


# ---------------------------------------------------------------------------
# 3. Nobara Resonance Ritual Set (Straw Doll + Sukuna 20th Finger + Black Nail)
# ---------------------------------------------------------------------------
def build_nobara_ritual():
    clear_scene()
    p = make_bmesh_dict(["Ritual__straw", "Ritual__finger", "Ritual__nail"])
    # Straw doll lying flat on wooden altar table
    add_ellipsoid(p["Ritual__straw"], Vector((0.0, 0.0, 0.09)), 0.16, 0.24, 0.055, segs=12, rings=8)
    add_ellipsoid(p["Ritual__straw"], Vector((0.0, -0.27, 0.09)), 0.095, 0.095, 0.052, segs=12, rings=8)
    for sx in (-1.0, 1.0):
        add_tube(p["Ritual__straw"], [
            (Vector((sx * 0.12, -0.10, 0.09)), 0.034),
            (Vector((sx * 0.28, -0.04, 0.09)), 0.028),
        ], segs=8)
        add_tube(p["Ritual__straw"], [
            (Vector((sx * 0.07, 0.18, 0.09)), 0.036),
            (Vector((sx * 0.11, 0.36, 0.09)), 0.030),
        ], segs=8)

    # Sukuna's grotesque 20th finger perched on chest of straw doll
    add_tube(p["Ritual__finger"], [
        (Vector((-0.02, -0.04, 0.16)), 0.042),
        (Vector((0.02, 0.06, 0.17)), 0.036),
        (Vector((0.04, 0.16, 0.15)), 0.026),
    ], segs=10)

    # Large cursed five-inch black nail driving vertically into the finger!
    add_tube(p["Ritual__nail"], [
        (Vector((0.01, 0.05, 0.16)), 0.012),
        (Vector((0.01, 0.05, 0.56)), 0.024),
    ], segs=8)
    add_bevel_box(p["Ritual__nail"], (0.01, 0.05, 0.57), 0.072, 0.072, 0.026, bevel=0.006)

    export_prop_fbx(p, "jjk_nobara_ritual.fbx")


# ---------------------------------------------------------------------------
# 4. Canon Ending Blobkuna (黑泥宿傩)
# ---------------------------------------------------------------------------
def build_blobkuna():
    clear_scene()
    p = make_bmesh_dict(["Blob__sludge", "Blob__eye", "Blob__teeth"])
    # Melted mound of cursed flesh/sludge
    add_ellipsoid(p["Blob__sludge"], Vector((0.0, 0.0, 0.28)), 0.58, 0.52, 0.30, segs=18, rings=12)
    add_ellipsoid(p["Blob__sludge"], Vector((-0.24, -0.18, 0.42)), 0.30, 0.28, 0.24, segs=14, rings=10)
    add_ellipsoid(p["Blob__sludge"], Vector((0.26, 0.12, 0.38)), 0.28, 0.24, 0.22, segs=14, rings=10)
    add_ellipsoid(p["Blob__sludge"], Vector((0.04, -0.12, 0.54)), 0.24, 0.24, 0.22, segs=14, rings=10)
    # 6 uneven crimson eyes staring out of the sludge
    eye_coords = [
        (0.08, -0.34, 0.52, 0.045),
        (-0.12, -0.32, 0.50, 0.038),
        (-0.28, -0.38, 0.36, 0.036),
        (0.28, -0.36, 0.34, 0.042),
        (0.02, -0.46, 0.28, 0.034),
        (-0.18, -0.42, 0.26, 0.030),
    ]
    for ex, ey, ez, er in eye_coords:
        add_ellipsoid(p["Blob__eye"], Vector((ex, ey, ez)), er * 1.2, er * 0.7, er, segs=10, rings=8)
    # Jagged teeth along screaming maw
    for i in range(-3, 4):
        add_ellipsoid(p["Blob__teeth"], Vector((i * 0.055, -0.47, 0.16 + abs(i) * 0.012)),
                      0.020, 0.022, 0.042, segs=6, rings=6)

    export_prop_fbx(p, "jjk_blobkuna.fbx")


# ---------------------------------------------------------------------------
# 5. Yuji Domain "神秘农家乐" Dome + Nostalgic Countryside Fence Ring
# ---------------------------------------------------------------------------
def build_yuji_domain_dome():
    clear_scene()
    bm = bmesh.new()
    # Smooth double-sided hemisphere sky dome (unit radius=1.0)
    bmesh.ops.create_uvsphere(bm, u_segments=32, v_segments=16, radius=1.0)
    to_del = [v for v in bm.verts if v.co.z < -0.05]
    bmesh.ops.delete(bm, geom=to_del, context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    orig_faces = list(bm.faces)
    ret = bmesh.ops.duplicate(bm, geom=orig_faces)
    dup_faces = [g for g in ret["geom"] if isinstance(g, bmesh.types.BMFace)]
    bmesh.ops.reverse_faces(bm, faces=dup_faces)

    # Rustic wooden fence posts & dual rails circling horizon rim (radius 0.94)
    fence_bm = bmesh.new()
    n_posts = 24
    for i in range(n_posts):
        a = (i / n_posts) * math.tau
        px, py = math.cos(a) * 0.94, math.sin(a) * 0.94
        add_bevel_box(fence_bm, (px, py, 0.045), 0.018, 0.018, 0.105, bevel=0.002)
    add_torus(fence_bm, 0.94, 0.010, major_segs=48, minor_segs=6, center=(0.0, 0.0, 0.072))
    add_torus(fence_bm, 0.94, 0.010, major_segs=48, minor_segs=6, center=(0.0, 0.0, 0.036))

    export_prop_fbx({"Dome__sky": bm, "Dome__fence": fence_bm}, "jjk_yuji_domain_dome.fbx")


if __name__ == "__main__":
    build_angel()
    build_nobara()
    build_nobara_ritual()
    build_blobkuna()
    build_yuji_domain_dome()
    print("[FINALE_FBX] ALL 5 FINALE ASSETS EXPORTED SUCCESSFULLY!")
