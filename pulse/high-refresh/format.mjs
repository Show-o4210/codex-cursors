import {core} from './geometry.mjs';
export function dib(n, hx, hy, paint) {
  const stride=Math.ceil(n/32)*4, mask=40+n*n*4, data=Buffer.alloc(mask+stride*n);
  data.writeUInt32LE(40); data.writeInt32LE(n,4); data.writeInt32LE(n*2,8);
  data.writeUInt16LE(1,12); data.writeUInt16LE(32,14); data.writeUInt32LE(n*n*4,20);
  for(let y=0;y<n;y++) for(let x=0;x<n;x++) {
    const i=40+4*((n-y-1)*n+x);
    const [r,g,b,a]=paint(x,y);
    // The 1-bit AND mask describes the solid pointer, not the translucent disk.
    if(Math.round(a)<128) data[mask+stride*(n-y-1)+(x>>3)]|=128>>(x&7);
    if(Math.round(a)>0) {data[i]=Math.round(b); data[i+1]=Math.round(g); data[i+2]=Math.round(r); data[i+3]=Math.min(255,Math.round(a));}
  }
  return {n,hx,hy,data};
}
export function cur(items) {
  const head=Buffer.alloc(6+16*items.length);
  head.writeUInt16LE(2,2);head.writeUInt16LE(items.length,4);
  let off=head.length;
  for(const [i,v] of items.entries()){
    const p=6+i*16;
    head[p]=head[p+1]=v.n&255;
    head.writeUInt16LE(v.hx,p+4);head.writeUInt16LE(v.hy,p+6);
    head.writeUInt32LE(v.data.length,p+8);head.writeUInt32LE(off,p+12);
    off+=v.data.length;
  }
  return Buffer.concat([head,...items.map(v=>v.data)]);
}
function ints(...n) {const b=Buffer.alloc(n.length*4);n.forEach((v,i)=>b.writeUInt32LE(v,4*i));return b;}
export function ani(frames,ticks=4,n=0) {
  const tag=s=>Buffer.from(s,'ascii');
  const body=Buffer.concat(frames.flatMap(f=>[tag('icon'),ints(f.length),f]));
  return Buffer.concat([tag('RIFF'),ints(60+body.length),tag('ACONanih'),ints(36,36,frames.length,frames.length,n,n,32,1,ticks,1),
    tag('LIST'),ints(4+body.length),tag('fram'),body]);
}
export function halo(n,cx,cy,source,phase,spread=33,amount=108) {
  const s=spread*(1+.035*phase),strength=amount*(1+.095*phase);
  const radius=Math.min(cx,cy,n-cx,n-cy)-.5;
  return (x,y)=>{
    const [r,g,b,alpha]=source(x,y);
    const d2=(x+.5-cx)**2+(y+.5-cy)**2;
    const u=Math.sqrt(d2)/radius;
    // Preserve the central lobe, spend most of the radius on the roll-off.
    // The last few levels of alpha use fixed spatial rounding, so the visible
    // contour doesn't end on a solid circle or sparkle between ANI frames.
    const q=Math.max(0,(u-.20)/.80);
    const fade=Math.max(0,1-q*q);
    const light=strength*Math.exp(-.5*d2/(s*s))*fade*fade*(1-alpha/255);
    const a=light+alpha;
    if(alpha===0 && a<40){
      const fract=t=>t-Math.floor(t);
      const threshold=fract(52.982*Math.fround(fract(.06711056*x+.00583715*y)));
      const opacity=Math.floor(a+threshold);
      if(!opacity)return [0,0,0,0];
      const color=1-Math.exp(-a/3);
      return [49*color,154*color,251*color,opacity];
    }
    if(a<.5)return [0,0,0,0];
    return [(r*alpha+light*49)/a,(g*alpha+light*154)/a,(b*alpha+light*251)/a,a];
  };
}
export function arrow(n,phase,scale=1,spread=33,glow=true) {
  const x0=Math.round(n/2-11*scale),y0=Math.round(n/2-12.5*scale);
  const tip=Math.max(1,Math.round(1.8*scale));
  const src=(x,y)=>{
    const px=(x+.5-x0)/scale,py=(y+.5-y0)/scale;
    return px>=0&&py>=0&&px<32&&py<32?core(px,py,scale):[0,0,0,0];
  };
  return dib(n,x0+tip,y0+tip,glow?halo(n,x0+11*scale,y0+12.5*scale,src,phase,spread):src);
}
