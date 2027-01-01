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
export { core, disk };
