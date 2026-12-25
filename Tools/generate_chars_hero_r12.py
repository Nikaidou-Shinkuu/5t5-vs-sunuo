"""
Blender 5.x Generator 1/3: Hero & Rounds 1-2 + Round 10 Canon-Faithful Character Rigs.
Exports: jjk_char_meguna.fbx, jjk_kamutoke.fbx, jjk_char_heian_sukuna.fbx,
         jjk_char_gojo.fbx, jjk_char_yujo.fbx, jjk_char_kashimo.fbx, jjk_kashimo_staff.fbx
Coordinate mapping (Blender -> Unity): (-x_bl, +z_bl, -y_bl)
  ArmL = +X (side=+1.0), ArmR = -X (side=-1.0), Front = -Y.
Run: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_chars_hero_r12.py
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
# 1. Meguna (伏黑惠受肉 · 两面宿傩)
# ---------------------------------------------------------------------------
def build_meguna():
    clear_scene()
    p = make_bmesh_dict([
        "Body__kimono", "Body__black",
        "Head__skin", "Head__face", "Head__hair",
        "ArmL__kimono", "ArmL__skin", "ArmLHand__skin", "ArmLHand__black",
        "ArmR__kimono", "ArmR__skin", "ArmR__black",
        "LegL__black", "LegL__shoe", "LegR__black", "LegR__shoe",
    ])
    # Sculpted athletic white traditional kimono + black crossover collar + obi sash
    build_sculpted_torso(p["Body__kimono"], z_hip=0.86, z_shoulder=1.42, w_hip=0.18, w_waist=0.155,
                         w_chest=0.235, d_hip=0.12, d_waist=0.11, d_chest=0.145, muscular=False, flared_bottom=0.12)
    add_sculpted_collar_v(p["Body__black"], z_top=1.42, z_bottom=1.04, width=0.145, y_front=-0.132, thick=0.028)
    add_obi_sash(p["Body__black"], z_center=0.92, rx=0.195, ry=0.135, height=0.15, knot_back=True)
    add_pleated_skirt(p["Body__kimono"], z_top=0.90, z_bot=0.70, rx_top=0.19, rx_bot=0.25, ry_top=0.13, ry_bot=0.18, pleats=10, amp=0.014)

    # Head + curved face + wild Megumi swept-back black hair
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.05, neck_len=0.16)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.025, 0.065)), 0.162, 0.166, 0.135, segs=16, rings=10)
    # Iconic Megumi sea-urchin spiky swept locks framing crown, sides & nape
    for i in range(-4, 5):
        u = i / 4.0
        ang = u * 1.15
        sx = math.sin(ang)
        add_hair_strand(p["Head__hair"], [
            (Vector((sx * 0.11, -0.04, 0.15)), 0.040, 0.024),
            (Vector((sx * 0.18, 0.04, 0.21 + (1.0 - abs(u)) * 0.05)), 0.036, 0.020),
            (Vector((sx * 0.25, 0.14, 0.23 - abs(u) * 0.06)), 0.014, 0.008),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.12, -0.08, 0.13)), 0.026, 0.014),
            (Vector((u * 0.13, -0.16, 0.08)), 0.020, 0.011),
            (Vector((u * 0.135, -0.175, 0.03 - abs(u) * 0.02)), 0.007, 0.005),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.11, 0.11, 0.08)), 0.034, 0.018),
            (Vector((u * 0.13, 0.18, 0.00)), 0.026, 0.014),
            (Vector((u * 0.14, 0.22, -0.08)), 0.009, 0.006),
        ])

    # Flaring kimono sleeves + separate ArmLHand for Ch. 237 amputated left hand toggle!
    build_sculpted_arm(p["ArmL__kimono"], p["ArmL__skin"], None, side=1.0, length=0.47, radius=0.072,
                       sleeve_frac=0.80, flare_cuff=True, hand_bm=p["ArmLHand__skin"], cuff_hand_bm=p["ArmLHand__black"])
    build_sculpted_arm(p["ArmR__kimono"], p["ArmR__skin"], p["ArmR__black"], side=-1.0, length=0.47, radius=0.072,
                       sleeve_frac=0.80, flare_cuff=True)

    # Wide 6-pleat black hakama + zori/boots
    build_sculpted_leg(p["LegL__black"], p["LegL__shoe"], length=0.78, radius=0.092, hakama=True, boot_height=0.14)
    build_sculpted_leg(p["LegR__black"], p["LegR__shoe"], length=0.78, radius=0.092, hakama=True, boot_height=0.14)

    export_char_fbx(p, "jjk_char_meguna.fbx")


# ---------------------------------------------------------------------------
# 2. Kamutoke (咒具 · 神武解)
# ---------------------------------------------------------------------------
def build_kamutoke():
    clear_scene()
    p = make_bmesh_dict(["Body__black", "Body__silver"])
    # Wrapped grip shaft along Blender -Y (Unity +Z forward)
    add_tube(p["Body__black"], [(Vector((0.0, 0.16, 0.0)), 0.026), (Vector((0.0, -0.44, 0.0)), 0.028)], segs=12)
    for y in (0.10, 0.02, -0.06, -0.14):
        add_torus(p["Body__silver"], 0.032, 0.008, major_segs=16, minor_segs=6, center=(0.0, y, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))
    # Ornate vajra cross-guard
    add_tube(p["Body__silver"], [(Vector((-0.18, 0.10, 0.0)), 0.018), (Vector((0.0, 0.12, 0.0)), 0.032), (Vector((0.18, 0.10, 0.0)), 0.018)], segs=10)
    add_tube(p["Body__silver"], [(Vector((0.0, 0.18, -0.12)), 0.016), (Vector((0.0, 0.22, 0.0)), 0.028), (Vector((0.0, 0.18, 0.12)), 0.016)], segs=10)
    # Hollow spherical rattle cage (3 orthogonal golden/silver rings + core orb)
    add_ellipsoid(p["Body__silver"], Vector((0.0, -0.49, 0.0)), 0.068, 0.068, 0.068, segs=14, rings=10)
    add_torus(p["Body__silver"], 0.125, 0.014, major_segs=24, minor_segs=8, center=(0.0, -0.49, 0.0))
    add_torus(p["Body__silver"], 0.125, 0.014, major_segs=24, minor_segs=8, center=(0.0, -0.49, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))
    add_torus(p["Body__silver"], 0.125, 0.014, major_segs=24, minor_segs=8, center=(0.0, -0.49, 0.0), rot_euler=(0.0, math.pi * 0.5, 0.0))
    export_prop_fbx(p, "jjk_kamutoke.fbx")


# ---------------------------------------------------------------------------
# 3. True-Form Heian Sukuna (两面四手原身宿傩 ~2.25m)
# ---------------------------------------------------------------------------
def build_heian_sukuna():
    clear_scene()
    p = make_bmesh_dict([
        "Body__skin", "Body__mark", "Body__maw", "Body__teeth", "Body__kimono", "Body__black",
        "Head__skin", "Head__face", "Head__hair", "Head__mask",
        "ArmL__skin", "ArmL__mark", "ArmR__skin", "ArmR__mark",
        "ArmL2__skin", "ArmL2__mark", "ArmR2__skin", "ArmR2__mark",
        "LegL__black", "LegL__shoe", "LegR__black", "LegR__shoe",
    ])
    # Massive ripped muscular bare torso (V-taper pecs, lats, abs!)
    build_sculpted_torso(p["Body__skin"], z_hip=0.98, z_shoulder=1.78, w_hip=0.23, w_waist=0.21,
                         w_chest=0.36, d_hip=0.16, d_waist=0.15, d_chest=0.22, muscular=True, segs=22)
    # Sculpted curved Heian black body tattoo bands across chest & shoulders
    for side in (-1.0, 1.0):
        add_tube(p["Body__mark"], [
            (Vector((side * 0.08, -0.22, 1.62)), 0.022),
            (Vector((side * 0.22, -0.21, 1.56)), 0.026),
            (Vector((side * 0.34, -0.10, 1.60)), 0.024),
            (Vector((side * 0.32, 0.12, 1.64)), 0.020),
        ], segs=8, rx_scale=1.2, ry_scale=0.55)
        add_torus(p["Body__mark"], 0.145, 0.018, major_segs=18, minor_segs=6, center=(side * 0.20, -0.14, 1.46), rot_euler=(0.35, side * 0.22, 0.0))

    # Iconic 3D Sculpted Abdominal Mouth (腹口) with fierce jagged upper & lower fangs!
    add_torus(p["Body__skin"], 0.140, 0.028, major_segs=24, minor_segs=8, center=(0.0, -0.195, 1.24),
              rot_euler=(math.pi * 0.5, 0.0, 0.0), sx=1.42, sy=0.58)
    add_ellipsoid(p["Body__maw"], Vector((0.0, -0.180, 1.24)), 0.185, 0.058, 0.072, segs=16, rings=10)
    for ti in range(-4, 5):
        u = ti / 4.0
        tx = u * 0.148
        ty = -0.228 + (u * u) * 0.030
        add_hair_strand(p["Body__teeth"], [
            (Vector((tx, ty, 1.292)), 0.018, 0.014),
            (Vector((tx, ty - 0.010, 1.242)), 0.005, 0.005),
        ], segs=5)
        add_hair_strand(p["Body__teeth"], [
            (Vector((tx + 0.012, ty, 1.188)), 0.017, 0.013),
            (Vector((tx + 0.012, ty - 0.009, 1.236)), 0.005, 0.005),
        ], segs=5)

    # Asymmetric white ceremonial robe draped off one shoulder & pleated waist drape + obi sash
    add_obi_sash(p["Body__black"], z_center=1.04, rx=0.25, ry=0.18, height=0.19, knot_back=True)
    add_pleated_skirt(p["Body__kimono"], z_top=1.06, z_bot=0.72, rx_top=0.25, rx_bot=0.34, ry_top=0.18, ry_bot=0.24, pleats=12, amp=0.020)
    add_hair_strand(p["Body__kimono"], [
        (Vector((0.18, 0.18, 1.66)), 0.18, 0.045),
        (Vector((0.20, 0.25, 1.38)), 0.22, 0.042),
        (Vector((0.16, 0.28, 1.05)), 0.24, 0.036),
    ])

    # Towering head + curved face + swept salmon-pink spiky hair
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.18, neck_len=0.19)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.03, 0.085)), 0.185, 0.190, 0.155, segs=16, rings=10)
    for i in range(-4, 5):
        u = i / 4.0
        add_hair_strand(p["Head__hair"], [
            (Vector((math.sin(u * 1.1) * 0.13, -0.06, 0.18)), 0.046, 0.028),
            (Vector((math.sin(u * 1.2) * 0.19, 0.05, 0.26 - abs(u) * 0.05)), 0.040, 0.022),
            (Vector((math.sin(u * 1.3) * 0.24, 0.19, 0.24 - abs(u) * 0.08)), 0.012, 0.008),
        ])
    # Left-temple swept salmon-pink bangs framing face opposite bone mask
    for i in range(0, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((0.05 + u * 0.11, -0.09, 0.155)), 0.034, 0.020),
            (Vector((0.07 + u * 0.11, -0.175, 0.085)), 0.025, 0.013),
            (Vector((0.08 + u * 0.11, -0.182, 0.015)), 0.008, 0.005),
        ])
    # Iconic asymmetric grotesque right-side bone mask (character RIGHT = Unity +X = Blender -X!)
    add_ellipsoid(p["Head__mask"], Vector((-0.125, -0.118, 0.024)), 0.125, 0.118, 0.170, segs=14, rings=10, rot_euler=(0.08, -0.18, 0.30))
    add_tube(p["Head__mask"], [
        (Vector((-0.175, -0.120, 0.125)), 0.048),
        (Vector((-0.260, -0.050, 0.195)), 0.036),
        (Vector((-0.310, 0.048, 0.228)), 0.016),
    ], segs=8)
    add_tube(p["Head__mask"], [
        (Vector((-0.188, -0.112, -0.055)), 0.044),
        (Vector((-0.252, -0.062, -0.012)), 0.028),
        (Vector((-0.282, 0.020, 0.018)), 0.012),
    ], segs=8)

    # 4 FULL SCULPTED MUSCULAR ARMS with 5-finger hands & black wrist/bicep tattoos!
    for slot_s, slot_m, side, length, rad in [
        ("ArmL__skin", "ArmL__mark", 1.0, 0.56, 0.092),
        ("ArmR__skin", "ArmR__mark", -1.0, 0.56, 0.092),
        ("ArmL2__skin", "ArmL2__mark", 1.0, 0.52, 0.080),
        ("ArmR2__skin", "ArmR2__mark", -1.0, 0.52, 0.080),
    ]:
        build_sculpted_arm(p[slot_s], p[slot_s], p[slot_m], side=side, length=length, radius=rad, sleeve_frac=0.0)
        for zf, rf in ((-0.22, 0.82), (-0.78, 0.74), (-0.88, 0.72)):
            add_torus(p[slot_m], rad * rf, 0.009, major_segs=16, minor_segs=6, center=(side * 0.012 * (-zf), 0.0, length * zf))

    # Wide black pleated hakama + sturdy boots
    build_sculpted_leg(p["LegL__black"], p["LegL__shoe"], length=0.86, radius=0.115, hakama=True, boot_height=0.16)
    build_sculpted_leg(p["LegR__black"], p["LegR__shoe"], length=0.86, radius=0.115, hakama=True, boot_height=0.16)

    export_char_fbx(p, "jjk_char_heian_sukuna.fbx")


# ---------------------------------------------------------------------------
# 4. Satoru Gojo (五条悟 · 新宿决战装 ~1.90m)
# ---------------------------------------------------------------------------
def build_gojo():
    clear_scene()
    p = make_bmesh_dict([
        "Body__black", "Body__white",
        "Head__skin", "Head__face", "Head__hair",
        "ArmL__black", "ArmL__skin", "ArmR__black", "ArmR__skin",
        "LegL__white", "LegL__shoe", "LegR__white", "LegR__shoe",
    ])
    # Sleek tight black Toji-style compression shirt + white waist sash
    build_sculpted_torso(p["Body__black"], z_hip=0.88, z_shoulder=1.46, w_hip=0.17, w_waist=0.15,
                         w_chest=0.238, d_hip=0.112, d_waist=0.105, d_chest=0.145, muscular=True)
    add_obi_sash(p["Body__white"], z_center=0.94, rx=0.185, ry=0.125, height=0.095, knot_back=False)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.06, neck_len=0.16)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.02, 0.075)), 0.168, 0.172, 0.142, segs=16, rings=10)
    # Lush fluffy layered snowy-white spiky hair (full silhouette!)
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.015, 0.088)), 0.178, 0.180, 0.148, segs=16, rings=10)
    for i in range(-6, 7):
        u = i / 6.0
        a = u * 1.55
        add_hair_strand(p["Head__hair"], [
            (Vector((math.sin(a) * 0.11, -0.03, 0.165)), 0.054, 0.034),
            (Vector((math.sin(a) * 0.21, 0.02 + (abs(i) % 2) * 0.04, 0.26 + (1.0 - abs(u)) * 0.06)), 0.044, 0.026),
            (Vector((math.sin(a) * 0.27, 0.10 + (abs(i) % 2) * 0.06, 0.29 - abs(u) * 0.09)), 0.014, 0.009),
        ])
    for i in range(-3, 4):
        u = i / 3.0
        add_hair_strand(p["Head__hair"], [
            (Vector((u * 0.12, -0.09, 0.14)), 0.030, 0.016),
            (Vector((u * 0.14, -0.17, 0.08 + (abs(i) % 2) * 0.02)), 0.022, 0.012),
            (Vector((u * 0.145, -0.185, 0.035 - abs(u) * 0.02)), 0.008, 0.005),
        ])
    for side in (-1.0, 1.0):
        for off_y in (-0.06, -0.12):
            add_hair_strand(p["Head__hair"], [
                (Vector((side * 0.140, off_y * 0.6, 0.12)), 0.032, 0.018),
                (Vector((side * 0.158, off_y, 0.04)), 0.026, 0.014),
                (Vector((side * 0.152, off_y * 0.9, -0.04)), 0.009, 0.005),
            ])

    # Long fitted black sleeves + sculpted hands
    build_sculpted_arm(p["ArmL__black"], p["ArmL__skin"], p["ArmL__black"], side=1.0, length=0.49, radius=0.068, sleeve_frac=0.88)
    build_sculpted_arm(p["ArmR__black"], p["ArmR__skin"], p["ArmR__black"], side=-1.0, length=0.49, radius=0.068, sleeve_frac=0.88)

    # Baggy pleated white Shinjuku martial trousers + sleek black martial shoes
    build_sculpted_leg(p["LegL__white"], p["LegL__shoe"], length=0.82, radius=0.090, baggy=True, boot_height=0.10)
    build_sculpted_leg(p["LegR__white"], p["LegR__shoe"], length=0.82, radius=0.090, baggy=True, boot_height=0.10)

    export_char_fbx(p, "jjk_char_gojo.fbx")


# ---------------------------------------------------------------------------
# 5. Yujo (乙骨忧太 · 骨条悟 — Ch. 261-263 Stitched Forehead + Gojo Frame!)
# ---------------------------------------------------------------------------
def build_yujo():
    clear_scene()
    p = make_bmesh_dict([
        "Body__coat", "Body__white",
        "Head__skin", "Head__face", "Head__hair", "Head__stitch",
        "ArmL__coat", "ArmL__skin", "ArmR__coat", "ArmR__skin",
        "LegL__coat", "LegL__shoe", "LegR__coat", "LegR__shoe",
    ])
    # Tall Gojo frame in dark high-collar Shinjuku battle coat + flared hem + white inner rim
    build_sculpted_torso(p["Body__coat"], z_hip=0.88, z_shoulder=1.48, w_hip=0.175, w_waist=0.155,
                         w_chest=0.238, d_hip=0.115, d_waist=0.108, d_chest=0.145, muscular=False, flared_bottom=0.08)
    add_torus(p["Body__coat"], 0.125, 0.036, major_segs=20, minor_segs=8, center=(0.0, 0.0, 1.48), sx=1.08, sy=0.92)
    add_pleated_skirt(p["Body__coat"], z_top=0.94, z_bot=0.62, rx_top=0.19, rx_bot=0.28, ry_top=0.13, ry_bot=0.21, pleats=10, amp=0.016, open_front=True)
    add_obi_sash(p["Body__white"], z_center=0.94, rx=0.185, ry=0.126, height=0.085, knot_back=False)

    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.07, neck_len=0.16)
    # PROMINENT 3D Black Kenjaku Forehead Suture Line & 12 Stitch Staples across brow!
    suture_pts = []
    for k in range(13):
        u = k / 12.0 - 0.5
        x = u * 0.275
        y = -math.cos(u * 1.45) * 0.158 - 0.014
        z = 0.082 + math.cos(u * 3.0) * 0.010
        suture_pts.append((Vector((x, y, z)), 0.0085))
    add_tube(p["Head__stitch"], suture_pts, segs=8)
    for k in range(12):
        u = (k + 0.5) / 12.0 - 0.5
        x = u * 0.255
        y = -math.cos(u * 1.45) * 0.162 - 0.014
        z = 0.082 + math.cos(u * 3.0) * 0.010
        add_tube(p["Head__stitch"], [(Vector((x, y, z - 0.022)), 0.006), (Vector((x, y, z + 0.022)), 0.006)], segs=6)

    # White Gojo spiky hair parted slightly to clearly expose the iconic forehead suture stitches!
    add_ellipsoid(p["Head__hair"], Vector((0.0, 0.032, 0.095)), 0.164, 0.166, 0.132, segs=16, rings=10)
    for i in range(-5, 6):
        u = i / 5.0
        a = u * 1.45
        add_hair_strand(p["Head__hair"], [
            (Vector((math.sin(a) * 0.11, 0.0, 0.175)), 0.044, 0.026),
            (Vector((math.sin(a) * 0.19, 0.05 + (i % 2) * 0.03, 0.25 + (1.0 - abs(u)) * 0.04)), 0.036, 0.021),
            (Vector((math.sin(a) * 0.24, 0.14 + (i % 2) * 0.04, 0.26 - abs(u) * 0.08)), 0.012, 0.008),
        ])
    for side in (-1.0, 1.0):
        for off_y in (-0.06, -0.12):
            add_hair_strand(p["Head__hair"], [
                (Vector((side * 0.125, off_y * 0.6, 0.145)), 0.032, 0.018),
                (Vector((side * 0.156, off_y, 0.055)), 0.026, 0.014),
                (Vector((side * 0.156, off_y * 0.95, -0.035)), 0.009, 0.005),
            ])

    build_sculpted_arm(p["ArmL__coat"], p["ArmL__skin"], p["ArmL__coat"], side=1.0, length=0.50, radius=0.068, sleeve_frac=0.88)
    build_sculpted_arm(p["ArmR__coat"], p["ArmR__skin"], p["ArmR__coat"], side=-1.0, length=0.50, radius=0.068, sleeve_frac=0.88)
    build_sculpted_leg(p["LegL__coat"], p["LegL__shoe"], length=0.82, radius=0.088, baggy=True, boot_height=0.14)
    build_sculpted_leg(p["LegR__coat"], p["LegR__shoe"], length=0.82, radius=0.088, baggy=True, boot_height=0.14)

    export_char_fbx(p, "jjk_char_yujo.fbx")


# ---------------------------------------------------------------------------
# 6. Hajime Kashimo (鹿紫云一 — pairs with jjk_kashimo_hair/peashooter/mba_crest)
# ---------------------------------------------------------------------------
def build_kashimo():
    clear_scene()
    p = make_bmesh_dict([
        "Body__haori", "Body__wrap",
        "Head__skin", "Head__face",
        "ArmL__haori", "ArmL__bandage", "ArmL__skin",
        "ArmR__haori", "ArmR__bandage", "ArmR__skin",
        "LegL__haori", "LegL__bandage", "LegL__tabi",
        "LegR__haori", "LegR__bandage", "LegR__tabi",
    ])
    build_sculpted_torso(p["Body__haori"], z_hip=0.86, z_shoulder=1.44, w_hip=0.18, w_waist=0.155,
                         w_chest=0.235, d_hip=0.12, d_waist=0.11, d_chest=0.145, flared_bottom=0.10)
    add_sculpted_collar_v(p["Body__wrap"], z_top=1.44, z_bottom=1.06, width=0.145, y_front=-0.132, thick=0.028)
    add_obi_sash(p["Body__wrap"], z_center=0.94, rx=0.195, ry=0.135, height=0.15, knot_back=True)
    add_pleated_skirt(p["Body__haori"], z_top=0.92, z_bot=0.72, rx_top=0.19, rx_bot=0.255, ry_top=0.13, ry_bot=0.18, pleats=10, amp=0.015)

    # Head attached to normalHeadRoot in Unity (so Peashooter head swap still toggles cleanly!)
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.05, neck_len=0.16)

    for s_h, s_b, s_s, side in [("ArmL__haori", "ArmL__bandage", "ArmL__skin", 1.0), ("ArmR__haori", "ArmR__bandage", "ArmR__skin", -1.0)]:
        build_sculpted_arm(p[s_h], p[s_s], None, side=side, length=0.47, radius=0.074, sleeve_frac=0.52, flare_cuff=True)
        for zf in (-0.56, -0.66, -0.76, -0.86):
            add_torus(p[s_b], 0.056, 0.014, major_segs=14, minor_segs=6, center=(side * 0.038, 0.0, 0.47 * zf))

    for l_h, l_b, l_t in [("LegL__haori", "LegL__bandage", "LegL__tabi"), ("LegR__haori", "LegR__bandage", "LegR__tabi")]:
        build_sculpted_leg(p[l_h], p[l_t], length=0.79, radius=0.092, hakama=True, boot_height=0.08)
        for zf in (-0.52, -0.60, -0.68, -0.76):
            add_torus(p[l_b], 0.076, 0.018, major_segs=16, minor_segs=6, center=(0.0, 0.0, 0.79 * zf))

    export_char_fbx(p, "jjk_char_kashimo.fbx")


def build_kashimo_staff():
    clear_scene()
    p = make_bmesh_dict(["Body__staff", "Body__band", "Body__gold"])
    # Long Nyoi staff aligned along Blender -Y (Unity +Z) matching original pivot
    add_tube(p["Body__staff"], [(Vector((0.0, 1.50, 0.0)), 0.036), (Vector((0.0, -1.50, 0.0)), 0.036)], segs=14)
    for y in (-1.22, -1.04, 1.04, 1.22):
        add_torus(p["Body__band"], 0.044, 0.014, major_segs=18, minor_segs=8, center=(0.0, y, 0.0), rot_euler=(math.pi * 0.5, 0.0, 0.0))
    add_ellipsoid(p["Body__gold"], Vector((0.0, -1.58, 0.0)), 0.105, 0.105, 0.105, segs=16, rings=12)
    add_ellipsoid(p["Body__gold"], Vector((0.0, 1.58, 0.0)), 0.095, 0.095, 0.095, segs=16, rings=12)
    export_prop_fbx(p, "jjk_kashimo_staff.fbx")


if __name__ == "__main__":
    build_meguna()
    build_kamutoke()
    build_heian_sukuna()
    build_gojo()
    build_yujo()
    build_kashimo()
    build_kashimo_staff()
    print("[CAST_1_3] EXPORTED ALL HERO + R1/R2/R10 CHARACTER & WEAPON FBX FILES!")
