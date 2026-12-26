'use strict';
const $ = id => document.getElementById(id);
const preview = $('play'), surface = $('surface'), pointer = $('pointer');
const menu = $('more'), all = $('all'), statusLine = $('status');
const ru = document.documentElement.lang === 'ru';
const reduced = matchMedia('(prefers-reduced-motion: reduce)');
const spots = [[5,5],[14,8],[16,16],[16,16],[16,16],[16,16],[16,16],[5,5],[5,5],[7,24],[16,16],[16,16],[16,16],[16,16],[16,8],[13,9],[13,9]];
const choices = Array.from(preview.querySelectorAll('.choice'));
const names = Array.from(menu.querySelectorAll('.choice'), b=>b.title);
let current = 0, active = 0, frameID, over = false, lastMode = 'dark', requestMode = 0;
const sprite = {};
for(const name of ['dark','light']){
  const img = new Image();
  img.src = new URL('assets/'+name+'.png',document.currentScript.src);
  sprite[name] = img;
}
function cell(n){
  pointer.style.setProperty('--x',n%10);
  pointer.style.setProperty('--y',Math.floor(n/10));
}
function animate(){
  cancelAnimationFrame(frameID);
  cell(active);
  if(![6,7].includes(active) || reduced.matches || !over || document.hidden)return;
  let previous=-1;
  function draw(now) {
    const f = Math.floor((now%1000)*30/1000);
    if(f!==previous)cell(f===0?active:(active===6?16:45)+f);
    previous=f;
    frameID=requestAnimationFrame(draw);
  }
  frameID=requestAnimationFrame(draw);
}
new IntersectionObserver(([entry])=>{over=entry.isIntersecting;animate()}).observe(preview);
document.addEventListener('visibilitychange',animate);
reduced.addEventListener('change',animate);
function gallery(show){
  menu.hidden=!show;
  all.setAttribute('aria-expanded',String(show));
  $('roleName').textContent=names[current];
  if(show){
    rest();
    menu.querySelector('[aria-pressed=true]').focus({preventScroll:true});
  }
}
function showShape(n){
  if(pointer.dataset.shape===String(n))return;
  active=n;
  pointer.dataset.shape=n;
  animate();
}
function select(n){
  current=n;
  showShape(n);
  for(const b of choices)b.setAttribute('aria-pressed',String(+b.dataset.index===n));
  all.setAttribute('aria-pressed',String(n>6));
  statusLine.textContent=names[n];
}
select(0);
for(const b of choices){
  b.addEventListener('click',()=>{
    desktop.dismiss();
    select(Number(b.dataset.index));
    if(!menu.hidden){gallery(false);all.focus({preventScroll:true});}
  });
  for(const evt of ['focus','pointerenter'])b.addEventListener(evt,()=>{$('roleName').textContent=b.title;});
}
all.onclick=()=>gallery(menu.hidden);
$('close').onclick=()=>{gallery(false);all.focus({preventScroll:true});};
document.addEventListener('pointerdown',e=>{
  if(!menu.hidden&&!menu.contains(e.target)&&!all.contains(e.target))gallery(false);
},true);
const modes=Array.from(preview.querySelectorAll('[data-mode]'));
for(const button of modes)button.onclick=async()=>{
  const mode=button.dataset.mode;
  const id=++requestMode;
  try{await sprite[mode].decode()}catch{ return; }
  if(id!==requestMode)return;
  lastMode=mode;
  preview.classList.toggle('light',mode==='light');
  for(const b of modes)b.setAttribute('aria-pressed',String(b===button));
  statusLine.textContent=button.textContent;
};
$('bg').onclick=()=>{
  const n=(+preview.dataset.bg+1)%4;
  preview.dataset.bg=n;
  statusLine.textContent=(ru?['Горы','Светлый фон','Тёмный фон','Два цвета']:['Mountains','Light background','Dark background','Split background'])[n];
};
function expand(){
  rest();gallery(false);
  const big=preview.classList.toggle('big');
  for(const el of document.querySelectorAll('header,.intro,#downloads,#install,footer'))el.inert=big;
  const label=big?(ru?'Свернуть просмотр':'Exit expanded preview'):(ru?'Развернуть просмотр':'Expand preview');
  $('expand').setAttribute('aria-pressed',String(big));
  $('expand').title=label;
  $('expand').setAttribute('aria-label',label);
  $('expand').focus({preventScroll:true});
}
$('expand').onclick=expand;
document.addEventListener('keydown',e=>{
  if(e.key==='Escape'){
    if(!menu.hidden){gallery(false);all.focus({preventScroll:true})}
    else if(!desktop.escape() && preview.classList.contains('big'))expand();
  }
  if(e.target.matches('.choice')&&['ArrowRight','ArrowLeft','ArrowUp','ArrowDown'].includes(e.key)){
    e.preventDefault();
    const group=Array.from(e.target.parentElement.querySelectorAll('.choice'));
    const step={ArrowRight:1,ArrowLeft:-1,ArrowUp:-6,ArrowDown:6}[e.key];
    group[(group.indexOf(e.target)+group.length+step)%group.length].focus();
  }
});
let lastPoint,touchTimer;
function rest(){
  clearTimeout(touchTimer);
  lastPoint=null;
  showShape(current);
  surface.classList.remove('live');
  pointer.style.removeProperty('transform');
}
const desktop=createDesktop({surface,ru,statusLine,refresh(){
  if(lastPoint)move(lastPoint);
}});
function move(e){
  if(!menu.hidden||!sprite[lastMode].naturalWidth)return;
  const r=surface.getBoundingClientRect(),touch=e.pointerType==='touch';
  let x=e.clientX-r.left,y=e.clientY-r.top;
  if(x<0||y<0||x>r.width||y>r.height){rest();return}
  lastPoint={clientX:e.clientX,clientY:e.clientY,pointerType:e.pointerType};
  showShape(desktop.shape(e.clientX,e.clientY) ?? current);
  if(touch){y=Math.max(26,y-54);x=Math.min(r.width-22,Math.max(20,x))}
  const [hx,hy]=spots[current];
  surface.classList.add('live');
  pointer.style.transform='translate3d('+x+'px,'+y+'px,0) translate('+(-hx*100/32)+'%,'+(-hy*100/32)+'%)';
}
surface.addEventListener('pointermove',move);
surface.addEventListener('pointerenter',e=>{clearTimeout(touchTimer);move(e)});
surface.addEventListener('pointerdown',e=>{
  clearTimeout(touchTimer);
  move(e);
  if(e.target.closest('[data-cursor]'))return;
  const box=surface.getBoundingClientRect();
  const ring=document.createElement('i');
  ring.className='ring';
  ring.style.left=(e.clientX-box.left)+'px';
  ring.style.top=(e.clientY-box.top)+'px';
  surface.append(ring);
  setTimeout(()=>ring.remove(),650);
});
surface.addEventListener('pointerup',e=>{
  if(e.pointerType==='touch')touchTimer=setTimeout(rest,740);
});
surface.addEventListener('pointerleave',e=>{if(e.pointerType!=='touch')rest()});
surface.addEventListener('pointercancel',rest);
window.addEventListener('blur',rest);
document.querySelector('.lang').addEventListener('click',e=>{
 if(['#downloads','#install'].includes(location.hash))e.currentTarget.hash=location.hash;
});
