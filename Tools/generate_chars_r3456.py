"""
Blender 5.x Generator 2/3: Shikigami & Rounds 3-6 Canon-Faithful Character Rigs.
Exports: jjk_char_mahoraga.fbx, jjk_char_agito.fbx, jjk_char_yuji.fbx,
         jjk_char_higuruma.fbx, jjk_exec_sword.fbx, jjk_char_yuta.fbx,
         jjk_yuta_katana.fbx, jjk_char_maki.fbx, jjk_char_kusakabe.fbx
Run: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_chars_r3456.py
"""
import math
import os
import sys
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
# 1. Mahoraga (八握剑异戒神将 · 魔虚罗 ~3.3m — pairs with jjk_mahoraga_head/wheel)
# ---------------------------------------------------------------------------
def build_mahoraga():
    clear_scene()
    p = make_bmesh_dict(["Body__pale", "Body__cloth", "ArmL__pale", "ArmR__pale", "LegL__pale", "LegR__pale", "ArmR__blade", "ArmR__cloth"])
    build_sculpted_torso(p["Body__pale"], z_hip=1.18, z_shoulder=2.50, w_hip=0.34, w_waist=0.30,
                         w_chest=0.58, d_hip=0.23, d_waist=0.21, d_chest=0.33, muscular=True, segs=22)
    # Tattered temple loincloth & thick braided waist rope
    add_obi_sash(p["Body__cloth"], z_center=1.22, rx=0.38, ry=0.26, height=0.22, knot_back=True)
    add_pleated_skirt(p["Body__cloth"], z_top=1.20, z_bot=0.72, rx_top=0.38, rx_bot=0.46, ry_top=0.25, ry_bot=0.32, pleats=10, amp=0.032)

    build_sculpted_arm(p["ArmL__pale"], p["ArmL__pale"], None, side=1.0, length=0.92, radius=0.145, sleeve_frac=0.0)
    build_sculpted_arm(p["ArmR__pale"], p["ArmR__pale"], None, side=-1.0, length=0.92, radius=0.145, sleeve_frac=0.0)
    build_sculpted_leg(p["LegL__pale"], p["LegL__pale"], length=1.10, radius=0.175, boot_height=0.06)
    build_sculpted_leg(p["LegR__pale"], p["LegR__pale"], length=1.10, radius=0.175, boot_height=0.06)

    export_char_fbx(p, "jjk_char_mahoraga.fbx")


# ---------------------------------------------------------------------------
# 2. Agito Legs (嵌合兽 · 颚吐 — pairs with existing jjk_agito_body.fbx)
# ---------------------------------------------------------------------------
def build_agito():
    clear_scene()
    p = make_bmesh_dict(["LegL__chimera", "LegR__chimera"])
    for slot in ("LegL__chimera", "LegR__chimera"):
        add_tube(p[slot], [
            (Vector((0.0, 0.0, 0.0)), 0.145),
            (Vector((0.0, -0.10, -0.45)), 0.115),
            (Vector((0.0, 0.06, -0.82)), 0.088),
            (Vector((0.0, -0.04, -1.08)), 0.095),
        ], segs=12)
        for sx in (-0.06, 0.0, 0.06):
            add_hair_strand(p[slot], [
                # Seat the root in the existing foot, leaving the claw tip in place.
                (Vector((sx * 0.76, -0.012, -0.995)), 0.026, 0.021),
                (Vector((sx, -0.06, -1.08)), 0.028, 0.022),
                (Vector((sx * 1.1, -0.24, -1.12)), 0.012, 0.012),
            ], segs=5)
    export_char_fbx(p, "jjk_char_agito.fbx")


