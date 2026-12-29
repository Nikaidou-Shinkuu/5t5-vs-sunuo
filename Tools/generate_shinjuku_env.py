"""
Blender 5.x Generator: Shinjuku Ruins 2.0 High-Detail Architectural Battlefield Assets.
Exports 6 multi-material FBX files with baked vertex cavity/AO into Assets/Resources/Models/:
  - jjk_ruin_pillar_hd_a.fbx     (Shattered reinforced concrete obstacle column + twisted rebar + rubble)
  - jjk_ruin_pillar_hd_b.fbx     (Sheared diagonal highway/building pier + exposed steel rods + asphalt slabs)
  - jjk_broken_skyscraper_a.fbx  (Hollowed multi-story Shinjuku tower husk sheared by Malevolent Shrine)
  - jjk_broken_skyscraper_b.fbx  (Leaning blasted office tower with exposed floor slabs & steel girders)
  - jjk_ruin_debris_cluster.fbx  (Jersey barrier, bent streetlamp, twisted I-beam & broken masonry)
  - jjk_arena_crater_rim.fbx     (Radial shattered asphalt & concrete slabs framing the 30m crater perimeter)

Run: E:\\Blender\\blender.exe --background --python E:\\1AAA\\shinjuku-showdown-unity\\Tools\\generate_shinjuku_env.py
"""
import math
import os
import random
import sys
import bmesh
from mathutils import Vector, Matrix, Euler

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

from char_sculpt_lib import (
    clear_scene, make_bmesh_dict, add_tube, add_loft, add_bevel_box,
    export_char_fbx,
)


def _add_jagged_chunk(bm, center, rx, ry, h, seed=1, segs=12, rings=6, shear_x=0.35):
    """Sculpts a jagged fractured concrete block with a diagonal slash-sheared top."""
    rng = random.Random(seed)
    sec_rings = []
    for k in range(rings):
        t = k / (rings - 1)
        z = center.z + t * h
        taper = 1.0 - 0.16 * t
        ring = []
        for s in range(segs):
            a = (s / segs) * math.tau
            jit = 0.82 + rng.random() * 0.34
            x = center.x + math.cos(a) * rx * taper * jit
            y = center.y + math.sin(a) * ry * taper * jit
            # Jagged top fracture plane
            z_mod = z + (math.cos(a) * shear_x * h + (rng.random() - 0.5) * 0.35) * (t * t)
            ring.append(Vector((x, y, max(0.0, z_mod))))
        sec_rings.append(ring)
    add_loft(bm, sec_rings, cap_bottom=True, cap_top=True)


def _add_rebar_bundle(bm, base_pos, count=7, seed=11, spread=0.9, height=1.5):
    """Adds protruding twisted reinforced-steel rebar rods bursting from fractured concrete."""
    rng = random.Random(seed)
    for i in range(count):
        ang = (i / count) * math.tau + rng.uniform(-0.25, 0.25)
        rad = rng.uniform(0.18, spread)
        x0 = base_pos.x + math.cos(ang) * rad
        y0 = base_pos.y + math.sin(ang) * rad
        z0 = base_pos.z - 0.35
        bend_a = ang + rng.uniform(-0.8, 0.8)
        h_rod = height * rng.uniform(0.65, 1.35)
        p0 = Vector((x0, y0, z0))
        p1 = Vector((x0 + math.cos(bend_a) * 0.14, y0 + math.sin(bend_a) * 0.14, z0 + h_rod * 0.55))
        p2 = Vector((p1.x + math.cos(bend_a + 0.6) * 0.42, p1.y + math.sin(bend_a + 0.6) * 0.42, z0 + h_rod))
        add_tube(bm, [(p0, 0.038), (p1, 0.036), (p2, 0.030)], segs=6)


# ---------------------------------------------------------------------------
# 1 & 2. Shattered Reinforced-Concrete Obstacle Pillars (base radius ~1.9m)
# ---------------------------------------------------------------------------
def build_ruin_pillar(filename, seed_base, tall=4.3, shear=0.38):
    clear_scene()
    p = make_bmesh_dict(["Body__concrete", "Body__rebar", "Body__asphalt"])
    rng = random.Random(seed_base)

    # Main shattered structural concrete core (radius ~1.45m)
    _add_jagged_chunk(p["Body__concrete"], Vector((0.0, 0.0, 0.0)), 1.48, 1.38, tall,
                      seed=seed_base, segs=14, rings=7, shear_x=shear)

    # Secondary fallen concrete wall slab leaning against core
    add_bevel_box(p["Body__concrete"], (0.85, -0.52, 1.15), 1.55, 0.58, 2.35,
                  rot_euler=(0.18, -0.34, 0.42), bevel=0.05)
    add_bevel_box(p["Body__concrete"], (-0.95, 0.48, 0.72), 1.35, 0.92, 1.42,
                  rot_euler=(-0.15, 0.28, -0.55), bevel=0.05)

    # Base fractured asphalt apron slabs ringing r ~ 1.85m
    for k in range(6):
        a = (k / 6.0) * math.tau + rng.uniform(-0.2, 0.2)
        dist = 1.38 + rng.uniform(0.0, 0.42)
        add_bevel_box(p["Body__asphalt"],
                      (math.cos(a) * dist, math.sin(a) * dist, 0.22 + rng.uniform(0.0, 0.16)),
                      0.95 + rng.uniform(0.0, 0.45), 0.75 + rng.uniform(0.0, 0.35), 0.36,
                      rot_euler=(rng.uniform(-0.26, 0.26), rng.uniform(-0.26, 0.26), a), bevel=0.03)

    # Protruding twisted rebar rods out of the top & side shear planes
    _add_rebar_bundle(p["Body__rebar"], Vector((0.0, 0.0, tall * 0.88)), count=9,
                      seed=seed_base + 5, spread=0.95, height=1.65)
    _add_rebar_bundle(p["Body__rebar"], Vector((0.75, -0.45, 2.1)), count=5,
                      seed=seed_base + 19, spread=0.52, height=1.05)

    export_char_fbx(p, filename, subsurf_exclude=("concrete", "rebar", "asphalt"), bake_ao=True)


