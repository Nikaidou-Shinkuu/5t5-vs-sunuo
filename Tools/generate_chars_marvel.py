"""
Blender 5.x Generator 5: Marvel Crossover Easter Egg (Round 13) Rigs & Props.
Exports 10 FBX files to Assets/Resources/Models/:
  - jjk_char_fat_spidey.fbx    (Very chubby pot-belly Fat Spider-Man)
  - jjk_char_clown_spidey.fbx  (Fat Clown Spider-Man for [Q] 流逝凄惨庭)
  - jjk_char_mj_spidey.fbx     (Sleek Spider-Man ally summoned by [F] MJ!)
  - jjk_char_dog_guard.fbx     (Humanoid Dog-Head Security Guard)
  - jjk_char_narrator.fbx      (Bald Military-Uniform Narrator with pointer baton)
  - jjk_char_raccoon.fbx       (Charging Raccoon wearing crisp white crew socks!)
  - jjk_char_antman.fbx        (Ant-Man bursting out of Sukuna after 5s)
  - jjk_prop_sausage.fbx       (Giant red ham sausage held in right hand)
  - jjk_prop_phone.fbx         (Smartphone for intro cutscene)
  - jjk_restaurant_67.fbx      (67 Restaurant circular diner domain enclosure)

Coordinate convention (matches char_sculpt_lib.py):
  Blender -Y = Front, +X = Character Left, +Z = Up.
Run: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_chars_marvel.py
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
    add_hair_strand, build_sculpted_torso, add_obi_sash, add_pleated_skirt,
    build_anime_head_and_face, build_sculpted_arm, build_sculpted_leg,
    export_char_fbx,
)


def _add_chest_spider(bm, y_front=-0.28, z_center=1.22, scale=1.0):
    add_ellipsoid(bm, Vector((0.0, y_front, z_center)), 0.030 * scale, 0.014, 0.052 * scale, segs=10, rings=8)
    add_ellipsoid(bm, Vector((0.0, y_front, z_center + 0.050 * scale)), 0.022 * scale, 0.012, 0.024 * scale, segs=8, rings=6)
    for side in (-1.0, 1.0):
        for k in range(4):
            ang = (-0.55 + k * 0.38)
            dy = 0.015 * scale
            p0 = Vector((side * 0.022 * scale, y_front, z_center + 0.015 * scale))
            p1 = Vector((side * (0.092 + (k % 2) * 0.022) * scale, y_front + dy, z_center + ang * 0.14 * scale + 0.04 * scale))
            p2 = Vector((side * (0.145 + (k % 2) * 0.025) * scale, y_front + dy * 2.2, z_center + ang * 0.22 * scale - (0.03 if k < 2 else -0.02) * scale))
            add_tube(bm, [(p0, 0.008 * scale), (p1, 0.007 * scale), (p2, 0.005 * scale)], segs=6)


# ---------------------------------------------------------------------------
# 1. Fat Spider-Man (胖蜘蛛侠)
# ---------------------------------------------------------------------------
def build_fat_spidey():
    clear_scene()
    p = make_bmesh_dict([
        "Body__red", "Body__blue", "Body__black",
        "Head__red", "Head__face",
        "ArmL__red", "ArmL__blue",
        "ArmR__red", "ArmR__blue",
        "LegL__blue", "LegL__red",
        "LegR__blue", "LegR__red",
    ])
    # Huge lovable chubby torso + protruding pot belly!
    build_sculpted_torso(p["Body__red"], z_hip=0.80, z_shoulder=1.44,
                         w_hip=0.28, w_waist=0.33, w_chest=0.30,
                         d_hip=0.22, d_waist=0.28, d_chest=0.24, segs=22)
    # Big round protruding front belly sphere
    add_ellipsoid(p["Body__red"], Vector((0.0, -0.15, 1.06)), 0.31, 0.27, 0.26, segs=20, rings=14)
    # Classic blue side panels wrapping round belly
    for side in (-1.0, 1.0):
        add_ellipsoid(p["Body__blue"], Vector((side * 0.24, 0.02, 1.08)), 0.13, 0.20, 0.24, segs=14, rings=10)
    # Blue pelvis briefs / belt
    add_ellipsoid(p["Body__blue"], Vector((0.0, -0.03, 0.85)), 0.295, 0.25, 0.12, segs=18, rings=10)
    add_torus(p["Body__red"], 0.295, 0.026, major_segs=24, minor_segs=8, center=(0.0, -0.04, 0.90), sx=1.0, sy=0.85)
    # Bold black chest spider emblem curving across protruding belly-chest
    _add_chest_spider(p["Body__black"], y_front=-0.355, z_center=1.22, scale=1.18)

    # Chunky round masked Spider-Man head (slightly thicker cheeks)
    build_anime_head_and_face(p["Head__red"], p["Head__face"], scale=1.12, neck_len=0.14)
    # Double chin fullness
    add_ellipsoid(p["Head__red"], Vector((0.0, -0.03, -0.14)), 0.13, 0.11, 0.075, segs=12, rings=8)

    # Thick chubby arms (red shoulder/forearm, blue inner upper arm)
    build_sculpted_arm(p["ArmL__red"], p["ArmL__blue"], p["ArmL__red"], side=1.0,
                       length=0.46, radius=0.095, sleeve_frac=0.45, hand_bm=p["ArmL__red"], fist=True)
    build_sculpted_arm(p["ArmR__red"], p["ArmR__blue"], p["ArmR__red"], side=-1.0,
                       length=0.46, radius=0.095, sleeve_frac=0.45, hand_bm=p["ArmR__red"], fist=True)

    # Chunky legs (blue thigh, red Spider-Man boots)
    build_sculpted_leg(p["LegL__blue"], p["LegL__red"], length=0.76, radius=0.125, baggy=True, boot_height=0.34)
    build_sculpted_leg(p["LegR__blue"], p["LegR__red"], length=0.76, radius=0.125, baggy=True, boot_height=0.34)

    export_char_fbx(p, "jjk_char_fat_spidey.fbx", subsurf_exclude=("face", "black"))


# ---------------------------------------------------------------------------
# 2. Clown Fat Spider-Man (小丑形态 — [Q] 流逝凄惨庭)
# ---------------------------------------------------------------------------
def build_clown_spidey():
    clear_scene()
    p = make_bmesh_dict([
        "Body__suit", "Body__ruffle", "Body__buttons",
        "Head__skin", "Head__face", "Head__wig1", "Head__wig2", "Head__nose",
        "ArmL__suit", "ArmL__glove",
        "ArmR__suit", "ArmR__glove",
        "LegL__suit", "LegL__shoe",
        "LegR__suit", "LegR__shoe",
    ])
    # Very chubby baggy clown jumpsuit
    build_sculpted_torso(p["Body__suit"], z_hip=0.80, z_shoulder=1.44,
                         w_hip=0.30, w_waist=0.35, w_chest=0.31,
                         d_hip=0.24, d_waist=0.30, d_chest=0.25, segs=22)
    add_ellipsoid(p["Body__suit"], Vector((0.0, -0.16, 1.06)), 0.33, 0.28, 0.27, segs=20, rings=14)
    # Wide pleated white clown collar ruffle
    add_pleated_skirt(p["Body__ruffle"], z_top=1.47, z_bot=1.35, rx_top=0.14, rx_bot=0.34,
                      ry_top=0.13, ry_bot=0.30, pleats=14, amp=0.036)
    # 3 huge oversized red clown pom-pom buttons down the belly
    for bz, by in ((1.28, -0.34), (1.13, -0.43), (0.98, -0.40)):
        add_ellipsoid(p["Body__buttons"], Vector((0.0, by, bz)), 0.055, 0.042, 0.055, segs=12, rings=8)

    # White-painted clown head + puffy dual-tone curly wig + BIG red round nose!
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.10, neck_len=0.14)
    add_ellipsoid(p["Head__nose"], Vector((0.0, -0.20, -0.025)), 0.056, 0.056, 0.056, segs=12, rings=10)
    # Big curly afro tufts on left & right & top
    for i in range(5):
        a = -0.3 + i * 0.35
        add_ellipsoid(p["Head__wig1"], Vector((0.18 + 0.03 * math.sin(a * 2.0), 0.02 + math.cos(a) * 0.06, 0.04 + math.sin(a) * 0.11)),
                      0.095, 0.095, 0.095, segs=12, rings=8)
        add_ellipsoid(p["Head__wig2"], Vector((-0.18 - 0.03 * math.sin(a * 2.0), 0.02 + math.cos(a) * 0.06, 0.04 + math.sin(a) * 0.11)),
                      0.095, 0.095, 0.095, segs=12, rings=8)
    for ox in (-0.11, 0.0, 0.11):
        add_ellipsoid(p["Head__wig1" if ox >= 0 else "Head__wig2"], Vector((ox, 0.09, 0.15)), 0.095, 0.09, 0.085, segs=12, rings=8)

    build_sculpted_arm(p["ArmL__suit"], p["ArmL__glove"], p["ArmL__ruffle"] if "ArmL__ruffle" in p else p["ArmL__glove"],
                       side=1.0, length=0.46, radius=0.098, sleeve_frac=0.76, flare_cuff=True, hand_bm=p["ArmL__glove"], fist=True)
    build_sculpted_arm(p["ArmR__suit"], p["ArmR__glove"], p["ArmR__glove"],
                       side=-1.0, length=0.46, radius=0.098, sleeve_frac=0.76, flare_cuff=True, hand_bm=p["ArmR__glove"], fist=True)

    # Oversized floppy red clown shoes!
    build_sculpted_leg(p["LegL__suit"], p["LegL__shoe"], length=0.76, radius=0.125, baggy=True, boot_height=0.16)
    build_sculpted_leg(p["LegR__suit"], p["LegR__shoe"], length=0.76, radius=0.125, baggy=True, boot_height=0.16)
    add_ellipsoid(p["LegL__shoe"], Vector((0.0, -0.22, -0.73)), 0.125, 0.24, 0.090, segs=14, rings=8)
    add_ellipsoid(p["LegR__shoe"], Vector((0.0, -0.22, -0.73)), 0.125, 0.24, 0.090, segs=14, rings=8)

    export_char_fbx(p, "jjk_char_clown_spidey.fbx", subsurf_exclude=("face", "nose", "buttons"))


# ---------------------------------------------------------------------------
# 3. MJ Summon Spider-Man (标准矫健身材蜘蛛侠 — [F] MJ!)
# ---------------------------------------------------------------------------
def build_mj_spidey():
    clear_scene()
    p = make_bmesh_dict([
        "Body__red", "Body__blue", "Body__black",
        "Head__red", "Head__face",
        "ArmL__red", "ArmL__blue",
        "ArmR__red", "ArmR__blue",
        "LegL__blue", "LegL__red",
        "LegR__blue", "LegR__red",
    ])
    build_sculpted_torso(p["Body__red"], z_hip=0.84, z_shoulder=1.42,
                         w_hip=0.175, w_waist=0.145, w_chest=0.228,
                         d_hip=0.118, d_waist=0.105, d_chest=0.142, muscular=True, segs=20)
    for side in (-1.0, 1.0):
        add_ellipsoid(p["Body__blue"], Vector((side * 0.155, 0.02, 1.08)), 0.068, 0.11, 0.18, segs=12, rings=8)
    add_ellipsoid(p["Body__blue"], Vector((0.0, 0.0, 0.87)), 0.18, 0.125, 0.08, segs=16, rings=8)
    _add_chest_spider(p["Body__black"], y_front=-0.165, z_center=1.22, scale=0.88)

    build_anime_head_and_face(p["Head__red"], p["Head__face"], scale=0.98, neck_len=0.14)
    build_sculpted_arm(p["ArmL__red"], p["ArmL__blue"], p["ArmL__red"], side=1.0,
                       length=0.47, radius=0.066, sleeve_frac=0.45, hand_bm=p["ArmL__red"], fist=True)
    build_sculpted_arm(p["ArmR__red"], p["ArmR__blue"], p["ArmR__red"], side=-1.0,
                       length=0.47, radius=0.066, sleeve_frac=0.45, hand_bm=p["ArmR__red"], fist=True)
    build_sculpted_leg(p["LegL__blue"], p["LegL__red"], length=0.78, radius=0.084, boot_height=0.36)
    build_sculpted_leg(p["LegR__blue"], p["LegR__red"], length=0.78, radius=0.084, boot_height=0.36)

    export_char_fbx(p, "jjk_char_mj_spidey.fbx", subsurf_exclude=("face", "black"))


# ---------------------------------------------------------------------------
# 4. Dog Guard (汪汪警卫 · 人形狗头)
# ---------------------------------------------------------------------------
def build_dog_guard():
    clear_scene()
    p = make_bmesh_dict([
        "Body__uniform", "Body__belt", "Body__gold",
        "Head__fur", "Head__face", "Head__snout", "Head__cap",
        "ArmL__uniform", "ArmL__fur",
        "ArmR__uniform", "ArmR__fur",
        "LegL__uniform", "LegL__shoe",
        "LegR__uniform", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__uniform"], z_hip=0.84, z_shoulder=1.44,
                         w_hip=0.195, w_waist=0.175, w_chest=0.255,
                         d_hip=0.130, d_waist=0.120, d_chest=0.160, muscular=True, segs=20)
    add_obi_sash(p["Body__belt"], z_center=0.92, rx=0.195, ry=0.135, height=0.075, knot_back=False)
    add_bevel_box(p["Body__gold"], (0.0, -0.145, 0.92), 0.075, 0.025, 0.065, bevel=0.008)
    # Security badge on left chest (+X) & shoulder epaulettes
    add_ellipsoid(p["Body__gold"], Vector((0.105, -0.165, 1.28)), 0.036, 0.015, 0.042, segs=8, rings=6)
    for side in (-1.0, 1.0):
        add_bevel_box(p["Body__gold"], (side * 0.21, 0.0, 1.44), 0.095, 0.075, 0.024, bevel=0.005)

    # Humanoid canine head: furry base + protruding snout + black nose tip + perked dog ears + guard cap
    build_anime_head_and_face(p["Head__fur"], p["Head__face"], scale=1.06, neck_len=0.14)
    # Canine muzzle extending forward (-Y)
    add_tube(p["Head__snout"], [
        (Vector((0.0, -0.10, -0.045)), 0.088),
        (Vector((0.0, -0.22, -0.055)), 0.068),
        (Vector((0.0, -0.30, -0.060)), 0.048),
    ], segs=12, rx_scale=1.05, ry_scale=0.82)
    add_ellipsoid(p["Head__cap"], Vector((0.0, -0.325, -0.048)), 0.038, 0.028, 0.028, segs=10, rings=8)
    # Tall perked dog ears poking out either side
    for side in (-1.0, 1.0):
        add_tube(p["Head__fur"], [
            (Vector((side * 0.115, 0.01, 0.13)), 0.052),
            (Vector((side * 0.155, -0.01, 0.25)), 0.036),
            (Vector((side * 0.175, -0.02, 0.34)), 0.014),
        ], segs=8, rx_scale=1.1, ry_scale=0.6)
    # Peaked security guard cap + gold crest
    add_ellipsoid(p["Head__cap"], Vector((0.0, 0.01, 0.165)), 0.158, 0.165, 0.065, segs=18, rings=8)
    add_bevel_box(p["Head__cap"], (0.0, -0.15, 0.125), 0.19, 0.12, 0.020, rot_euler=(0.24, 0.0, 0.0), bevel=0.005)
    add_ellipsoid(p["Body__gold"], Vector((0.0, -0.145, 0.18)), 0.028, 0.014, 0.030, segs=8, rings=6)

    build_sculpted_arm(p["ArmL__uniform"], p["ArmL__fur"], p["Body__gold"], side=1.0, length=0.48, radius=0.074, sleeve_frac=0.84, hand_bm=p["ArmL__fur"], fist=True)
    build_sculpted_arm(p["ArmR__uniform"], p["ArmR__fur"], p["Body__gold"], side=-1.0, length=0.48, radius=0.074, sleeve_frac=0.84, hand_bm=p["ArmR__fur"], fist=True)
    build_sculpted_leg(p["LegL__uniform"], p["LegL__shoe"], length=0.80, radius=0.092, baggy=True, boot_height=0.22)
    build_sculpted_leg(p["LegR__uniform"], p["LegR__shoe"], length=0.80, radius=0.092, baggy=True, boot_height=0.22)

    export_char_fbx(p, "jjk_char_dog_guard.fbx", subsurf_exclude=("face", "gold"))


# ---------------------------------------------------------------------------
# 5. Military Bald Narrator (讲解师 · 军装光头)
# ---------------------------------------------------------------------------
def build_narrator():
    clear_scene()
    p = make_bmesh_dict([
        "Body__olive", "Body__belt", "Body__gold",
        "Head__skin", "Head__face",
        "ArmL__olive", "ArmL__skin",
        "ArmR__olive", "ArmR__skin", "ArmR__baton",
        "LegL__olive", "LegL__shoe",
        "LegR__olive", "LegR__shoe",
    ])
    build_sculpted_torso(p["Body__olive"], z_hip=0.84, z_shoulder=1.45,
                         w_hip=0.20, w_waist=0.18, w_chest=0.265,
                         d_hip=0.13, d_waist=0.125, d_chest=0.165, muscular=True, segs=20)
    add_obi_sash(p["Body__belt"], z_center=0.92, rx=0.20, ry=0.14, height=0.075, knot_back=False)
    add_bevel_box(p["Body__gold"], (0.0, -0.15, 0.92), 0.08, 0.025, 0.065, bevel=0.008)
    # Military shoulder boards, chest medals & high stiff collar
    add_torus(p["Body__olive"], 0.092, 0.030, major_segs=18, minor_segs=8, center=(0.0, 0.0, 1.47), sx=1.1, sy=1.0)
    for side in (-1.0, 1.0):
        add_bevel_box(p["Body__gold"], (side * 0.22, 0.0, 1.45), 0.10, 0.075, 0.025, bevel=0.005)
    for mi in range(3):
        add_bevel_box(p["Body__gold"], (0.09 + mi * 0.032, -0.165, 1.28), 0.024, 0.015, 0.038, bevel=0.003)

    # Completely smooth shiny bald cranium (no hair!)
    build_anime_head_and_face(p["Head__skin"], p["Head__face"], scale=1.02, neck_len=0.14)
    add_ellipsoid(p["Head__skin"], Vector((0.0, 0.01, 0.065)), 0.145, 0.148, 0.128, segs=18, rings=12)

    build_sculpted_arm(p["ArmL__olive"], p["ArmL__skin"], p["Body__gold"], side=1.0, length=0.48, radius=0.075, sleeve_frac=0.86, fist=True)
    build_sculpted_arm(p["ArmR__olive"], p["ArmR__skin"], p["Body__gold"], side=-1.0, length=0.48, radius=0.075, sleeve_frac=0.86, fist=True)
    # Commanding pointer baton extending forward in right hand
    add_tube(p["ArmR__baton"], [
        (Vector((-0.01, 0.02, -0.47)), 0.018),
        (Vector((-0.01, -0.78, -0.45)), 0.011),
    ], segs=10)
    add_ellipsoid(p["ArmR__baton"], Vector((-0.01, -0.79, -0.45)), 0.020, 0.020, 0.020, segs=8, rings=6)

    build_sculpted_leg(p["LegL__olive"], p["LegL__shoe"], length=0.80, radius=0.094, baggy=True, boot_height=0.28)
    build_sculpted_leg(p["LegR__olive"], p["LegR__shoe"], length=0.80, radius=0.094, baggy=True, boot_height=0.28)

    export_char_fbx(p, "jjk_char_narrator.fbx", subsurf_exclude=("face", "gold"))


# ---------------------------------------------------------------------------
# 6. White-Sock Raccoon (穿白袜浣熊 — [E] 砸口)
# ---------------------------------------------------------------------------
def build_raccoon():
    clear_scene()
    p = make_bmesh_dict([
        "Raccoon__fur", "Raccoon__dark", "Raccoon__tail", "Raccoon__whitesock", "Raccoon__face",
    ])
    # Plump charging raccoon body (front = -Y)
    add_ellipsoid(p["Raccoon__fur"], Vector((0.0, 0.02, 0.42)), 0.25, 0.36, 0.22, segs=16, rings=12)
    # Round head + dark eye mask + pointed ears + cute muzzle
    add_ellipsoid(p["Raccoon__fur"], Vector((0.0, -0.34, 0.56)), 0.19, 0.19, 0.16, segs=16, rings=10)
    add_ellipsoid(p["Raccoon__dark"], Vector((0.0, -0.46, 0.58)), 0.16, 0.06, 0.065, segs=12, rings=8)
    add_ellipsoid(p["Raccoon__fur"], Vector((0.0, -0.51, 0.51)), 0.085, 0.095, 0.065, segs=10, rings=8)
    add_ellipsoid(p["Raccoon__dark"], Vector((0.0, -0.59, 0.52)), 0.028, 0.025, 0.024, segs=8, rings=6)
    for sx in (-1.0, 1.0):
        add_ellipsoid(p["Raccoon__fur"], Vector((sx * 0.13, -0.31, 0.72)), 0.055, 0.038, 0.075, segs=8, rings=6, rot_euler=(0.0, -sx * 0.22, 0.0))
        add_ellipsoid(p["Raccoon__dark"], Vector((sx * 0.13, -0.33, 0.72)), 0.034, 0.022, 0.050, segs=8, rings=6)
    # Curved UV face patch across front of head for glowing comic eyes
    uv_layer = p["Raccoon__face"].loops.layers.uv.verify()
    v0 = p["Raccoon__face"].verts.new(Vector((-0.14, -0.525, 0.50)))
    v1 = p["Raccoon__face"].verts.new(Vector((0.14, -0.525, 0.50)))
    v2 = p["Raccoon__face"].verts.new(Vector((0.14, -0.525, 0.68)))
    v3 = p["Raccoon__face"].verts.new(Vector((-0.14, -0.525, 0.68)))
    f = p["Raccoon__face"].faces.new((v0, v1, v2, v3))
    for lp, uv in zip(f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))):
        lp[uv_layer].uv = uv
    # Bushy striped tail arching upward behind (+Y)
    add_tube(p["Raccoon__tail"], [
        (Vector((0.0, 0.30, 0.44)), 0.10),
        (Vector((0.0, 0.52, 0.54)), 0.135),
        (Vector((0.0, 0.70, 0.68)), 0.11),
        (Vector((0.0, 0.78, 0.76)), 0.065),
    ], segs=12)
    for ty, tz in ((0.44, 0.50), (0.60, 0.60)):
        add_torus(p["Raccoon__dark"], 0.118, 0.028, major_segs=14, minor_segs=6, center=(0.0, ty, tz), rot_euler=(0.75, 0.0, 0.0))
    # 4 legs with unmistakable tall CRISP WHITE CREW SOCKS!
    for sx in (-1.0, 1.0):
        for sy in (-0.22, 0.22):
            add_tube(p["Raccoon__fur"], [
                (Vector((sx * 0.16, sy, 0.34)), 0.072),
                (Vector((sx * 0.17, sy, 0.20)), 0.065),
            ], segs=10)
            # Crisp bright tall white sock + paw
            add_tube(p["Raccoon__whitesock"], [
                (Vector((sx * 0.17, sy, 0.24)), 0.074),
                (Vector((sx * 0.17, sy, 0.07)), 0.068),
            ], segs=10)
            add_torus(p["Raccoon__whitesock"], 0.074, 0.016, major_segs=12, minor_segs=6, center=(sx * 0.17, sy, 0.24))
            add_ellipsoid(p["Raccoon__whitesock"], Vector((sx * 0.17, sy - 0.055, 0.05)), 0.072, 0.10, 0.052, segs=10, rings=8)

    export_char_fbx(p, "jjk_char_raccoon.fbx", subsurf_exclude=("face", "whitesock"))


# ---------------------------------------------------------------------------
# 7. Ant-Man (蚁人 — [C] 蚁人去哪里了)
# ---------------------------------------------------------------------------
def build_antman():
    clear_scene()
    p = make_bmesh_dict([
        "Body__red", "Body__dark", "Body__silver",
        "Head__silver", "Head__visor",
        "ArmL__red", "ArmL__dark",
        "ArmR__red", "ArmR__dark",
        "LegL__dark", "LegL__red",
        "LegR__dark", "LegR__red",
    ])
    build_sculpted_torso(p["Body__dark"], z_hip=0.84, z_shoulder=1.42,
                         w_hip=0.17, w_waist=0.145, w_chest=0.225,
                         d_hip=0.115, d_waist=0.105, d_chest=0.142, muscular=True, segs=18)
    add_bevel_box(p["Body__red"], (0.0, -0.14, 1.24), 0.20, 0.06, 0.26, bevel=0.018)
    add_obi_sash(p["Body__silver"], z_center=0.92, rx=0.175, ry=0.125, height=0.06, knot_back=False)
    add_ellipsoid(p["Body__red"], Vector((0.0, -0.14, 0.92)), 0.05, 0.025, 0.04, segs=8, rings=6)
    # Sculpted silver helmet + glowing crimson visor lenses
    add_ellipsoid(p["Head__silver"], Vector((0.0, 0.0, 0.02)), 0.148, 0.160, 0.165, segs=16, rings=12)
    add_bevel_box(p["Head__silver"], (0.0, -0.11, -0.08), 0.13, 0.11, 0.09, bevel=0.016)
    for sx in (-1.0, 1.0):
        add_ellipsoid(p["Head__visor"], Vector((sx * 0.058, -0.142, 0.028)), 0.048, 0.024, 0.036, segs=10, rings=8, rot_euler=(0.0, -sx * 0.20, 0.0))
    build_sculpted_arm(p["ArmL__red"], p["ArmL__dark"], p["Body__silver"], side=1.0, length=0.46, radius=0.065, sleeve_frac=0.55, fist=True)
    build_sculpted_arm(p["ArmR__red"], p["ArmR__dark"], p["Body__silver"], side=-1.0, length=0.46, radius=0.065, sleeve_frac=0.55, fist=True)
    build_sculpted_leg(p["LegL__dark"], p["LegL__red"], length=0.78, radius=0.084, boot_height=0.28)
    build_sculpted_leg(p["LegR__dark"], p["LegR__red"], length=0.78, radius=0.084, boot_height=0.28)

    export_char_fbx(p, "jjk_char_antman.fbx", subsurf_exclude=("visor", "silver"))


# ---------------------------------------------------------------------------
# 8. Giant Red Ham Sausage (巨大红色火腿肠 — [LMB] 红肠)
# ---------------------------------------------------------------------------
def build_sausage():
    clear_scene()
    p = make_bmesh_dict(["Sausage__meat", "Sausage__clip"])
    # Extends cleanly forward (-Y) from hand grip at (0, 0, -0.45)
    add_tube(p["Sausage__meat"], [
        (Vector((0.0, 0.22, -0.45)), 0.05),
        (Vector((0.0, 0.14, -0.45)), 0.135),
        (Vector((0.0, -0.50, -0.45)), 0.175),
        (Vector((0.0, -1.25, -0.45)), 0.180),
        (Vector((0.0, -1.72, -0.45)), 0.145),
        (Vector((0.0, -1.84, -0.45)), 0.05),
    ], segs=18)
    # Metallic crimped end clips
    for cy in (0.24, -1.86):
        add_torus(p["Sausage__clip"], 0.052, 0.020, major_segs=14, minor_segs=6, center=(0.0, cy, -0.45), rot_euler=(math.pi * 0.5, 0.0, 0.0))
        add_ellipsoid(p["Sausage__clip"], Vector((0.0, cy + (0.04 if cy > 0 else -0.04), -0.45)), 0.036, 0.042, 0.036, segs=8, rings=6)

    export_char_fbx(p, "jjk_prop_sausage.fbx", subsurf_exclude=("clip",))


# ---------------------------------------------------------------------------
# 9. Smartphone (过场手机)
# ---------------------------------------------------------------------------
def build_phone():
    clear_scene()
    p = make_bmesh_dict(["Phone__body", "Phone__screen"])
    add_bevel_box(p["Phone__body"], (0.0, 0.0, 0.0), 0.16, 0.020, 0.30, bevel=0.008)
    add_bevel_box(p["Phone__screen"], (0.0, -0.011, 0.0), 0.14, 0.005, 0.27, bevel=0.002)
    export_char_fbx(p, "jjk_prop_phone.fbx", subsurf_exclude=("body", "screen"))


# ---------------------------------------------------------------------------
# 10. 67 Restaurant Circular Domain Enclosure (67 餐厅结界)
# ---------------------------------------------------------------------------
def build_restaurant_67():
    clear_scene()
    p = make_bmesh_dict([
        "Rest__wall", "Rest__trim", "Rest__table", "Rest__cloth", "Rest__food", "Rest__sign",
    ])
    radius = 29.0
    n_seg = 24
    # Warm perimeter diner booth walls & classic red/gold awning trim
    for i in range(n_seg):
        a = (i / n_seg) * math.tau
        wx, wy = math.cos(a) * radius, math.sin(a) * radius
        rot_z = a + math.pi * 0.5
        add_bevel_box(p["Rest__wall"], (wx, wy, 4.2), 8.2, 0.85, 8.4, rot_euler=(0.0, 0.0, rot_z), bevel=0.08)
        # Red/gold awning & wainscot trim
        add_bevel_box(p["Rest__trim"], (wx * 0.96, wy * 0.96, 6.2), 8.2, 2.2, 0.95, rot_euler=(0.28, 0.0, rot_z), bevel=0.05)
        add_bevel_box(p["Rest__trim"], (wx * 0.98, wy * 0.98, 1.35), 8.1, 0.35, 0.35, rot_euler=(0.0, 0.0, rot_z), bevel=0.03)
    # Overhead warm circular ceiling crown rim
    add_torus(p["Rest__trim"], radius - 1.2, 0.55, major_segs=48, minor_segs=8, center=(0.0, 0.0, 8.2))
    # 12 dining tables arranged gracefully around arena perimeter (leaving center open for combat!)
    for i in range(12):
        a = (i / 12.0) * math.tau + 0.13
        tx, ty = math.cos(a) * 21.5, math.sin(a) * 21.5
        add_tube(p["Rest__table"], [(Vector((tx, ty, 0.0)), 0.18), (Vector((tx, ty, 0.92)), 0.16)], segs=10)
        add_ellipsoid(p["Rest__cloth"], Vector((tx, ty, 0.96)), 1.65, 1.65, 0.12, segs=16, rings=6)
        # Plates of colorful 67 restaurant food mounds on each table!
        for k in range(3):
            ka = a + k * 2.1
            add_ellipsoid(p["Rest__food"], Vector((tx + math.cos(ka) * 0.72, ty + math.sin(ka) * 0.72, 1.14)), 0.36, 0.36, 0.18, segs=10, rings=6)
        # 2 diner chairs flanking each table
        for side in (-1.0, 1.0):
            ca = a + side * 0.11
            cx, cy = math.cos(ca) * 21.5, math.sin(ca) * 21.5
            add_bevel_box(p["Rest__table"], (cx, cy, 0.52), 0.75, 0.75, 0.14, rot_euler=(0.0, 0.0, a), bevel=0.03)
            add_bevel_box(p["Rest__trim"], (cx + math.cos(ca) * 0.32, cy + math.sin(ca) * 0.32, 0.95), 0.14, 0.75, 0.90, rot_euler=(0.0, 0.0, a), bevel=0.02)
    # Prominent signboard frame facing inward at back of arena (-Y -> Unity +Z)
    add_bevel_box(p["Rest__sign"], (0.0, -25.2, 5.2), 11.4, 0.65, 3.2, bevel=0.14)
    add_bevel_box(p["Rest__trim"], (0.0, -25.0, 5.2), 12.2, 0.38, 3.7, bevel=0.10)

    export_char_fbx(p, "jjk_restaurant_67.fbx",
                    subsurf_exclude=("wall", "trim", "table", "cloth", "food", "sign"))


if __name__ == "__main__":
    build_fat_spidey()
    build_clown_spidey()
    build_mj_spidey()
    build_dog_guard()
    build_narrator()
    build_raccoon()
    build_antman()
    build_sausage()
    build_phone()
    build_restaurant_67()
    print("[MARVEL_FBX] ALL 10 MARVEL CROSSOVER ASSETS EXPORTED SUCCESSFULLY!")