# ---------------------------------------------------------------------------
# 3. Yuji Itadori (虎杖悠仁 — pairs with jjk_yuji_gauntlets.fbx)
# ---------------------------------------------------------------------------
def build_yuji():
    clear_scene()
    p = make_bmesh_dict([
        "Body__navy", "Body__red", "Body__gold",
        "Head__skin", "Head__face", "Head__pink", "Head__dark",
        "ArmL__navy", "ArmL__red", "ArmR__navy", "ArmR__red",
        "LegL__navy", "LegL__red", "LegL__white",
        "LegR__navy", "LegR__red", "LegR__white",
    ])
    build_sculpted_torso(p["Body__navy"], z_hip=0.84, z_shoulder=1.42, w_hip=0.175, w_waist=0.155,
                         w_chest=0.225, d_hip=0.118, d_waist=0.110, d_chest=0.142, muscular=False)
    # Iconic thick crimson hoodie collar & draped back hood
    add_torus(p["Body__red"], 0.148, 0.052, major_segs=22, minor_segs=10, center=(0.0, 0.01, 1.41), sx=1.12, sy=0.92)
    add_ellipsoid(p["Body__red"], Vector((0.0, 0.175, 1.33)), 0.165, 0.088, 0.125, segs=14, rings=10, rot_euler=(0.30, 0.0, 0.0))
    # Gold Jujutsu High swirl buttons down front
    for z in (1.12, 1.24, 1.35):
        add_ellipsoid(p["Body__gold"], Vector((0.0, -0.145, z)), 0.018, 0.012, 0.018, segs=10, rings=8)

    # Head + curved face + dual-tone undercut dark nape + wild sakura-pink spiky hair
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.04, neck_len=0.16)
    add_ellipsoid(p["Head__dark"], Vector((0.0, 0.045, -0.02)), 0.138, 0.128, 0.105, segs=14, rings=8)
    add_ellipsoid(p["Head__pink"], Vector((0.0, 0.018, 0.072)), 0.162, 0.165, 0.135, segs=16, rings=10)
    for i in range(-4, 5):
        u = i / 4.0
        a = u * 1.25
        add_hair_strand(p["Head__pink"], [
            (Vector((math.sin(a) * 0.11, -0.04, 0.15)), 0.044, 0.026),
            (Vector((math.sin(a) * 0.18, -0.06 + abs(u) * 0.08, 0.22 - abs(u) * 0.04)), 0.036, 0.020),
            (Vector((math.sin(a) * 0.23, -0.05 + abs(u) * 0.14, 0.21 - abs(u) * 0.07)), 0.012, 0.008),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__pink"], [
            (Vector((u * 0.12, -0.09, 0.13)), 0.028, 0.015),
            (Vector((u * 0.13, -0.17, 0.07)), 0.020, 0.010),
            (Vector((u * 0.135, -0.18, 0.025)), 0.007, 0.004),
        ])

    # Short upper jacket sleeves (forearms covered by jjk_yuji_gauntlets.fbx in Unity!)
    add_tube(p["ArmL__navy"], [(Vector((0.02, 0.0, -0.01)), 0.080), (Vector((0.04, 0.0, -0.22)), 0.072)], segs=12)
    add_torus(p["ArmL__red"], 0.074, 0.016, major_segs=16, minor_segs=6, center=(0.04, 0.0, -0.22))
    add_tube(p["ArmR__navy"], [(Vector((-0.02, 0.0, -0.01)), 0.080), (Vector((-0.04, 0.0, -0.22)), 0.072)], segs=12)
    add_torus(p["ArmR__red"], 0.074, 0.016, major_segs=16, minor_segs=6, center=(-0.04, 0.0, -0.22))

    # Navy trousers + chunky red sneakers with crisp white soles
    build_sculpted_leg(p["LegL__navy"], p["LegL__red"], p["LegL__white"], length=0.78, radius=0.086, baggy=True, boot_height=0.11)
    build_sculpted_leg(p["LegR__navy"], p["LegR__red"], p["LegR__white"], length=0.78, radius=0.086, baggy=True, boot_height=0.11)

    export_char_fbx(p, "jjk_char_yuji.fbx")


