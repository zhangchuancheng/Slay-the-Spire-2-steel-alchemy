import {mkdir,writeFile} from 'node:fs/promises';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
const root=fileURLToPath(new URL('../src/SteelAlchemy/SteelAlchemy/',import.meta.url));
await mkdir(path.join(root,'scenes'),{recursive:true});
const tex='[ext_resource type="Texture2D" path="res://SteelAlchemy/images/characters/edward.png" id="1"]';
function anim(id,name,length,loop,property,values,times){
 return `[sub_resource type="Animation" id="${id}"]\nresource_name = "${name}"\nlength = ${length}\nloop_mode = ${loop?1:0}\ntracks/0/type = "value"\ntracks/0/path = NodePath("Visuals:${property}")\ntracks/0/interp = 1\ntracks/0/enabled = true\ntracks/0/keys = {"times": PackedFloat32Array(${times}), "transitions": PackedFloat32Array(${values.map(()=>1).join(',')}), "update": 0, "values": [${values.join(', ')}]}\n`;
}
const animations=[
 anim('idle','Idle',2.4,true,'position',['Vector2(0, -161)','Vector2(0, -165)','Vector2(0, -161)'],[0,1.2,2.4]),
 anim('attack','Attack',0.45,false,'position',['Vector2(0, -161)','Vector2(-15, -164)','Vector2(60, -156)','Vector2(0, -161)'],[0,0.1,0.2,0.45]),
 anim('cast','Cast',0.55,false,'modulate',['Color(1,1,1,1)','Color(1.6,1.5,0.9,1)','Color(1,1,1,1)'],[0,0.22,0.55]),
 anim('hit','Hit',0.35,false,'position',['Vector2(0,-161)','Vector2(-23,-158)','Vector2(0,-161)'],[0,0.08,0.35]),
 anim('dead','Dead',1.1,false,'modulate',['Color(1,1,1,1)','Color(0.4,0.4,0.4,0)'],[0,1.1])
].join('\n');
await writeFile(path.join(root,'scenes/edward_combat.tscn'),`[gd_scene load_steps=8 format=3]\n${tex}\n${animations}
[sub_resource type="AnimationLibrary" id="library"]
_data = {"Idle": SubResource("idle"), "Attack": SubResource("attack"), "Cast": SubResource("cast"), "Hit": SubResource("hit"), "Dead": SubResource("dead")}
[node name="Edward" type="Node2D"]
[node name="Visuals" type="Sprite2D" parent="."]
unique_name_in_owner = true
position = Vector2(0, -161)
scale = Vector2(0.21, 0.21)
texture = ExtResource("1")
[node name="Bounds" type="Control" parent="."]
unique_name_in_owner = true
offset_left = -95.0
offset_top = -300.0
offset_right = 95.0
offset_bottom = -6.0
mouse_filter = 2
[node name="AnimationPlayer" type="AnimationPlayer" parent="."]
libraries = {&"": SubResource("library")}
autoplay = "Idle"
`);
await writeFile(path.join(root,'scenes/edward_rest.tscn'),`[gd_scene load_steps=2 format=3]\n${tex}
[node name="EdwardRest" type="Node2D"]
[node name="ControlRoot" type="Control" parent="."]
mouse_filter = 2
[node name="Hitbox" type="Control" parent="ControlRoot"]
unique_name_in_owner = true
offset_left = -90.0
offset_top = -240.0
offset_right = 90.0
offset_bottom = 20.0
mouse_filter = 2
[node name="Visuals" type="Sprite2D" parent="ControlRoot"]
position = Vector2(0, -115)
scale = Vector2(0.17, 0.17)
texture = ExtResource("1")
`);
await writeFile(path.join(root,'scenes/edward_merchant.tscn'),`[gd_scene load_steps=2 format=3]\n${tex}
[node name="EdwardMerchant" type="Node2D"]
[node name="SteelAlchemyVisual" type="Sprite2D" parent="."]
position = Vector2(0,-154)
scale = Vector2(0.2,0.2)
texture = ExtResource("1")
`);
await writeFile(path.join(root,'images/characters/select-backdrop.svg'),`<svg xmlns="http://www.w3.org/2000/svg" width="2560" height="1200" viewBox="0 0 2560 1200"><defs><radialGradient id="g"><stop stop-color="#344c55"/><stop offset="1" stop-color="#0a111a"/></radialGradient><linearGradient id="floor" x2="0" y2="1"><stop stop-color="#131e27"/><stop offset="1" stop-color="#070d13"/></linearGradient></defs><path fill="url(#g)" d="M0 0h2560v1200H0z"/><g fill="none" stroke="#81959a" opacity=".09" stroke-width="8"><path d="M1040 1100V390a230 230 0 0 1 460 0v710M1560 1100V250a230 230 0 0 1 460 0v850M2080 1100V390a230 230 0 0 1 460 0v710"/><path d="M1010 700h1540M1010 900h1540"/></g><path d="M0 1040h2560v160H0z" fill="url(#floor)"/><g fill="none" stroke="#d5a851" opacity=".23" stroke-width="3"><circle cx="1745" cy="580" r="405"/><circle cx="1745" cy="580" r="385"/><circle cx="1745" cy="580" r="285"/><path d="m1745 195 334 578h-668zM1745 965l334-578h-668z"/><path d="M1330 580h830M1745 165v830"/></g><g fill="#d5a851" opacity=".6"><circle cx="1745" cy="175" r="6"/><circle cx="1745" cy="985" r="6"/><circle cx="1340" cy="580" r="6"/><circle cx="2150" cy="580" r="6"/></g></svg>`);
await writeFile(path.join(root,'scenes/edward_select.tscn'),`[gd_scene load_steps=3 format=3]\n${tex}
[ext_resource type="Texture2D" path="res://SteelAlchemy/images/characters/select-backdrop.svg" id="2"]
[node name="EdwardSelect" type="Control"]
layout_mode = 3
anchors_preset = 15
anchor_right = 1.0
anchor_bottom = 1.0
grow_horizontal = 2
grow_vertical = 2
mouse_filter = 2
[node name="Backdrop" type="TextureRect" parent="."]
layout_mode = 1
anchors_preset = 15
anchor_right = 1.0
anchor_bottom = 1.0
texture = ExtResource("2")
expand_mode = 1
stretch_mode = 0
mouse_filter = 2
[node name="Edward" type="TextureRect" parent="."]
layout_mode = 0
offset_left = 1480.0
offset_top = 160.0
offset_right = 2010.0
offset_bottom = 955.0
texture = ExtResource("1")
expand_mode = 1
stretch_mode = 5
mouse_filter = 2
`);
await writeFile(path.join(root,'scenes/edward_energy.tscn'),`[gd_scene load_steps=2 format=3]
[ext_resource type="Texture2D" path="res://SteelAlchemy/images/icons/character/energy.svg" id="1"]
[node name="EdwardEnergy" type="Control"]
offset_right = 128.0
offset_bottom = 128.0
pivot_offset = Vector2(64,64)
[node name="Layers" type="Control" parent="."]
unique_name_in_owner = true
layout_mode = 1
anchors_preset = 15
anchor_right = 1.0
anchor_bottom = 1.0
mouse_filter = 2
[node name="Seal" type="TextureRect" parent="Layers"]
layout_mode = 1
anchors_preset = 15
anchor_right = 1.0
anchor_bottom = 1.0
texture = ExtResource("1")
expand_mode = 1
stretch_mode = 5
mouse_filter = 2
`);
console.log('Generated character scenes and animations.');
