import {mkdir,writeFile,readFile} from 'node:fs/promises';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
import {cards} from '../content/cards.mjs';
import {powers} from '../content/powers.mjs';
import {relics,potions} from '../content/items.mjs';
const root=fileURLToPath(new URL('../src/SteelAlchemy/SteelAlchemy/',import.meta.url));
for(const dir of ['images/card_art','images/icons/relics','images/icons/powers','images/icons/potions','images/icons/character']) await mkdir(path.join(root,dir),{recursive:true});
const texture=(file,x,y,w,h)=>`[gd_resource type="AtlasTexture" load_steps=2 format=3]\n[ext_resource type="Texture2D" path="res://SteelAlchemy/${file}" id="1"]\n[resource]\natlas = ExtResource("1")\nregion = Rect2(${x}, ${y}, ${w}, ${h})\nfilter_clip = true\n`;
for(let i=0;i<cards.length;i++) {
 const group=Math.floor(i/12)+1,index=i%12,file=`images/atlases/cards-${String(group).padStart(2,'0')}.png`;
 const png=await readFile(path.join(root,file)),width=png.readUInt32BE(16),height=png.readUInt32BE(20);
 // The inspected final sheet has four panels in its last row; map those explicitly.
 const w=width/(i>=80?4:3),h=height/4,col=i>=80?i-80:index%3,row=i>=80?3:Math.floor(index/3);
 await writeFile(path.join(root,`images/card_art/${cards[i].id}.tres`),texture(file,col*w+3,row*h+3,w-6,h-6));
}
await writeFile(path.join(root,'images/icons/character/portrait.tres'),texture('images/characters/edward.png',320,30,500,510));
const gear=(r=40)=>`<path d="${Array.from({length:48},(_,i)=>{const a=i*Math.PI/24,rr=i%4<2?r:r-8;return `${i?'L':'M'}${64+rr*Math.cos(a)} ${64+rr*Math.sin(a)}`}).join(' ')}Z" fill="#8aa5b6"/><circle cx="64" cy="64" r="23" fill="#182e3b"/>`;
const cube='<path d="M64 36 89 50 89 79 64 94 39 79 39 50Z" fill="#b5cbd5"/><path d="m39 50 25 15 25-15M64 65v29" fill="none"/>';
const wrench='<path d="M85 22 75 39 87 52 104 43Q106 64 84 71L46 108Q33 114 25 103Q20 94 31 83L67 50Q59 29 85 22Z" fill="#b5cbd5"/><circle cx="37" cy="96" r="5" fill="#132937"/>';
const shield='<path d="M64 20 101 34 95 77Q86 99 64 111Q42 99 33 77L27 34Z" fill="#497e96"/><path d="M64 29v70M37 45h54"/>';
const book='<path d="M24 28Q44 21 64 34Q84 21 104 28V99Q83 92 64 105Q45 92 24 99Z" fill="#c8ad76"/><path d="M64 34v71M35 45l19 3m-19 12 19 3m-19 12 19 3M75 48l18-3m-18 18 18-3m-18 18 18-3"/>';
const hand='<path d="M42 108 32 81 28 59Q29 48 38 54L46 68 43 30Q46 21 52 29L57 58 57 21Q62 14 68 22L70 58 73 28Q78 21 82 29L82 63 89 43Q96 39 100 48L93 89 80 108Z" fill="#c3b89c"/>';
const scale='<path d="M64 23v79M43 106h42M24 43h80M35 43 20 77h30ZM94 43 79 77h30Z" fill="none"/><circle cx="64" cy="26" r="7" fill="#d7b86b"/><path d="M20 77q15 22 30 0M79 77q15 22 30 0" fill="#ac873e"/>';
const coat='<path d="m46 22 18 9 18-9 27 21-15 26-11-9 11 51-30-14-30 14 11-51-11 9-15-26Z" fill="#b9383f"/><path d="m46 22 18 42 18-42M64 64v32"/>';
const shapes={
 SilverPocketWatch:'<circle cx="64" cy="68" r="38" fill="#aabac3"/><circle cx="64" cy="68" r="28" fill="#16313d"/><path d="M64 48v22l17 10M54 25v-7h20v7M58 30v-6h12v6" fill="none"/><path d="M64 42v5m0 42v5M38 68h5m42 0h5"/>',
 SpareBolt:'<path d="m49 20 29 0 13 14-11 15-1 47-15 15-15-15V49L36 34Z" fill="#b5cbd5"/><path d="m49 55 31-9m-31 25 31-9m-31 25 31-9m-31 25 31-9"/>',
 MaintenanceOil:'<path d="M30 52h53v49H30Z" fill="#ca9948"/><path d="m83 60 24-18 5 7-29 30M42 52V41h24v11" fill="#aabec8"/><path d="M37 70h32v23H37Z" fill="#a5493e"/>',
 TravelWrench:wrench, AlchemistsChalk:'<path d="M33 96 74 28 92 39 51 108Z" fill="#e3dfcc"/><path d="M22 106q19 9 39-2M71 32l18 11"/>',
 ArmorerGloves:hand, BrothersSketch:book, RedCoat:coat,
 WorkshopLedger:'<path d="M31 24h64v84H31Z" fill="#7b4638"/><path d="M40 24v84M57 46h25m-25 16h25m-25 16h25"/><path d="M89 21v32l8-8 8 8V21Z" fill="#bf9b54"/>',
 WinryToolkit:'<path d="M21 51h86v53H21Z" fill="#a54539"/><path d="M44 50V33h40v17M21 67h86" fill="none"/><path d="M57 61h14v17H57Z" fill="#c3a85f"/>',
 UnfinishedPortrait:'<path d="M25 20h79v92H25Z" fill="#9d7849"/><path d="M32 28h65v76H32Z" fill="#d7cda6"/><circle cx="53" cy="55" r="12" fill="#b29a69"/><path d="M37 91V81q16-24 32 0v10M76 44h12m-6-6v12" fill="#8b6e50"/>',
 EquivalentScale:scale,
 Material:gear()+cube,
 CounterGuard:shield+'<path d="m39 68 49-25m-12-3 12 3-5 13" fill="none"/>', Counterweight:scale,
 TemperedAutomail:gear()+ '<path d="m50 89 12-52 18 31-18 28Z" fill="#cd8043"/>',
 ReinforcedFrame:'<path d="M31 23h66v84H31ZM31 23l66 84M97 23l-66 84" fill="none"/>',
 FortressBlueprint:shield,EfficientHands:hand,ClosedLoop:'<path d="M34 43a36 36 0 1 1-7 36M24 29l10 14 18-2" fill="none"/>',
 FieldWorkshop:wrench,NoCircleNeeded:'<path d="m42 103 22-51 22 51M64 20v29M36 33l12 12m44-12L80 45" fill="none"/>',
 PhilosophersRefusal:'<path d="M64 24 96 56 64 100 32 56Z" fill="#ab3348"/><path d="M27 107 103 21" stroke="#f7e8b8" stroke-width="8"/>',
 MasterworkArm:gear(),LawOfConservation:scale,AlchemyWithoutSacrifice:cube,HumanHands:hand,
 NorthernFortress:'<path d="M27 104V32h16v17h13V25h17v24h13V32h16v72Z" fill="#5f879b"/><path d="M56 104V78h18v26M25 22l14-12 14 12M79 14l11-7 13 7"/>',AncientEquation:book
};
function svg(body,outline=false){return `<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128"><g stroke="${outline?'#fff3ca':'#e7d7aa'}" stroke-width="3.5" stroke-linejoin="round" stroke-linecap="round">${body}</g></svg>`;}
for(const r of relics){await writeFile(path.join(root,`images/icons/relics/${r.id}.svg`),svg(shapes[r.id]));await writeFile(path.join(root,`images/icons/relics/${r.id}-outline.svg`),svg(shapes[r.id],true));}
for(const p of powers)await writeFile(path.join(root,`images/icons/powers/${p.id}.svg`),svg(shapes[p.id]));
for(let i=0;i<potions.length;i++){
 const p=potions[i],color=['#dbb35b','#75b4d0','#db6a4f'][i];
 const body=`<path d="M49 17h30v28l24 35q13 30-20 31H45q-33-1-20-31l24-35Z" fill="#193b4b"/><path d="M34 78h60l7 11q4 15-17 15H44q-20 0-17-15Z" fill="${color}"/><path d="M46 15h36v14H46Z" fill="#97794e"/><path d="M51 42h26M38 69l9-15" fill="none"/>`;
 await writeFile(path.join(root,`images/icons/potions/${p.id}.svg`),svg(body));
}
const energy='<circle cx="64" cy="64" r="53" fill="#7c2631"/><circle cx="64" cy="64" r="42" fill="#203943"/><path d="m64 25 35 61H29ZM64 103 29 42h70Z" fill="none"/><circle cx="64" cy="64" r="13" fill="#d9af54"/>';
await writeFile(path.join(root,'images/icons/character/energy.svg'),svg(energy));
await writeFile(path.join(root,'images/icons/character/map.svg'),svg(coat));
console.log('Mapped 84 individual illustrations; generated 12 relic, 17 power and 3 potion icons.');
