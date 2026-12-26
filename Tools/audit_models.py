"""Read-only geometry checks. Run with blender -b --factory-startup --python-exit-code 1 -P Tools/audit_models.py."""
import csv
import math
import os
import struct
from pathlib import Path

import bpy

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "Assets" / "Resources" / "Models"
SLOTS = {"Body", "Head", "ArmL", "ArmR", "ArmL2", "ArmR2", "ArmLHand", "LegL", "LegR"}
REPORT = Path(os.getenv("SHINJUKU_REPORT", ROOT / "Logs" / "models.csv"))


def write_sample(stream, model, obj):
    # Match Unity's split normals and UV seams. Write a temporary measurement
    # input only. No extra model files are imported into the project.
    mesh = obj.data
    uv = mesh.uv_layers.active.data
    verts, index, triangles = [], {}, []
    for triangle in mesh.loop_triangles:
        for corner in triangle.loops:
            v = mesh.loops[corner].vertex_index
            normal = tuple(mesh.corner_normals[corner].vector)
            key = (v, *(round(x, 5) for x in normal), *(round(x, 5) for x in uv[corner].uv))
            if key not in index:
                index[key] = len(verts)
                verts.append((*mesh.vertices[v].co, *normal))
            triangles.append(index[key])
    name = (model + "/" + obj.name).encode("utf8")
    stream.write(struct.pack("<iii", len(name), len(verts), len(triangles)) + name)
    for vertex in verts:
        stream.write(struct.pack("<6f", *vertex))
    stream.write(struct.pack(f"<{len(triangles)}i", *triangles))


def inspect(path, samples):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path), use_anim=False, use_image_search=False)
    meshes = sorted((o for o in bpy.context.scene.objects if o.type == "MESH"), key=lambda o: o.name)
    if not meshes:
        raise ValueError(f"Empty model: {path.name}")
    for obj in meshes:
        mesh = obj.data
        mesh.calc_loop_triangles()
        if not mesh.loop_triangles or not all(math.isfinite(x) for v in mesh.vertices for x in v.co):
            raise ValueError(f"Invalid geometry: {path.name} / {obj.name}")
        name = obj.name.split(".")[0]
        slot, _, material = name.partition("__")
        if samples and path.stem.startswith("jjk_char_"):
            write_sample(samples, path.stem, obj)
        yield {
            "model": path.stem,
            "part": obj.name,
            "vertices": len(mesh.vertices),
            "triangles": len(mesh.loop_triangles),
            "degenerate_triangles": sum(t.area < 1e-12 for t in mesh.loop_triangles),
            "uv": int(bool(mesh.uv_layers)),
            "unexpected_slot": int(path.name.startswith("jjk_char_") and (slot not in SLOTS or not material)),
            "negative_scale": int(obj.matrix_world.to_3x3().determinant() < 0),
        }


if __name__ == "__main__":
    models = sorted(SOURCE.glob("*.fbx"))
    sample_path = os.environ.get("SHINJUKU_LOD_SAMPLE")
    samples = open(sample_path, "wb") if sample_path else None
    try:
        rows = [row for path in models for row in inspect(path, samples)]
    finally:
        if samples:
            samples.close()
    if not rows:
        raise RuntimeError(f"No geometry found in {SOURCE}")
    REPORT.parent.mkdir(exist_ok=True, parents=True)
    with REPORT.open("w", encoding="utf-8", newline="") as out:
        writer = csv.DictWriter(out, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)
    print(f"Audited {len(models)} models, {len(rows)} meshes, {sum(row['triangles'] for row in rows)} triangles")
    print(f"Report: {REPORT}")
    if any(r["unexpected_slot"] for r in rows):
        raise ValueError("Unmapped rig slots found. See the unexpected_slot column.")