# ---------------------------------------------------------------------------
# 4. Hiromi Higuruma (日车宽见 — Prosecutor Suit + Gold Sunflower Badge)
# ---------------------------------------------------------------------------
def build_higuruma():
    clear_scene()
    p = make_bmesh_dict([
        "Body__suit", "Body__shirt", "Body__gold",
        "Head__skin", "Head__face", "Head__hair",
        "ArmL__suit", "ArmL__shirt", "ArmL__skin", "ArmR__suit", "ArmR__shirt", "ArmR__skin",
        "LegL__suit", "LegL__shoe", "LegR__suit", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__suit"], z_hip=0.86, z_shoulder=1.44, w_hip=0.175, w_waist=0.155,
                         w_chest=0.228, d_hip=0.114, d_waist=0.106, d_chest=0.140, flared_bottom=0.06)
    add_sculpted_collar_v(p["Body__suit"], z_top=1.44, z_bottom=1.10, width=0.14, y_front=-0.128, thick=0.026)
    add_pleated_skirt(p["Body__suit"], z_top=0.92, z_bot=0.70, rx_top=0.185, rx_bot=0.215, ry_top=0.122, ry_bot=0.142, pleats=8, amp=0.008, open_front=True)
    # White shirt V + dark necktie + 3D golden lawyer sunflower lapel badge
    add_bevel_box(p["Body__shirt"], (0.0, -0.132, 1.28), 0.115, 0.024, 0.28, bevel=0.006)
    add_hair_strand(p["Body__suit"], [
        (Vector((0.0, -0.146, 1.38)), 0.022, 0.010),
        (Vector((0.0, -0.150, 1.22)), 0.028, 0.010),
        (Vector((0.0, -0.148, 1.12)), 0.010, 0.008),
    ])
    add_torus(p["Body__gold"], 0.022, 0.008, major_segs=14, minor_segs=6, center=(0.105, -0.146, 1.32), rot_euler=(math.pi * 0.5, 0.0, 0.0))

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.05, neck_len=0.16)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.025, 0.068)), 0.160, 0.166, 0.132, segs=16, rings=10)
    # Rumpled swept-back parted dark lawyer hair + forward bangs & side locks
    for i in range(-4, 5):
        u = i / 4.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.12, -0.07, 0.14)), 0.036, 0.018),
            (Vector((u * 0.15, 0.04, 0.19 - abs(u) * 0.03)), 0.034, 0.018),
            (Vector((u * 0.16, 0.16, 0.12 - abs(u) * 0.06)), 0.014, 0.009),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.11, -0.095, 0.148)), 0.030, 0.016),
            (Vector((u * 0.12, -0.170, 0.090)), 0.024, 0.012),
            (Vector((u * 0.13, -0.175, 0.045 - abs(u) * 0.018)), 0.008, 0.005),
        ])

    build_sculpted_arm(p["ArmL__suit"], p["ArmL__skin"], p["ArmL__shirt"], side=1.0, length=0.49, radius=0.066, sleeve_frac=0.88)
    build_sculpted_arm(p["ArmR__suit"], p["ArmR__skin"], p["ArmR__shirt"], side=-1.0, length=0.49, radius=0.066, sleeve_frac=0.88)
    build_sculpted_leg(p["LegL__suit"], p["LegL__shoe"], length=0.80, radius=0.082, boot_height=0.08)
    build_sculpted_leg(p["LegR__suit"], p["LegR__shoe"], length=0.80, radius=0.082, boot_height=0.08)

    export_char_fbx(p, "jjk_char_higuruma.fbx")


def build_exec_sword():
    clear_scene()
    p = make_bmesh_dict(["Body__glow", "Body__core"])
    # Cross-blade radiant Executioner's Sword pointing Blender -Y (Unity +Z)
    add_tube(p["Body__glow"], [(Vector((0.0, 0.24, 0.0)), 0.038), (Vector((0.0, -0.18, 0.0)), 0.042)], segs=10)
    add_bevel_box(p["Body__glow"], (0.0, -0.18, 0.0), 0.72, 0.12, 0.10, bevel=0.016)
    add_hair_strand(p["Body__glow"], [
        (Vector((0.0, -0.22, 0.0)), 0.10, 0.055),
        (Vector((0.0, -1.65, 0.0)), 0.085, 0.045),
        (Vector((0.0, -2.18, 0.0)), 0.012, 0.010),
    ])
    add_hair_strand(p["Body__core"], [
        (Vector((0.0, -0.24, 0.0)), 0.048, 0.065),
        (Vector((0.0, -1.62, 0.0)), 0.040, 0.055),
        (Vector((0.0, -2.08, 0.0)), 0.008, 0.012),
    ])
    export_prop_fbx(p, "jjk_exec_sword.fbx")


