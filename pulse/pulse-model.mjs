import {crc32, deflateSync} from 'node:zlib';

// Calibrated in the user's screenshot pixels. The tip is near (1,1).
const corners = [[5.348,5.369],[24.478,12.023],[15.436,16.539],[11.633,25.569]];
const edges = corners.map(([x,y],i) => {
  const [u,v] = corners[(i+1)%4];
  return [x,y,u-x,v-y,1/((u-x)**2+(v-y)**2)];
});
const clamp = t => Math.max(0,Math.min(1,t));
function distance(x,y) {
  let sides = 0, d2 = Infinity;
  for (let i=0; i<4; i++) {
    const [ax,ay,dx,dy,inv] = edges[i];
    const u=x-ax, v=y-ay;
    if (u*dy-v*dx <= 0) sides |= 1<<i;
    const t=clamp((u*dx+v*dy)*inv);
    d2=Math.min(d2,(u-t*dx)**2+(v-t*dy)**2);
  }
  return (sides & 9) === 9 && (sides & 6) ? 0 : Math.sqrt(d2);
}

function core(x,y,scale) {
  const d=distance(x,y);
  const a=clamp(.5+(4.75-d)*scale);
  const body=clamp(.5+(1.77-d)*scale);
  return [209-201*body,216-208*body,224-216*body,255*a];
}
function disk(x,y,strength=1) {
  const d=(x*x+y*y)/(2*33*33);
  return [49,154,251,108*strength*Math.exp(-d)];
}
function be(n) {
  const b = Buffer.alloc(4);
  b.writeUInt32BE(n);
  return b;
}
function chunk(tag,...parts) {
  const body=Buffer.concat([Buffer.from(tag),...parts]);
  return Buffer.concat([be(body.length-4),body,be(crc32(body))]);
}
function header(w,h) {
  return [Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',be(w),be(h),Buffer.from([8,6,0,0,0]))];
}
const end = chunk('IEND');
function pixels(w,h,fn) {
  const bytes = new Uint8ClampedArray((w*4+1)*h);
  for (let y=0;y<h;y++) for (let x=0;x<w;x++)
    bytes.set(fn(x+.5,y+.5),y*(w*4+1)+1+4*x);
  return deflateSync(bytes);
}
function png(w,h,fn) {
  return Buffer.concat([...header(w,h),chunk('IDAT',pixels(w,h,fn)),end]);
}
export const arrow = png(256,256,(x,y)=>core(x/8,y/8,8));
export const halo = png(432,432,(x,y)=>disk(x/2-108,y/2-108,255/108));

// Render only the analytic geometry. Uploaded screenshots are never bundled.
export function sample(x,y,scale=1,breath=0) {
  const [r,g,b,a]=disk((x/scale-11)/(1+.035*breath),(y/scale-12.5)/(1+.035*breath),1+.095*breath);
  const bg=[23,24,26], rgb=[r,g,b];
  const fg = x>=0 && y>=0 && x<32*scale && y<32*scale
    ? core(x/scale,y/scale,scale) : [0,0,0,0];
  return [0,1,2].map(i=>{
    const base=bg[i]+(rgb[i]-bg[i])*a/255;
    return base+(fg[i]-base)*fg[3]/255;
  }).concat(255);
}

export function demo() {
  const w=272,h=232,count=84;
  const parts=[...header(w,h),chunk('acTL',be(count),be(0))];
  let seq=0;
  for (let i=0;i<count;i++) {
    const t=i/30, a=clamp((t-1.05)/.09), b=clamp((t-1.4)/.24);
    const down=(1-(1-a)**3)*Math.cos(b*Math.PI*1.45)*Math.exp(-5.2*b)*(1-b);
    const factor=1-.058*down;
    const breath=Math.sin(t*Math.PI*2/2.8);
    const body=pixels(w,h,(x,y)=>sample(x-125,y-103.5,factor,breath));
    parts.push(chunk('fcTL',be(seq++),be(w),be(h),be(0),be(0),Buffer.from([0,1,0,30,0,0])));
    parts.push(i ? chunk('fdAT',be(seq++),body) : chunk('IDAT',body));
  }
  return Buffer.concat([...parts,end]);
}
