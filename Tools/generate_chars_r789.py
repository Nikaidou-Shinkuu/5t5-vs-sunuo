"""
Blender 5.x Generator 3/3: Rounds 7-9 Canon-Faithful Character Rigs.
Exports: jjk_char_miguel.fbx, jjk_char_larue.fbx, jjk_char_choso.fbx, jjk_char_todo.fbx
Run: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_chars_r789.py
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
    export_char_fbx,
)


# ---------------------------------------------------------------------------
# 1. Miguel (米格尔 — pairs with jjk_miguel_gear.fbx beret)
# ---------------------------------------------------------------------------
def build_miguel():
    clear_scene()
    p = make_bmesh_dict([
        "Body__shirt", "Body__vest", "Body__gold",
        "Head__skin", "Head__face", "Head__glasses",
        "ArmL__shirt", "ArmL__skin", "ArmR__shirt", "ArmR__skin",
        "LegL__vest", "LegL__shoe", "LegR__vest", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__shirt"], z_hip=0.86, z_shoulder=1.48, w_hip=0.185, w_waist=0.168,
                         w_chest=0.258, d_hip=0.125, d_waist=0.116, d_chest=0.155, muscular=True)
    # Structured dark vest overlay + gold belt buckle
    build_sculpted_torso(p["Body__vest"], z_hip=0.92, z_shoulder=1.42, w_hip=0.194, w_waist=0.176,
                         w_chest=0.264, d_hip=0.132, d_waist=0.122, d_chest=0.162, muscular=False)
    add_obi_sash(p["Body__gold"], z_center=0.94, rx=0.198, ry=0.138, height=0.082, knot_back=False)
    add_bevel_box(p["Body__gold"], (0.0, -0.148, 0.94), 0.082, 0.030, 0.072, bevel=0.008)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.07, neck_len=0.16)
    # Sculpted dark wrap-around sunglasses over curved face
    for side in (-1.0, 1.0):
        add_bevel_box(p["Head__glasses"], (side * 0.056, -0.156, 0.022), 0.082, 0.028, 0.048,
                      rot_euler=(0.0, 0.0, side * 0.16), bevel=0.008)
        add_tube(p["Head__glasses"], [
            (Vector((side * 0.098, -0.145, 0.026)), 0.009),
            (Vector((side * 0.142, 0.010, 0.018)), 0.008),
        ], segs=6)
    add_bevel_box(p["Head__glasses"], (0.0, -0.164, 0.026), 0.038, 0.018, 0.018, bevel=0.004)

    build_sculpted_arm(p["ArmL__shirt"], p["ArmL__skin"], p["ArmL__shirt"], side=1.0, length=0.50, radius=0.076, sleeve_frac=0.72, fist=True)
    build_sculpted_arm(p["ArmR__shirt"], p["ArmR__skin"], p["ArmR__shirt"], side=-1.0, length=0.50, radius=0.076, sleeve_frac=0.72, fist=True)
    build_sculpted_leg(p["LegL__vest"], p["LegL__shoe"], length=0.81, radius=0.090, boot_height=0.12)
    build_sculpted_leg(p["LegR__vest"], p["LegR__shoe"], length=0.81, radius=0.090, boot_height=0.12)

    export_char_fbx(p, "jjk_char_miguel.fbx")


# ---------------------------------------------------------------------------
# 2. Larue (拉鲁 — Heavy Muscular Build, Heart Cutout Chest & Blonde Hair)
# ---------------------------------------------------------------------------
def build_larue():
    clear_scene()
    p = make_bmesh_dict([
        "Body__skin", "Body__jacket", "Body__heart",
        "Head__skin", "Head__face", "Head__hair",
        "ArmL__jacket", "ArmL__skin", "ArmR__jacket", "ArmR__skin",
        "LegL__jacket", "LegL__boot", "LegR__jacket", "LegR__boot",
    ])
    build_sculpted_torso(p["Body__skin"], z_hip=0.88, z_shoulder=1.48, w_hip=0.195, w_waist=0.180,
                         w_chest=0.278, d_hip=0.132, d_waist=0.122, d_chest=0.168, muscular=True)
    # Tailored cropped vest panels hugging chest sides (clean heart cutout, zero floating balls!)
    for side in (-1.0, 1.0):
        add_hair_strand(p["Body__jacket"], [
            (Vector((side * 0.155, -0.105, 1.46)), 0.095, 0.058),
            (Vector((side * 0.185, -0.125, 1.26)), 0.098, 0.052),
            (Vector((side * 0.155, -0.105, 1.05)), 0.110, 0.055),
        ], segs=8)
    add_obi_sash(p["Body__jacket"], z_center=0.98, rx=0.205, ry=0.145, height=0.14, knot_back=False)
    # Glowing pink Heart-Catch emblem on center chest
    for side in (-1.0, 1.0):
        add_ellipsoid(p["Body__heart"], Vector((side * 0.045, -0.172, 1.31)), 0.052, 0.032, 0.056, segs=12, rings=8)
    add_hair_strand(p["Body__heart"], [
        (Vector((0.0, -0.176, 1.29)), 0.072, 0.026),
        (Vector((0.0, -0.168, 1.19)), 0.008, 0.012),
    ], segs=6)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.07, neck_len=0.16)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.022, 0.070)), 0.165, 0.172, 0.138, segs=16, rings=10)
    for i in range(-4, 5):
        u = i / 4.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.13, -0.05, 0.15)), 0.042, 0.024),
            (Vector((u * 0.17, 0.04, 0.21 - abs(u) * 0.03)), 0.038, 0.020),
            (Vector((u * 0.18, 0.15, 0.18 - abs(u) * 0.08)), 0.016, 0.010),
        ])

    build_sculpted_arm(p["ArmL__jacket"], p["ArmL__skin"], p["ArmL__jacket"], side=1.0, length=0.50, radius=0.084, sleeve_frac=0.68, fist=True)
    build_sculpted_arm(p["ArmR__jacket"], p["ArmR__skin"], p["ArmR__jacket"], side=-1.0, length=0.50, radius=0.084, sleeve_frac=0.68, fist=True)
    build_sculpted_leg(p["LegL__jacket"], p["LegL__boot"], length=0.81, radius=0.095, boot_height=0.14)
    build_sculpted_leg(p["LegR__jacket"], p["LegR__boot"], length=0.81, radius=0.095, boot_height=0.14)

    export_char_fbx(p, "jjk_char_larue.fbx")


# ---------------------------------------------------------------------------
# 3. Choso (胀相 — pairs with jjk_choso_hair.fbx twin upright ponytails)
# ---------------------------------------------------------------------------
def build_choso():
    clear_scene()
    p = make_bmesh_dict([
        "Body__tunic", "Body__scarf",
        "Head__skin", "Head__face",
        "ArmL__tunic", "ArmL__skin", "ArmR__tunic", "ArmR__skin",
        "LegL__tunic", "LegL__shoe", "LegR__tunic", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__tunic"], z_hip=0.85, z_shoulder=1.43, w_hip=0.175, w_waist=0.155,
                         w_chest=0.228, d_hip=0.118, d_waist=0.108, d_chest=0.142, flared_bottom=0.10)
    # Thick wrapped white cowl scarf + trailing back ribbon + wide white waist sash
    add_torus(p["Body__scarf"], 0.165, 0.056, major_segs=24, minor_segs=10, center=(0.0, 0.0, 1.41), sx=1.18, sy=0.96)
    add_torus(p["Body__scarf"], 0.178, 0.044, major_segs=24, minor_segs=8, center=(0.0, -0.02, 1.35), sx=1.15, sy=0.92)
    add_hair_strand(p["Body__scarf"], [
        (Vector((0.06, 0.17, 1.36)), 0.068, 0.018),
        (Vector((0.12, 0.24, 1.12)), 0.082, 0.016),
        (Vector((0.16, 0.28, 0.84)), 0.065, 0.012),
    ])
    add_obi_sash(p["Body__scarf"], z_center=0.91, rx=0.188, ry=0.128, height=0.135, knot_back=True)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.04, neck_len=0.16)
    build_sculpted_arm(p["ArmL__tunic"], p["ArmL__skin"], p["ArmL__tunic"], side=1.0, length=0.48, radius=0.072, sleeve_frac=0.82, flare_cuff=True)
    build_sculpted_arm(p["ArmR__tunic"], p["ArmR__skin"], p["ArmR__tunic"], side=-1.0, length=0.48, radius=0.072, sleeve_frac=0.82, flare_cuff=True)
    build_sculpted_leg(p["LegL__tunic"], p["LegL__shoe"], length=0.79, radius=0.088, baggy=True, boot_height=0.12)
    build_sculpted_leg(p["LegR__tunic"], p["LegR__shoe"], length=0.79, radius=0.088, baggy=True, boot_height=0.12)

    export_char_fbx(p, "jjk_char_choso.fbx")


# ---------------------------------------------------------------------------
# 4. Aoi Todo (东堂葵 — Hyper-Muscular Bare Chest, pairs with hair & Vibraslap)
# ---------------------------------------------------------------------------
def build_todo():
    clear_scene()
    p = make_bmesh_dict([
        "Body__skin", "Body__sash",
        "Head__skin", "Head__face",
        "ArmL__skin", "ArmR__skin",
        "LegL__pant", "LegL__shoe", "LegR__pant", "LegR__shoe",
    ])
    # Huge hyper-muscular bare-chested brawler torso (pecs, traps, 6-pack abs, lats!)
    build_sculpted_torso(p["Body__skin"], z_hip=0.86, z_shoulder=1.50, w_hip=0.205, w_waist=0.188,
                         w_chest=0.312, d_hip=0.140, d_waist=0.132, d_chest=0.190, muscular=True, segs=22)
    # Sculpted traps connecting massive shoulders up to thick neck
    for side in (-1.0, 1.0):
        add_tube(p["Body__skin"], [
            (Vector((side * 0.28, 0.01, 1.44)), 0.078),
            (Vector((side * 0.14, 0.02, 1.54)), 0.072),
            (Vector((side * 0.05, 0.02, 1.58)), 0.058),
        ], segs=10)
    add_obi_sash(p["Body__sash"], z_center=0.92, rx=0.215, ry=0.152, height=0.13, knot_back=True)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.08, neck_len=0.16)

    # Left arm: sleeker muscular deltoid + forearm stump (Vibraslap attaches at forearm in Unity!)
    add_ellipsoid(p["ArmL__skin"], Vector((0.0, 0.0, -0.025)), 0.086, 0.084, 0.088, segs=12, rings=8)
    add_tube(p["ArmL__skin"], [
        (Vector((0.012, 0.0, -0.04)), 0.084),
        (Vector((0.022, 0.0, -0.22)), 0.078),
        (Vector((0.024, 0.0, -0.34)), 0.072),
    ], segs=12)
    # Full massive muscular right arm + curled brawler fist
    build_sculpted_arm(p["ArmR__skin"], p["ArmR__skin"], None, side=-1.0, length=0.52, radius=0.082, sleeve_frac=0.0, fist=True)

    build_sculpted_leg(p["LegL__pant"], p["LegL__shoe"], length=0.81, radius=0.098, baggy=True, boot_height=0.08)
    build_sculpted_leg(p["LegR__pant"], p["LegR__shoe"], length=0.81, radius=0.098, baggy=True, boot_height=0.08)

    export_char_fbx(p, "jjk_char_todo.fbx")


if __name__ == "__main__":
    build_miguel()
    build_larue()
    build_choso()
    build_todo()
    print("[CAST_3_3] EXPORTED ALL R7-R9 CHARACTER FBX FILES!")