# ---------------------------------------------------------------------------
# 3 & 4. Hollowed Multi-Story Broken Shinjuku Skyscraper Husks
# ---------------------------------------------------------------------------
def build_broken_skyscraper(filename, seed_base, floors=6, width=10.5, depth=9.5, shear_angle=0.22):
    clear_scene()
    p = make_bmesh_dict(["Body__concrete", "Body__window", "Body__steel"])
    rng = random.Random(seed_base)
    floor_h = 3.8
    total_h = floors * floor_h

    # Vertical corner & perimeter concrete columns
    col_xs = (-width * 0.46, -width * 0.16, width * 0.16, width * 0.46)
    col_ys = (-depth * 0.46, 0.0, depth * 0.46)
    for cx in col_xs:
        for cy in col_ys:
            if abs(cx) < width * 0.4 and abs(cy) < depth * 0.4:
                continue
            # Diagonal Malevolent Shrine shear line trims top heights asymmetrically!
            cut_h = total_h - (cx + width * 0.5) * shear_angle * 1.8 - rng.uniform(0.0, 2.2)
            cut_h = max(floor_h * 1.8, cut_h)
            add_bevel_box(p["Body__concrete"], (cx, cy, cut_h * 0.5), 0.92, 0.92, cut_h, bevel=0.05)
            # Rebar spikes crowning sheared columns
            if cut_h < total_h - 0.8:
                _add_rebar_bundle(p["Body__steel"], Vector((cx, cy, cut_h)), count=3,
                                  seed=seed_base + int(abs(cx * 10 + cy * 3)), spread=0.30, height=1.5)

    # Exposed interior floor slabs & spandrel wall facades
    for fl in range(floors):
        z_fl = fl * floor_h + 0.35
        frac_w = 1.0 if fl < floors - 2 else (0.76 if fl == floors - 2 else 0.52)
        shift_x = -(1.0 - frac_w) * width * 0.48
        add_bevel_box(p["Body__concrete"], (shift_x, 0.0, z_fl),
                      width * frac_w, depth * 0.96, 0.55, bevel=0.04)

        # Shattered curtain-wall window bays on lower/mid floors
        if fl < floors - 1:
            for side_y in (-depth * 0.47, depth * 0.47):
                if rng.random() > 0.28:
                    add_bevel_box(p["Body__window"], (shift_x, side_y, z_fl + floor_h * 0.5),
                                  width * frac_w * 0.88, 0.18, floor_h * 0.72)
            for side_x in (-width * 0.47, width * 0.47):
                if side_x > shift_x + width * frac_w * 0.45:
                    continue
                if rng.random() > 0.32:
                    add_bevel_box(p["Body__window"], (side_x, 0.0, z_fl + floor_h * 0.5),
                                  0.18, depth * 0.84, floor_h * 0.72)

    # Exposed diagonal steel I-beam cross bracing & roof antenna frame
    for b in range(4):
        bz = floor_h * (1.2 + b * 1.15)
        if bz > total_h * 0.85:
            break
        add_bevel_box(p["Body__steel"], (-width * 0.12, -depth * 0.46, bz),
                      width * 0.58, 0.24, 0.34, rot_euler=(0.0, 0.28 * (1 if b % 2 == 0 else -1), 0.0), bevel=0.02)
    # Tilted rooftop billboard / steel truss
    add_bevel_box(p["Body__steel"], (-width * 0.22, -depth * 0.25, total_h * 0.86 + 1.8),
                  4.8, 0.32, 2.8, rot_euler=(0.14, 0.22, -0.18), bevel=0.03)

    export_char_fbx(p, filename, subsurf_exclude=("concrete", "window", "steel"), bake_ao=True)