# ---------------------------------------------------------------------------
# 5. Yuta Okkotsu (乙骨忧太 — White Asymmetric Stand-Collar Coat + Gold Ring)
# ---------------------------------------------------------------------------
def build_yuta():
    clear_scene()
    p = make_bmesh_dict([
        "Body__white", "Body__black",
        "Head__skin", "Head__face", "Head__hair",
        "ArmL__white", "ArmL__skin", "ArmL__gold",
        "ArmR__white", "ArmR__skin",
        "LegL__black", "LegL__shoe", "LegR__black", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__white"], z_hip=0.86, z_shoulder=1.42, w_hip=0.17, w_waist=0.15,
                         w_chest=0.22, d_hip=0.112, d_waist=0.104, d_chest=0.138, flared_bottom=0.09)
    add_torus(p["Body__white"], 0.125, 0.036, major_segs=20, minor_segs=8, center=(0.0, 0.0, 1.42), sx=1.08, sy=0.92)
    add_obi_sash(p["Body__black"], z_center=0.92, rx=0.180, ry=0.122, height=0.088, knot_back=False)
    add_pleated_skirt(p["Body__white"], z_top=0.92, z_bot=0.66, rx_top=0.185, rx_bot=0.245, ry_top=0.125, ry_bot=0.175, pleats=10, amp=0.014, open_front=True)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.04, neck_len=0.16)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.025, 0.068)), 0.160, 0.166, 0.132, segs=16, rings=10)
    # Messy dark collar-length parted locks + full forward bangs framing brow
    for i in range(-5, 6):
        u = i / 5.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.13, -0.04, 0.14)), 0.034, 0.018),
            (Vector((u * 0.15, -0.11 + abs(u) * 0.14, 0.06)), 0.028, 0.014),
            (Vector((u * 0.16, -0.13 + abs(u) * 0.16, -0.02 - abs(u) * 0.04)), 0.009, 0.005),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.11, -0.095, 0.150)), 0.032, 0.017),
            (Vector((u * 0.125, -0.172, 0.088)), 0.026, 0.013),
            (Vector((u * 0.135, -0.176, 0.038 - abs(u) * 0.018)), 0.008, 0.005),
        ])

    build_sculpted_arm(p["ArmL__white"], p["ArmL__skin"], p["ArmL__white"], side=1.0, length=0.47, radius=0.066, sleeve_frac=0.88)
    # Iconic wedding ring on left hand!
    add_torus(p["ArmL__gold"], 0.016, 0.006, major_segs=14, minor_segs=6, center=(0.040, -0.018, -0.545))
    build_sculpted_arm(p["ArmR__white"], p["ArmR__skin"], p["ArmR__white"], side=-1.0, length=0.47, radius=0.066, sleeve_frac=0.88)
    build_sculpted_leg(p["LegL__black"], p["LegL__shoe"], length=0.79, radius=0.084, boot_height=0.10)
    build_sculpted_leg(p["LegR__black"], p["LegR__shoe"], length=0.79, radius=0.084, boot_height=0.10)

    export_char_fbx(p, "jjk_char_yuta.fbx")


def build_yuta_katana():
    clear_scene()
    p = make_bmesh_dict(["Body__hilt", "Body__gold", "Body__blade"])
    add_tube(p["Body__hilt"], [(Vector((0.0, 0.28, 0.0)), 0.024), (Vector((0.0, -0.05, 0.0)), 0.026)], segs=10)
    add_torus(p["Body__gold"], 0.068, 0.014, major_segs=20, minor_segs=6, center=(0.0, -0.06, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))
    # Subtle curved katana blade pointing Blender -Y (Unity +Z)
    add_hair_strand(p["Body__blade"], [
        (Vector((0.0, -0.07, 0.0)), 0.016, 0.036),
        (Vector((0.0, -0.65, 0.012)), 0.014, 0.034),
        (Vector((0.0, -1.25, 0.038)), 0.011, 0.028),
        (Vector((0.0, -1.58, 0.058)), 0.004, 0.008),
    ], segs=6)
    export_prop_fbx(p, "jjk_yuta_katana.fbx")


# ---------------------------------------------------------------------------
# 6. Maki Zenin (禅院真希 — pairs with jjk_maki_hair.fbx & jjk_maki_ssk.fbx)
# ---------------------------------------------------------------------------
def build_maki():
    clear_scene()
    p = make_bmesh_dict([
        "Body__suit", "Body__belt",
        "Head__skin", "Head__face",
        "ArmL__suit", "ArmL__belt", "ArmL__skin", "ArmR__suit", "ArmR__belt", "ArmR__skin",
        "LegL__suit", "LegL__boot", "LegR__suit", "LegR__boot",
    ])
    # Lean athletic sculpted combat bodysuit + tactical belt/pouches + diagonal sword strap
    build_sculpted_torso(p["Body__suit"], z_hip=0.84, z_shoulder=1.40, w_hip=0.168, w_waist=0.130,
                         w_chest=0.205, d_hip=0.112, d_waist=0.095, d_chest=0.132, muscular=False)
    add_obi_sash(p["Body__belt"], z_center=0.92, rx=0.168, ry=0.116, height=0.085, knot_back=False)
    for sx in (-0.145, 0.145):
        add_bevel_box(p["Body__belt"], (sx, -0.095, 0.90), 0.072, 0.048, 0.095, bevel=0.008)
    add_tube(p["Body__belt"], [
        (Vector((-0.15, -0.10, 1.38)), 0.022),
        (Vector((0.0, -0.145, 1.18)), 0.024),
        (Vector((0.15, -0.09, 0.96)), 0.022),
    ], segs=8, rx_scale=1.5, ry_scale=0.5)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.01, neck_len=0.15)
    build_sculpted_arm(p["ArmL__suit"], p["ArmL__skin"], p["ArmL__belt"], side=1.0, length=0.46, radius=0.058, sleeve_frac=0.84)
    build_sculpted_arm(p["ArmR__suit"], p["ArmR__skin"], p["ArmR__belt"], side=-1.0, length=0.46, radius=0.058, sleeve_frac=0.84)
    build_sculpted_leg(p["LegL__suit"], p["LegL__boot"], length=0.78, radius=0.080, boot_height=0.16)
    build_sculpted_leg(p["LegR__suit"], p["LegR__boot"], length=0.78, radius=0.080, boot_height=0.16)

    export_char_fbx(p, "jjk_char_maki.fbx")


