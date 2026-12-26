"""Make an editable Blender 5 scene from a validation build's --qa <dir> models output.
blender -b --factory-startup --python-exit-code 1 -P Tools/costume_scene.py -- costumes.bin Cast.blend [preview.png]
The binary contains only original Nightfall meshes. The Unity FBX files are not read here.
"""
from pathlib import Path
import sys
import struct
import math
from collections import Counter
import bpy
import bmesh
from mathutils import Matrix, Vector

args = sys.argv[sys.argv.index("--")+1:]
src, dst = map(lambda x: Path(x).resolve(), args[:2])
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.name = "Nightfall · Costumes"
axis = Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1)))
materials = {}
main = bpy.data.collections.new("01   角色模型  /  Cast")
studio = bpy.data.collections.new("02   展台灯光  /  Studio")
scene.collection.children.link(main)
scene.collection.children.link(studio)


def uint(f):
    return struct.unpack("<I", f.read(4))[0]


def label(f):
    size = uint(f)
    if size>512:
        raise ValueError("Bad label")
    return f.read(size).decode()


def linear(c):
    c /= 255
    return c/12.92 if c<0.04045 else ((c+0.055)/1.055)**2.4


def material(rgba):
    key = tuple(rgba)
    if key in materials:
        return materials[key]
    r,g,b,light = key
    rgba = (linear(r),linear(g),linear(b),1)
    mat = bpy.data.materials.new(f"NF {r:02X}{g:02X}{b:02X} · {light:03}")
    mat.diffuse_color = rgba
    if mat.node_tree is None:
        mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = rgba
    shader.inputs["Roughness"].default_value = .34 if light else .55
    shader.inputs["Metallic"].default_value = .5 if light else .19
    if light>0:
        shader.inputs["Emission Color"].default_value = rgba
        shader.inputs["Emission Strength"].default_value = (light/255.)**1.5 * 1.85
    materials[key] = mat
    return mat


def read_mesh(stream, name):
    n = uint(stream)
    assert n%3==0 and n<1_000_000
    xyz = list(struct.iter_unpack("<fff", stream.read(n*12)))
    colors = stream.read(n*4)
    verts, faces, remap, paint, seen = [], [], {}, [], set()
    for i in range(0,n,3):
        face = []
        for x,y,z in xyz[i:i+3]:
            v = (round(x,6), round(-z,6), round(y,6))
            if v not in remap:
                remap[v]=len(verts)
                verts.append(v)
            face.append(remap[v])
        canonical = tuple(sorted(face))
        if len(set(face))!=3 or canonical in seen:
            continue
        u,v,w = (Vector(verts[k]) for k in face)
        if (v-u).cross(w-u).length<1e-9:
            continue
        faces.append(face)
        seen.add(canonical)
        paint.append(colors[i*4:i*4+4])
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    indices = {}
    for poly, color in zip(mesh.polygons, paint):
        if color not in indices:
            indices[color]=len(indices)
            mesh.materials.append(material(color))
        poly.material_index=indices[color]
    bm = bmesh.new()
    bm.from_mesh(mesh)
    unused = [v for v in bm.verts if not v.link_faces]
    if unused:
        bmesh.ops.delete(bm,geom=unused,context='VERTS')
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(mesh)
    bm.free()
    if mesh.validate(verbose=False):
        print("Repaired",name)
    mesh.update()
    return mesh


def assembly(part, number):
    if part in {"Torso","Waist","Thigh"}:
        return ""
    if part=="Shin":
        return f"Thigh.{number}"
    if part=="Tasset":
        return "Waist.0"
    if part in {"Pauldron","Forearm"}:
        return f"Arm.{number}"
    if part=="Weapon":
        return "Forearm.0"
    return "Torso.0"


def object_at(name, data, group):
    obj=bpy.data.objects.new(name,data)
    group.objects.link(obj)
    return obj


def stand(position, index):
    if position.z>.01:
        mesh=bpy.data.meshes.new("Plinth")
        bm=bmesh.new()
        bmesh.ops.create_cone(bm,cap_ends=True,cap_tris=False,segments=48,radius1=.923,radius2=.908,depth=position.z+.045)
        bm.to_mesh(mesh);bm.free()
        mesh.materials.append(material((19,23,34,0)))
        obj=object_at(f"Plinth {index:02}",mesh,studio)
        obj.location=Vector((position.x,position.y,position.z*.5-.204))
    for height,radius,c in ((.14,1.03,(26,31,45,0)),(.023,.99,(209,97,55,140)),(.042,.963,(47,53,66,0))):
        mesh = bpy.data.meshes.new("Stand")
        bm=bmesh.new()
        bmesh.ops.create_cone(bm,cap_ends=True,cap_tris=False,segments=48,radius1=radius,radius2=radius,depth=height)
        bm.to_mesh(mesh);bm.free()
        mesh.materials.append(material(c))
        obj=object_at(f"Stand {index:02}",mesh,studio)
        obj.location=position+Vector((0,0,-.145 if height==.14 else -.062 if height==.023 else -.025))