# ---------------------------------------------------------------------------
# 5. Street Battle Wreckage Cluster (Jersey Barrier + Bent Streetlamp + I-Beam)
# ---------------------------------------------------------------------------
def build_ruin_debris_cluster():
    clear_scene()
    p = make_bmesh_dict(["Body__concrete", "Body__steel", "Body__glow"])

    # Cracked concrete Jersey highway barrier broken in two halves
    add_bevel_box(p["Body__concrete"], (-0.75, 0.0, 0.46), 1.65, 0.56, 0.92,
                  rot_euler=(0.08, -0.12, 0.24), bevel=0.05)
    add_bevel_box(p["Body__concrete"], (0.95, 0.38, 0.38), 1.25, 0.54, 0.82,
                  rot_euler=(-0.18, 0.22, -0.52), bevel=0.05)
    # Scattered broken masonry chunks
    for cx, cy, sx, sy, sz, rz in (
        (0.15, -0.82, 0.85, 0.68, 0.48, 0.6),
        (-1.45, 0.72, 0.74, 0.58, 0.42, -0.4),
        (1.65, -0.45, 0.62, 0.52, 0.38, 1.1),
    ):
        add_bevel_box(p["Body__concrete"], (cx, cy, sz * 0.48), sx, sy, sz,
                      rot_euler=(0.14, -0.10, rz), bevel=0.04)

    # Twisted steel I-beam impaled diagonally into the street
    add_bevel_box(p["Body__steel"], (0.28, -0.18, 1.15), 0.26, 0.24, 3.15,
                  rot_euler=(0.38, -0.42, 0.22), bevel=0.02)

    # Bent Shinjuku streetlamp pole + broken lamp head with faint flickering amber bulb
    add_tube(p["Body__steel"], [
        (Vector((-1.15, -0.35, 0.0)), 0.095),
        (Vector((-1.08, -0.28, 1.45)), 0.082),
        (Vector((-0.65, -0.10, 2.85)), 0.070),
        (Vector((0.28, 0.16, 3.35)), 0.058),
    ], segs=10)
    add_bevel_box(p["Body__steel"], (0.48, 0.22, 3.36), 0.52, 0.26, 0.14,
                  rot_euler=(0.12, 0.32, 0.25), bevel=0.02)
    add_bevel_box(p["Body__glow"], (0.48, 0.22, 3.28), 0.36, 0.18, 0.06,
                  rot_euler=(0.12, 0.32, 0.25), bevel=0.01)

    export_char_fbx(p, "jjk_ruin_debris_cluster.fbx",
                    subsurf_exclude=("concrete", "steel", "glow"), bake_ao=True)


# ---------------------------------------------------------------------------
# 6. Outer Arena Crater Rim Ring (r ~ 29..33m shattered asphalt slabs)
# ---------------------------------------------------------------------------
def build_arena_crater_rim():
    clear_scene()
    p = make_bmesh_dict(["Body__asphalt", "Body__concrete"])
    rng = random.Random(20241225)
    n_slabs = 28
    for i in range(n_slabs):
        a = (i / n_slabs) * math.tau
        rad = 30.2 + rng.uniform(-1.1, 1.6)
        cx, cy = math.cos(a) * rad, math.sin(a) * rad
        tilt_out = 0.24 + rng.uniform(0.0, 0.26)
        # Tilted upturned road asphalt slabs facing inward toward crater center
        add_bevel_box(p["Body__asphalt"], (cx, cy, 0.45 + rng.uniform(0.0, 0.55)),
                      3.2 + rng.uniform(0.0, 1.4), 5.6 + rng.uniform(0.0, 1.8), 0.62,
                      rot_euler=(0.0, tilt_out, a), bevel=0.05)
        if i % 2 == 0:
            add_bevel_box(p["Body__concrete"],
                          (math.cos(a + 0.08) * (rad + 1.4), math.sin(a + 0.08) * (rad + 1.4), 0.85),
                          2.2, 3.0, 1.75 + rng.uniform(0.0, 1.2),
                          rot_euler=(rng.uniform(-0.2, 0.2), rng.uniform(-0.2, 0.2), a), bevel=0.06)

    export_char_fbx(p, "jjk_arena_crater_rim.fbx",
                    subsurf_exclude=("asphalt", "concrete"), bake_ao=True)


if __name__ == "__main__":
    build_ruin_pillar("jjk_ruin_pillar_hd_a.fbx", seed_base=101, tall=4.2, shear=0.40)
    build_ruin_pillar("jjk_ruin_pillar_hd_b.fbx", seed_base=209, tall=3.7, shear=-0.34)
    build_broken_skyscraper("jjk_broken_skyscraper_a.fbx", seed_base=307, floors=6, width=10.8, depth=9.6, shear_angle=0.26)
    build_broken_skyscraper("jjk_broken_skyscraper_b.fbx", seed_base=419, floors=5, width=9.4, depth=8.8, shear_angle=-0.22)
    build_ruin_debris_cluster()
    build_arena_crater_rim()
    print("[SHINJUKU_ENV] All 6 Shinjuku Ruins 2.0 FBXs generated cleanly!")
