// Generate the registered Windows scheme and the high-refresh helper's images locally.
import {readFileSync,writeFileSync,mkdirSync} from 'node:fs';
import {fileURLToPath} from 'node:url';
import {join,resolve} from 'node:path';
import {arrow,ani,cur,dib,halo} from './format.mjs';
import {core} from './geometry.mjs';

const here=fileURLToPath(new URL('./',import.meta.url));
if(process.argv.length>3)throw Error('Usage: node prepare.mjs [path to Computer Use Dark]');
const base=process.argv[2]?resolve(process.argv[2]):join(here,'..','..','Windows','10-11','Computer Use Dark');
const native=join(here,'Native');
const cores=join(here,'Soft','Core');
const framesDir=join(here,'Soft','Frames');
const files=['help.cur','appstarting.ani','wait.ani','crosshair.cur','ibeam.cur','nwpen.cur','no.cur','sizens.cur','sizewe.cur','sizenwse.cur','sizenesw.cur','sizeall.cur','uparrow.cur','hand.cur','pin.cur','person.cur'];
const inputs=new Map(files.map(file=>[file,readFrames(readFileSync(join(base,file)))]));
for(const folder of [native,cores,framesDir])mkdirSync(folder,{recursive:true});

const arrows=Array.from({length:42},(_,i)=>{
  const phase=Math.sin(2*Math.PI*i/42);
  return cur([32,40,48,64,80,192].map(n=>n===192?arrow(n,phase):arrow(n,phase,n/48,n*(.276+.017*phase))));
});
writeFileSync(join(native,'arrow.ani'),ani(arrows,4));
writeCore('arrow.cur',[cur([arrow(64,0,1,33,false)])]);
for(const [file,frames] of inputs){
  const name=file.split('.')[0];
  const out=frames.map(f=>cur([32,40,48,64,80,192].map(n=>role(f,n,name,false))));
  writeFileSync(join(native,file),out.length>1?ani(out,2):out[0]);
  writeCore(file,frames.map(f=>cur([role(f,64,name,true)])));
}
console.log('Generated 17 native cursors, 17 layered cursors and 15 frame sets. No system changes.');

function readFrames(data) {
  if(data.readUInt32LE(0)===0x20000)return [data];
  if(data.toString('ascii',0,4)!=='RIFF' || data.toString('ascii',64,68)!=='fram')throw Error('ANI structure');
  const result=[];
  for(let i=68;i<data.length;) {
    const len=data.readUInt32LE(i+4);
    result.push(data.subarray(i+8,i+8+len));
    i+=8+len+(len&1);
  }
  if(result.length!==30)throw Error('Invalid animation');
  return result;
}
function find(frame,n) {
  for(let i=0;i<frame.readUInt16LE(4);i++){
    const p=6+16*i;
    if(frame[p]!==n)continue;
    const src=frame.readUInt32LE(p+12);
    if(frame.readUInt32LE(src)!==40 || frame.readUInt16LE(src+14)!==32) throw Error('DIB');
    const x=frame.readUInt16LE(p+4),y=frame.readUInt16LE(p+6);
    return {x,y,data:frame.subarray(src+40,src+40+n*n*4)};
  }
  throw Error('Missing source '+n);
}
function role(frame,n,name,bare){
  const full=n===192 || bare, sz=full?48:n;
  const {x,y,data}=find(frame,sz);
  const offset=(n-sz)/2;
  const pixels=(px,py)=>{
    const sx=px-offset,sy=py-offset;
    if(sx<0||sy<0||sx>=sz||sy>=sz)return [0,0,0,0];
    const j=4*((sz-1-sy)*sz+sx), v=data[j+1]/255;
    return [8+201*v,8+208*v,8+216*v,data[j+3]];
  };
  const isText=name==='ibeam'||name==='crosshair'||name==='nwpen';
  const alpha=isText?55:99;
  return dib(n,x+offset,y+offset,bare?pixels:halo(n,n/2,n/2,pixels,0,full?33:n*.27,alpha));
}

function writeCore(file,frames){
  writeFileSync(join(cores,file),frames.length>1?ani(frames,2):frames[0]);
  if(frames.length!==1)return;
  const bytes=frames[0];
  if(bytes[6]!==64 || bytes.readUInt16LE(4)!==1)throw Error('Expected a single 64 px frame');
  const shape={pixels:bytes.subarray(bytes.readUInt32LE(18)+40),
    hx:bytes.readUInt16LE(10),hy:bytes.readUInt16LE(12)};
  const role=file.split('.')[0];
  // An RT_CURSOR contains the hotspot followed by the whole 64 px DIB.
  const strip=Array.from({length:71},(_,i)=>{
    const image=scaled(role,shape,(942+i)/1000);
    return Buffer.concat([image.subarray(10,14),image.subarray(22)]);
  });
  writeFileSync(join(framesDir,role+'.frames'),Buffer.concat(strip));
}

function scaled(role,{pixels,hx,hy},scale){
  const n=64;
  const tx=hx+.5, ty=hy+.5;
  if(role==='arrow'){
    const src=(x,y)=>{
      const u=(x+.5-tx)/scale+tx-(n/2-11), v=(y+.5-ty)/scale+ty-(n/2-12);
      return u>=0&&v>=0&&u<32&&v<32?core(u,v,scale):[0,0,0,0];
    };
    return cur([dib(n,hx,hy,src)]);
  }
  // Sample in premultiplied alpha to avoid dark outlines near transparency.
  return cur([dib(n,hx,hy,(x,y)=>{
    const u=hx+(x-hx)/scale, v=hy+(y-hy)/scale;
    const sx=Math.floor(u),sy=Math.floor(v);
    let r=0,g=0,b=0,a=0;
    for(let j=sy;j<=sy+1;j++)for(let i=sx;i<=sx+1;i++) {
      if(i<0||j<0||i>=n||j>=n)continue;
      const off=4*((n-1-j)*n+i);
      const w=(1-Math.abs(u-i))*(1-Math.abs(v-j))*pixels[off+3];
      a+=w;r+=pixels[off+2]*w;g+=pixels[off+1]*w;b+=pixels[off]*w;
    }
    return a>=.5?[r/a,g/a,b/a,a]:[0,0,0,0];
  })]);
}
