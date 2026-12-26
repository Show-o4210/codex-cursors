'use strict';

function createDesktop({surface,ru,statusLine,refresh}){
  const desk=document.getElementById('desktop');
  const toggle=document.getElementById('deskSwitch');
  const hint=document.getElementById('hint'), originalHint=hint.innerHTML;
  const t=(en,other)=>ru?other:en;
  const labels={
    projects:t('Projects','Проекты'), photos:t('Photos','Фото'), note:t('Note.txt','Текст.txt'),
    sketch:t('Sketch','Рисунок'), person:t('Contact','Контакт'), location:t('Location','Место'),
    photo:t('Sunset','Закат'), help:t('Help','Справка')
  };
  const folders=['projects','photos'];
  const icon=(body)=>'<svg aria-hidden="true" viewBox="0 0 64 64">'+body+'</svg>';
  const folder=(id,back,top,bottom)=>icon(
    '<defs><linearGradient id="'+id+'" x2="0" y2="1"><stop stop-color="'+top+'"/><stop offset="1" stop-color="'+bottom+'"/></linearGradient></defs>'+
    '<path fill="'+back+'" d="M3 16q0-6 6-6h14q3 0 5 2l5 5h22q6 0 6 6v25q0 6-6 6H9q-6 0-6-6Z"/>'+
    '<rect x="7" y="20" width="50" height="28" rx="4" fill="white"/>'+
    '<path fill="url(#'+id+')" stroke="#ffffff77" d="M2 28q0-5 5-5h50q5 0 5 5l-2 22q-.5 5-6 5H10q-5.5 0-6-5Z"/>');
  const art={
    projects:folder('blueTab','#3687de','#8adcff','#469bf4'),
    photos:folder('goldTab','#f09a20','#ffe58b','#ffb740'),
    note:icon('<path fill="#fff" stroke="#bcc6d4" d="M12 9q0-5 5-5h21l14 14v37q0 5-5 5H17q-5 0-5-5Z"/><path d="M38 4v10q0 4 4 4h10" fill="#d2deec"/><path d="M21 26h22M21 33h22M21 40h22M21 47h12" stroke="#8ca2b9" stroke-linecap="round" stroke-width="2.4"/>'),
    sketch:icon('<rect x="7" y="7" width="50" height="50" rx="10" fill="white"/><path d="M14 40q19-31 9-5t16-5" stroke="#548dea" stroke-width="3" fill="none"/><path d="m31 36 21-28 7 5-21 28-10 5Z" fill="#f9b84f"/><path d="m31 36 7 5-10 5Z" fill="#353231"/>'),
    person:icon('<circle cx="32" cy="32" r="26" fill="#8781c6"/><circle cx="32" cy="24" r="9" fill="white"/><path d="M15 46a18 14 0 0 1 34 0Q32 59 15 46" fill="white"/>'),
    photo:icon('<rect x="2" y="9" width="60" height="46" rx="6" fill="white"/><path d="M6 14h52v35H6Z" fill="#ffcdaa"/><circle cx="43" cy="26" r="7" fill="#fff8cb"/><path d="m6 39 15-14 17 15 10-7 10 7v9H6Z" fill="#557398"/>'),
    location:icon('<path fill="#ec6863" d="M32 60S10 40 10 26a22 22 0 0 1 44 0q0 14-22 34"/><circle cx="32" cy="26" r="9" fill="white"/>')
  };
  const btn=(id,path,shape,label)=>'<button id="'+id+'" data-cursor="'+shape+'" aria-label="'+label+'"><svg aria-hidden="true" width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="'+path+'"/></svg></button>';
  const edges={n:11,s:11,e:12,w:12,nw:4,se:4,ne:13,sw:13};
  desk.innerHTML='<div class="shortcuts"></div><div class="file-window" role="group" aria-labelledby="fileTitle" data-cursor="0" hidden>'+
    '<div class="file-bar" data-cursor="5">'+btn('fileBack','M12 20V4m-7 7 7-7 7 7',14,t('Up one level','На уровень выше'))+
    '<strong id="fileTitle"></strong>'+btn('fileHelp','M9 8a3 3 0 1 1 4 3q-1 .5-1 2v1m0 4v.1',8,labels.help)+
    btn('fileClose','M6 6l12 12M6 18 18 6',1,t('Close window','Закрыть окно'))+
    '</div><div class="file-body"></div>'+
    Object.entries(edges).map(([edge,cursor])=>'<div class="resize" data-edge="'+edge+'" data-cursor="'+cursor+'"></div>').join('')+'</div>';
  const shortcuts=desk.querySelector('.shortcuts'), panel=desk.querySelector('.file-window'), body=desk.querySelector('.file-body');
  const close=desk.querySelector('#fileClose'), help=desk.querySelector('#fileHelp'), back=desk.querySelector('#fileBack');
  const summary=t('Open a folder or drag Note.txt','Откройте папку или перетащите файл');
  const home='desktop';
  let fileHome=home,page='',previous='',note=t('Try selecting this text. You can also type your own note.','Попробуйте выделить этот текст. Здесь можно написать свою заметку.');
  let gesture,loading,timeout,focusReturn,skipClick=false;
  const clamp=(num,min,max)=>Math.max(min,Math.min(num,max));
  const tile=(id)=>{
    const shape=({person:16,location:15})[id]??1;
    return '<button class="item" data-file="'+id+'" data-cursor="'+shape+'">'+art[id]+'<span>'+labels[id]+'</span></button>';
  };
  function icons(){
    shortcuts.innerHTML=folders.map(tile).join('')+(fileHome===home?tile('note'):'');
    mark();
  }
  function mark(){
    for(const el of shortcuts.children)el.setAttribute('aria-expanded',String(el.dataset.file===page));
  }
  function resetBox(){
    if(panel.hidden)return;
    const w=desk.clientWidth,h=desk.clientHeight;
    const space=shortcuts.offsetWidth+8;
    const width=Math.min(w-space,Math.max(235,Math.min(390,w*.62)));
    const height=Math.min(h-4,Math.max(194,Math.min(254,h*.84)));
    box(Math.max(space,(w-width)/2+space*.35),(h-height)/2,width,height);
  }
  function box(x,y,width,height){
    Object.assign(panel.style,{left:x+'px',top:y+'px',width:width+'px',height:height+'px'});
  }
  new ResizeObserver(resetBox).observe(desk);
  function stopLoading(){
    clearTimeout(timeout);
    loading=null;
  }
  function dismiss(){
    stopLoading();
    panel.hidden=true;
    body.replaceChildren();
    surface.classList.remove('has-window');
    page='';
    mark();
    refresh();
  }
  function closeWindow(){
    dismiss();
    if(focusReturn?.isConnected)focusReturn.focus({preventScroll:true});
  }
  function up(){
    const parent=page==='help'?previous:page==='note'?fileHome:({sketch:'projects',person:'projects',photo:'photos',location:'photos'})[page];
    if(!parent||parent===home)closeWindow();
    else open(parent,false);
  }
  const canvas=document.createElement('canvas');
  canvas.width=900;canvas.height=450;canvas.dataset.cursor=3;
  canvas.setAttribute('aria-label',t('Drawing area','Поле для рисования'));
  const pen=canvas.getContext('2d');
  pen.lineCap='round';pen.strokeStyle='#3075d0';pen.lineWidth=6;
  function open(id,busy=true){
    const first=panel.hidden;
    if(first)focusReturn=document.activeElement;
    if(id==='help')previous=page;
    page=id;
    stopLoading();
    panel.hidden=false;
    surface.classList.add('has-window');
    if(first)resetBox();
    desk.querySelector('#fileTitle').textContent=labels[id];
    help.hidden=id==='help';
    const mini=(action,text)=>'<button class="mini" data-cursor="1" data-action="'+action+'">'+text+'</button>';
    if(folders.includes(id)){
      const items=id==='projects'?['sketch','person']:['photo','location'];
      if(fileHome===id)items.push('note');
      body.innerHTML='<div class="file-grid">'+items.map(tile).join('')+'</div>'+
        (fileHome===id?mini('restore',t('Move note to desktop','Вернуть файл на стол')):'<p>'+t('Drag the note here','Перетащите сюда файл')+'</p>');
    }else if(id==='note'){
      body.innerHTML='<textarea spellcheck="false" data-cursor="2" aria-label="'+labels.note+'"></textarea>';
      const field=body.firstElementChild;
      field.value=note;
      field.oninput=()=>{note=field.value};
    }else if(id==='sketch'){
      body.innerHTML=mini('clear',t('Clear drawing','Очистить рисунок'));
      body.prepend(canvas);
    }else if(id==='person'){
      body.innerHTML='<div class="portrait" data-cursor="16">S</div><p data-cursor="2" class="line" style="text-align:center">silencen0va</p>';
    }else if(id==='photo'){
      body.innerHTML='<img class="picture" alt="'+t('Sunset over the lake','Закат над озером')+'" src="'+(ru?'../':'./')+'assets/summit.webp">';
    }else if(id==='location'){
      body.innerHTML='<p class="line" data-cursor="2">'+t('Lake viewpoint · A fictional location on the desktop wallpaper.','Вид на озеро · Вымышленное место с обоев рабочего стола.')+'</p>'+mini('view',t('View photo','Смотреть фото'));
    }else{
      body.innerHTML='<p class="line" data-cursor="2">'+t('Drag the title bar to move this window. Pull an edge or corner to resize it. Try drawing in Projects, or drag the note into a folder. Changes last until you reload the page.','Перетащите окно за заголовок. Потяните за край или угол, чтобы изменить размер. В «Проектах» можно порисовать. Заметку можно перемещать между папками. Обновление страницы сбросит изменения.')+'</p>';
    }
    body.scrollTop=0;
    mark();
    if(busy&&(folders.includes(id)||id==='photo')){
      loading=id==='projects'?7:6;
      timeout=setTimeout(()=>{loading=null;refresh()},780);
    }
    statusLine.textContent=labels[id];
    back.focus({preventScroll:true});
    refresh();
  }
  close.onclick=closeWindow;
  back.onclick=up;
  help.onclick=()=>open('help');
  function relocate(dest){
    fileHome=dest;
    icons();
    toggleIcons();
    if(dest===home)dismiss();
    else open(dest,false);
    statusLine.textContent=dest===home?t('Note moved to desktop','Файл на рабочем столе'):labels.note+' → '+labels[dest];
  }
  desk.addEventListener('click',e=>{
    if(skipClick&&e.detail){skipClick=false;return}
    const b=e.target.closest('button');
    if(!b)return;
    if(b.dataset.file)open(b.dataset.file);
    if(b.dataset.action==='clear')pen.clearRect(0,0,canvas.width,canvas.height);
    if(b.dataset.action==='restore')relocate(home);
    if(b.dataset.action==='view')open('photo');
  });
  function at(x,y){return document.elementFromPoint(x,y)}
  function dropTarget(x,y){
    const el=at(x,y);
    const item=el?.closest('[data-file]');
    if(item&&folders.includes(item.dataset.file))return item.dataset.file;
    if(panel.contains(el))return folders.includes(page)?page:null;
    if(surface.contains(el)&&!item)return home;
    return null;
  }
  function shape(x,y){
    if(desk.hidden)return;
    if(gesture?.started){
      if(gesture.type==='note')return dropTarget(x,y)?5:10;
      return gesture.cursor;
    }
    const el=at(x,y)?.closest('[data-cursor]');
    if(loading!=null&&!panel.contains(el))return loading;
    if(el&&desk.contains(el))return Number(el.dataset.cursor);
  }
  function stroke(e,first){
    const r=canvas.getBoundingClientRect();
    const x=(e.clientX-r.left)*canvas.width/r.width,y=(e.clientY-r.top)*canvas.height/r.height;
    if(first){pen.beginPath();pen.moveTo(x,y)}
    pen.lineTo(x,y);pen.stroke();
  }
  // Handle taps directly so a quick tap after a drag isn't lost to scroll inertia.
  let tap;
  desk.addEventListener('touchstart',e=>{
    const button=e.target.closest('button');
    tap=button&&e.touches.length===1?{button,start:e.touches[0]}:null;
  },{passive:true});
  desk.addEventListener('touchend',e=>{
    if(!tap||!e.cancelable)return;
    e.preventDefault();
    const {button,start}=tap;
    tap=null;
    const point=e.changedTouches[0];
    if(!skipClick && desk.contains(button) && Math.hypot(point.clientX-start.clientX,point.clientY-start.clientY)<10)button.click();
  },{passive:false});
  desk.addEventListener('touchcancel',()=>{tap=null});
  desk.addEventListener('pointerdown',e=>{
    if(!e.isPrimary||e.button!==0||gesture)return;
    stopLoading();
    skipClick=false;
    const el=e.target.closest('[data-cursor]');
    if(!el)return;
    const type=el===canvas?'draw':el.dataset.edge?'resize':el.matches('.file-bar')?'move':el.dataset.file==='note'?'note':null;
    if(!type)return;
    gesture={type,el,id:e.pointerId,x:e.clientX,y:e.clientY,edge:el.dataset.edge,cursor:+el.dataset.cursor,
      left:panel.offsetLeft,top:panel.offsetTop,w:panel.offsetWidth,h:panel.offsetHeight};
    el.setPointerCapture(e.pointerId);
    if(type==='draw'){
      gesture.started=true;
      gesture.cursor=9;
      stroke(e,true);
    }
  });
  desk.addEventListener('pointermove',e=>{
    const g=gesture;
    if(!g||g.id!==e.pointerId)return;
    const dx=e.clientX-g.x,dy=e.clientY-g.y;
    if(!g.started&&Math.hypot(dx,dy)<4)return;
    g.started=true;
    const w=desk.clientWidth,h=desk.clientHeight;
    if(g.type==='draw')stroke(e,false);
    if(g.type==='move')box(clamp(g.left+dx,0,w-g.w),clamp(g.top+dy,0,h-g.h),g.w,g.h);
    if(g.type==='resize'){
      let l=g.left,r=l+g.w,t=g.top,b=t+g.h;
      const minW=Math.min(185,w),minH=Math.min(148,h);
      if(g.edge.includes('w'))l=clamp(l+dx,0,r-minW);
      if(g.edge.includes('e'))r=clamp(r+dx,l+minW,w);
      if(g.edge.includes('n'))t=clamp(t+dy,0,b-minH);
      if(g.edge.includes('s'))b=clamp(b+dy,t+minH,h);
      box(l,t,r-l,b-t);
    }
    if(g.type==='note'){
      if(!g.ghost){
        g.ghost=document.createElement('div');
        g.ghost.className='item drag-file';
        g.ghost.innerHTML=art.note;
        desk.append(g.ghost);
      }
      const r=desk.getBoundingClientRect();
      g.ghost.style.left=e.clientX-r.left+'px';
      g.ghost.style.top=e.clientY-r.top+'px';
      const dest=dropTarget(e.clientX,e.clientY);
      for(const b of shortcuts.children)b.classList.toggle('target',b.dataset.file===dest);
    }
  });
  function end(e){
    const g=gesture;
    if(!g||(e.pointerId!=null&&g.id!==e.pointerId))return;
    gesture=null;
    g.ghost?.remove();
    for(const b of shortcuts.children)b.classList.remove('target');
    if(g.el.hasPointerCapture(g.id))g.el.releasePointerCapture(g.id);
    if(g.started){
      skipClick=true;
      if(g.type==='note'&&e.type==='pointerup'){
        const dest=dropTarget(e.clientX,e.clientY);
        if(dest&&dest!==fileHome)relocate(dest);
      }
    }
    refresh();
  }
  for(const event of ['pointerup','pointercancel','lostpointercapture'])desk.addEventListener(event,end);
  window.addEventListener('blur',end);
  function toggleIcons(){
    if(desk.hidden){
      hint.innerHTML=originalHint;
    }else{
      const label=document.createElement('span');
      label.textContent=fileHome===home?summary:labels.note+' → '+labels[fileHome];
      hint.replaceChildren(label);
    }
    toggle.title=desk.hidden?t('Show desktop icons','Показать значки'):t('Hide desktop icons','Скрыть значки');
    toggle.setAttribute('aria-pressed',String(!desk.hidden));
  }
  toggle.onclick=()=>{dismiss();desk.hidden=!desk.hidden;toggleIcons()};
  icons();
  toggleIcons();
  return {shape,dismiss,escape(){
    if(gesture){end({});return true}
    if(panel.hidden)return false;
    closeWindow();return true;
  }};
}
