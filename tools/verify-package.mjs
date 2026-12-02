import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import assert from 'node:assert/strict';
import {fileURLToPath} from 'node:url';
const root=fileURLToPath(new URL('../',import.meta.url));
const mods=path.resolve(process.argv[2]??path.join(root,'artifacts/mods'));
const sha=b=>crypto.createHash('sha256').update(b).digest('hex');
const files=[];
for(const name of ['BaseLib','BaseLibCompatibilityHelper','SteelAlchemy']){
 const dir=path.join(mods,name), manifest=JSON.parse(fs.readFileSync(path.join(dir,name+'.json'),'utf8').replace(/^\uFEFF/,''));
 assert.equal(manifest.id,name);
 if(name==='BaseLib')assert.equal(manifest.version.replace(/^v/,''),'3.4.8');
 for(const ext of ['json','dll',...(manifest.has_pck?['pck']:[])]){
  const file=name+'.'+ext,b=fs.readFileSync(path.join(dir,file));assert.ok(b.length>0);
  files.push({path:name+'/'+file,bytes:b.length,sha256:sha(b)});
 }
}
const dll=fs.readFileSync(path.join(mods,'SteelAlchemy/SteelAlchemy.dll')).toString('latin1');
for(const forbidden of ['QaDriver','MechanicsSuite','VisualAcceptance','STEEL_QA'])assert.ok(!dll.includes(forbidden),'Release contains QA code: '+forbidden);
const pck=fs.readFileSync(path.join(mods,'SteelAlchemy/SteelAlchemy.pck'));
assert.equal(pck.readUInt32LE(0),0x43504447);assert.equal(pck.readUInt32LE(4),3);
const base=Number(pck.readBigUInt64LE(24)),directory=Number(pck.readBigUInt64LE(32));let cursor=directory;
const count=pck.readUInt32LE(cursor);cursor+=4;const entries=[];
for(let i=0;i<count;i++){
 const length=pck.readUInt32LE(cursor);cursor+=4;
 const name=pck.subarray(cursor,cursor+length).toString('utf8').replace(/\0+$/,'');cursor+=length;
 const offset=Number(pck.readBigUInt64LE(cursor))+base,size=Number(pck.readBigUInt64LE(cursor+8));cursor+=16;
 const hash=pck.subarray(cursor,cursor+16).toString('hex');cursor+=20;
 assert.ok(offset+size<=directory,'Invalid pack offset: '+name);
 assert.equal(crypto.createHash('md5').update(pck.subarray(offset,offset+size)).digest('hex'),hash,'Pack checksum mismatch: '+name);
 assert.ok(!/(?:^|\/)(?:Quality|SteelAlchemyCode|Core|Game|Generated)\//.test(name),'Source leaked into pack: '+name);
 assert.ok(!/\.(dll|pdb|cs|csproj)$/.test(name),'Code leaked into pack: '+name);
 entries.push(name);
}
for(const lang of ['eng','zhs'])for(const table of ['cards','characters','relics','powers','potions','ancients','card_selection','static_hover_tips'])
 assert.ok(entries.includes(`SteelAlchemy/localization/${lang}/${table}.json`),'Missing localization '+lang+'/'+table);
assert.equal(entries.filter(n=>/^SteelAlchemy\/images\/card_art\/.*\.tres\.remap$/.test(n)).length,84);
assert.equal(files.find(f=>f.path==='BaseLibCompatibilityHelper/BaseLibCompatibilityHelper.dll').sha256,'aeaed51bfdf69b26a8e803218a16425bc65cfcfe5bb4c5d5c02b4e38157b389e');
const result={status:'release-package-valid',pckEntries:count,qaCodeIncluded:false,files};
fs.writeFileSync(path.join(root,'artifacts/package-verification.json'),JSON.stringify(result,null,2)+'\n');
console.log(JSON.stringify(result,null,2));