def offsets(i):
    if i<5:
        return Vector(((0,-1,1,-2,2)[i]*2.68,-3.1,0))
    row = (i-5)//6
    return Vector((((i-5)%6-2.5)*2.67,.08+3.22*row,1.38+row*1.38))


totals=Counter()
with src.open("rb") as f:
    assert uint(f)==0x3147464e
    count=uint(f)
    assert count==17
    for i in range(count):
        actor=label(f)
        tag=f"{i+1:02} · {actor}"
        group=bpy.data.collections.new(tag)
        main.children.link(group)
        root=object_at(tag,None,group)
        root.empty_display_type='CIRCLE'
        root.empty_display_size=.43
        root["notes"]="Select this root to move the whole costume. Child origins correspond to the game joint pivots."
        local, world, parenting = {}, {}, {}
        while True:
            name=label(f)
            if not name:
                break
            part,number=name.split(".")
            mat=Matrix([list(struct.unpack("<4f",f.read(16))) for _ in range(3)]+[[0,0,0,1]])
            matrix=axis @ mat @ axis.inverted()
            mesh=read_mesh(f,tag+" / "+name)
            obj=object_at(tag+" / "+name,mesh,group)
            totals['parts']+=1;totals['faces']+=len(mesh.polygons)
            local[name]=obj
            world[name]=matrix
            parenting[name]=assembly(part,int(number))
        for name,obj in local.items():
            parent=parenting[name]
            obj.parent=local.get(parent,root)
            obj.matrix_basis=world[parent].inverted() @ world[name] if parent else world[name]
        root.location=offsets(i)
        root.rotation_euler.z=-root.location.x*.035
        stand(root.location,i+1)
    assert not f.read(1)

floor=bpy.data.meshes.new("Backdrop")
floor.from_pydata([(-45,-45,-.217),(45,-45,-.217),(45,45,-.217),(-45,45,-.217)],[],[(0,1,2,3)])
floor.materials.append(material((22,25,36,0)))
object_at("Ground",floor,studio)
scene.world=bpy.data.worlds.new("Nightfall")
if scene.world.node_tree is None:
    scene.world.use_nodes=True
scene.world.node_tree.nodes["Background"].inputs[0].default_value=(.16,.22,.36,1)
scene.world.node_tree.nodes["Background"].inputs[1].default_value=.53
for key,pos,power,size,color in [
        ("Softbox",(-4,-7,11),2350,9,(1,.85,.76)),
        ("Rim",(6,5,8),2850,6,(.85,.43,.25)),
        ("Sky",(-6,3,9),2400,6,(.47,.68,1)),
        ("Fill",(7,-6,6),1300,6,(.6,.73,1))]:
    data=bpy.data.lights.new(key,'AREA')
    lamp=object_at(key,data,studio)
    lamp.location=pos
    data.energy=power;data.shape='DISK';data.size=size;data.color=color
    lamp.rotation_euler=(Vector((0,0,1))-lamp.location).to_track_quat('-Z','Y').to_euler()
data=bpy.data.cameras.new("Cast")
camera=object_at("Cast overview",data,studio)
camera.location=Vector((0,-27,13))
look=Vector((0,0,2.28))
camera.rotation_euler=(look-camera.location).to_track_quat('-Z','Y').to_euler()
data.type='ORTHO'
data.ortho_scale=17.2
scene.camera=camera
scene.render.resolution_x=1920
scene.render.resolution_y=1040
scene.render.resolution_percentage=100
scene.render.engine="CYCLES"
scene.cycles.samples=20
scene.cycles.use_denoising=True
scene.render.image_settings.file_format="PNG"
scene.view_settings.view_transform="AgX"
for screen in bpy.data.screens:
    for area in screen.areas:
        if area.type!='VIEW_3D':continue
        view=area.spaces.active
        view.overlay.show_overlays=False
        view.shading.type="SOLID"
        view.shading.color_type="MATERIAL"
        view.shading.show_cavity=True
        view.shading.cavity_type="WORLD"
        view.region_3d.view_perspective='ORTHO'
        view.region_3d.view_location=look
        view.region_3d.view_rotation=camera.rotation_euler.to_quaternion()
        view.region_3d.view_distance=10.8
bpy.context.view_layer.update()
dst.parent.mkdir(parents=True,exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(dst),compress=True)
print("Created",count,"costumes",totals)
if len(args)>2:
    scene.render.filepath=str(Path(args[2]).resolve())
    bpy.ops.render.render(write_still=True)