# ---------------------------------------------------------------------------
# 7. Atsuya Kusakabe (日下部笃也 — Open Khaki Trench Coat & Crooked Tie)
# ---------------------------------------------------------------------------
def build_kusakabe():
    clear_scene()
    p = make_bmesh_dict([
        "Body__coat", "Body__shirt", "Body__dark",
        "Head__skin", "Head__face", "Head__hair",
        "ArmL__coat", "ArmL__skin", "ArmR__coat", "ArmR__skin",
        "LegL__dark", "LegL__shoe", "LegR__dark", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__coat"], z_hip=0.84, z_shoulder=1.44, w_hip=0.188, w_waist=0.172,
                         w_chest=0.242, d_hip=0.125, d_waist=0.118, d_chest=0.150, flared_bottom=0.08)
    add_sculpted_collar_v(p["Body__coat"], z_top=1.44, z_bottom=1.04, width=0.165, y_front=-0.138, thick=0.032)
    add_pleated_skirt(p["Body__coat"], z_top=0.94, z_bot=0.48, rx_top=0.20, rx_bot=0.275, ry_top=0.135, ry_bot=0.195, pleats=12, amp=0.016, open_front=True)
    # Shoulder trench epaulettes
    for side in (-1.0, 1.0):
        add_bevel_box(p["Body__coat"], (side * 0.20, 0.0, 1.445), 0.12, 0.062, 0.024, rot_euler=(0.0, side * 0.18, 0.0), bevel=0.005)
    add_bevel_box(p["Body__shirt"], (0.0, -0.142, 1.24), 0.125, 0.024, 0.34, bevel=0.005)
    # Slightly loosened crooked necktie
    add_hair_strand(p["Body__dark"], [
        (Vector((0.0, -0.156, 1.35)), 0.022, 0.010),
        (Vector((0.022, -0.160, 1.18)), 0.028, 0.010),
        (Vector((0.035, -0.158, 1.07)), 0.011, 0.008),
    ])

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.06, neck_len=0.16)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.022, 0.068)), 0.162, 0.168, 0.132, segs=16, rings=10)
    for i in range(-4, 5):
        u = i / 4.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.13, -0.05, 0.14)), 0.036, 0.018),
            (Vector((u * 0.155, -0.09 + abs(u) * 0.10, 0.08)), 0.026, 0.014),
            (Vector((u * 0.165, -0.10 + abs(u) * 0.13, 0.02)), 0.009, 0.005),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.115, -0.095, 0.148)), 0.030, 0.016),
            (Vector((u * 0.125, -0.172, 0.088)), 0.024, 0.012),
            (Vector((u * 0.130, -0.174, 0.048 - abs(u) * 0.015)), 0.008, 0.005),
        ])

    build_sculpted_arm(p["ArmL__coat"], p["ArmL__skin"], p["ArmL__coat"], side=1.0, length=0.49, radius=0.074, sleeve_frac=0.88)
    build_sculpted_arm(p["ArmR__coat"], p["ArmR__skin"], p["ArmR__coat"], side=-1.0, length=0.49, radius=0.074, sleeve_frac=0.88)
    build_sculpted_leg(p["LegL__dark"], p["LegL__shoe"], length=0.79, radius=0.086, boot_height=0.09)
    build_sculpted_leg(p["LegR__dark"], p["LegR__shoe"], length=0.79, radius=0.086, boot_height=0.09)

    export_char_fbx(p, "jjk_char_kusakabe.fbx")


if __name__ == "__main__":
    build_mahoraga()
    build_agito()
    build_yuji()
    build_higuruma()
    build_exec_sword()
    build_yuta()
    build_yuta_katana()
    build_maki()
    build_kusakabe()
    print("[CAST_2_3] EXPORTED ALL SHIKIGAMI + R3-R6 CHARACTER & WEAPON FBX FILES!")
