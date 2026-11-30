'use strict';
const demo = location.protocol === 'file:' || new URLSearchParams(location.search).get('demo') === '1';
const root = document.querySelector('#app');
document.querySelector('#demo').hidden = !demo;
let token = '', screen = new AbortController();
const num = new Intl.NumberFormat('fa-IR');
const date = (s, time = true) => !s || !Number.isFinite(Date.parse(s)) ? '—' : new Intl.DateTimeFormat('fa-IR', {dateStyle:'medium', ...(time ? {timeStyle:'short'} : {timeZone:'UTC'})}).format(new Date(s));
const kinds = ['','آموزش عمومی','راهنمای بیماری','آشنایی با عمل','پیش از عمل','پس از عمل','راهنمای دارو'];
const stages = ['','پیش از عمل','پس از عمل','پیگیری'];
const modes = ['','حضوری','غیرحضوری'];
const statuses = ['','درخواست‌شده','تأییدشده','انجام‌شده','لغوشده','عدم مراجعه'];
const el = (tag, text, cls) => { const n = document.createElement(tag); if (text !== undefined && text !== null) n.textContent = text; if (cls) n.className = cls; return n; };
const link = (label, href, cls='btn') => {const n=el('a',label,cls); n.href=href; return n;};
const btn = (label, run) => {const n=el('button',label,'btn'); n.type='button'; n.onclick=run; return n;};
function safeUrl(raw, external=false) { if(typeof raw!=='string'||!raw.trim())return null; try { const u = new URL(raw, location.href); return ['https:','http:'].includes(u.protocol) && (external || u.origin === location.origin) ? u.href : null; } catch { return null; } }
function tokenPanel(parent) {
  if (demo) return;
  const box=el('section',null,'panel token');
  if (token) { box.append(el('span','توکن فقط در حافظهٔ همین صفحه است. '),btn('قطع اتصال',()=>{token='';render();})); }
  else {
    const form=el('form'), label=el('label'), input=el('input'), submit=el('button','اتصال به API','btn primary');
    input.type='password'; input.autocomplete='off'; input.dir='ltr'; input.required=true;
    label.append(el('span','توکن دسترسی صادرشده از سامانهٔ ورود مطب'),input);
    form.append(label,el('p','این برنامه فرم ورود یا ثبت‌نام ندارد؛ توکن را از صادرکنندهٔ مجاز بگیرید.','meta'),submit);
    form.onsubmit=e=>{e.preventDefault(); const value=input.value.trim(); if(value){token=value; input.value=''; render();}};
    box.append(form);
  }
  parent.append(box);
}
async function api(path, {method='GET', body, auth=false, signal}={}) {
  if(demo) { if(method!=='GET') throw new Error('در پیش‌نمایش هیچ اطلاعاتی ثبت نمی‌شود.'); return samples(path); }
  if(auth && !token) throw new Error('برای دیدن این بخش ابتدا توکن معتبر وارد کنید.');
  const headers={Accept:'application/json'};
  if(auth) headers.Authorization=`Bearer ${token}`;
  if(body) headers['Content-Type']='application/json';
  let res;
  try{res=await fetch('/api/'+path,{method,body:body?JSON.stringify(body):undefined,headers,signal,cache:'no-store',redirect:'error',credentials:'omit'});}
  catch(e){if(e.name==='AbortError')throw e; throw new Error('ارتباط با API برقرار نشد. از اجرا بودن بک‌اند مطمئن شوید.');}
  if(res.status===401) throw new Error('توکن معتبر نیست، منقضی شده یا احراز هویت سرور تنظیم نشده است.');
  if(res.status===403) throw new Error('حساب شما اجازهٔ این عملیات را ندارد.');
  if(res.status===404) throw new Error('مورد درخواستی پیدا نشد.');
  if(res.status>=500) throw new Error('سرور نتوانست درخواست را انجام دهد. اتصال دیتابیس و تنظیمات سرور را بررسی کنید.');
  if(!res.ok){const data=await res.json().catch(()=>null); const errors=Object.values(data?.errors||{}).flat().filter(x=>typeof x==='string'); throw new Error(errors.join(' • ')||data?.detail||data?.message||`درخواست انجام نشد (HTTP ${res.status}).`);}
  return res.status===204 ? undefined : res.json();
}
function page(title,description){const p=el('section',null,'page'); const h=el('h1',title);h.tabIndex=-1;p.append(h,el('p',description,'muted'));root.append(p);return p;}
function notice(text,kind=''){const d=el('div',text,`notice ${kind}`);d.setAttribute('role',kind==='error'?'alert':'status');return d;}
function cards(parent,path, painter,{auth=false,makeQuery=()=>({})}={}){
  const out=el('div'), pager=el('div',null,'pager'), parentSignal=screen.signal;parent.append(out,pager);
  let request=0;
  async function load(index=1){
    const key=++request; out.replaceChildren(notice('در حال دریافت اطلاعات…'));pager.replaceChildren();
    try{
      const q=new URLSearchParams({pageIndex:index,pageSize:12,...makeQuery()});
      const data=await api(`${path}?${q}`,{auth,signal:parentSignal});if(key!==request||parentSignal.aborted)return;
      const rows=data.result||[]; const grid=el('div',null,'grid'); rows.forEach(item=>grid.append(painter(item)));
      out.replaceChildren(rows.length?grid:notice('موردی برای نمایش وجود ندارد.'));
      const previous=btn('قبلی',()=>load(index-1)), next=btn('بعدی',()=>load(index+1));previous.disabled=index<=1;next.disabled=index*12>=data.count;
      if(data.count>12||index>1)pager.append(previous,el('span',`صفحهٔ ${num.format(index)}`),next);
    }catch(e){if(key===request&&!parentSignal.aborted)out.replaceChildren(notice(e.message,'error'));}
  }
  load(); return load;
}
function card(title,description,badge){const a=el('article',null,'card');if(badge)a.append(el('span',badge,'eyebrow'));a.append(el('h3',title));if(description)a.append(el('p',description,'text'));return a;}
function select(options,placeholder){const input=el('select'); if(placeholder){const o=el('option',placeholder);o.value='';input.append(o);} options.forEach(([v,t])=>{const o=el('option',t);o.value=v;input.append(o);});return input;}
function labeled(label,input){const wrapper=el('label');wrapper.append(el('span',label),input);return wrapper;}
function filters(parent,{search=true}={}){const form=el('form',null,'toolbar');let searchInput;if(search){searchInput=el('input');searchInput.type='search';searchInput.maxLength=200;form.append(labeled('جست‌وجو',searchInput));}parent.append(form);return {form,searchInput};}
function filterSubmit(form,load){const s=el('button','اعمال فیلتر','btn');form.append(s);form.onsubmit=e=>{e.preventDefault();load();};}
async function optionsFrom(input,path,label='title') {try{const r=await api(path,{signal:screen.signal}); for(const x of (Array.isArray(r)?r:r.result||[])){const o=el('option',x[label]);o.value=x.id;input.append(o);}}catch(e){if(e.name!=='AbortError'&&input.isConnected){input.title=e.message;}}}
function education(){const p=page('مرکز آموزش','مطالب منتشرشده دربارهٔ بیماری‌ها، عمل‌ها و مراقبت‌های پیش و پس از جراحی.');const {form,searchInput}=filters(p);
 const kind=select(kinds.slice(1).map((s,i)=>[i+1,s]),'همهٔ دسته‌ها'); const topic=select([],'همهٔ موضوع‌ها');form.append(labeled('دسته',kind),labeled('موضوع',topic)); optionsFrom(topic,'Education/topics?pageSize=50');
 const load=cards(p,'Education/articles',row=>{const a=card(row.title,row.summary,kinds[row.kind]);a.append(el('p',date(row.publishedAt,false),'meta'),link('خواندن مطلب ←',`#article/${encodeURIComponent(row.languageCode)}/${encodeURIComponent(row.slug)}`));return a;},{makeQuery:()=>Object.fromEntries(Object.entries({search:searchInput.value.trim(),kind:kind.value,topicId:topic.value}).filter(([,v])=>v))}); filterSubmit(form,load);
}
async function article(parts){const p=page('مطلب آموزشی','');p.append(link('بازگشت به آموزش','#education'));const out=el('div',null,'panel');p.append(out);out.append(notice('در حال دریافت مطلب…'));
 try{const data=await api(`Education/articles/${encodeURIComponent(decodeURIComponent(parts[0]))}/${encodeURIComponent(decodeURIComponent(parts[1]))}`,{signal:screen.signal});out.replaceChildren(el('h2',data.article.title),el('p',data.article.summary,'muted'));for(const b of data.blocks){if(b.heading)out.append(el('h3',b.heading));if(b.text)out.append(el('p',b.text,'text'));if(b.caption)out.append(el('p',b.caption,'meta'));if(b.videoTranscript){const d=el('details');d.append(el('summary','متن ویدیو'),el('p',b.videoTranscript,'text'));out.append(d);} else if(b.mediaId)out.append(el('p',b.altText||'نشانی فایل رسانه در API فعلی ارائه نشده است.','meta'));}if(data.sources.length){out.append(el('h3','منابع'));const ul=el('ul');for(const source of data.sources){const li=el('li');const url=safeUrl(source.url,true);li.append(url?link(source.title,url,'more'):el('span',source.title));if(source.publisher)li.append(el('span',` — ${source.publisher}`));ul.append(li);}out.append(ul);}}
 catch(e){if(e.name!=='AbortError')out.replaceChildren(notice('دریافت مطلب ممکن نشد: '+e.message,'error'));}
}
function appt(a,patientId){const n=card(a.clinicianName,`${date(a.startsAt)} تا ${date(a.endsAt)}`,statuses[a.status]);n.append(el('p',`نوبت ${num.format(a.id)} • ${modes[a.mode]||'—'}${patientId!=null?' • بیمار '+num.format(patientId):''}`,'meta'));return n;}
function prescription(p){const a=card(`نسخهٔ ${num.format(p.id)}`,date(p.issuedAt));for(const i of p.items||[]){const d=el('details');d.append(el('summary',[i.medicationName,i.strength].filter(Boolean).join(' — ')),el('p',[i.doseAmount!=null?num.format(i.doseAmount):null,i.doseUnit,i.route,i.frequency].filter(Boolean).join(' • ')),el('p',i.directions,'text'));if(i.startsOn||i.endsOn)d.append(el('p',`${date(i.startsOn,false)} تا ${date(i.endsOn,false)}`,'meta'));a.append(d);}return a;}
const f=(key,label,type='text',required=true,opts)=>({key,label,type,required,opts});
function field(spec){let input=spec.opts?select(spec.opts,'انتخاب کنید'):el(spec.type==='textarea'?'textarea':'input');if(!spec.opts&&spec.type!=='textarea')input.type=spec.type;input.required=spec.required;input.dataset.key=spec.key;if(spec.type==='number'){input.step=spec.key==='doseAmount'?'any':'1';input.min=spec.key==='doseAmount'?'0.000001':'1';}if(['date','datetime-local','number'].includes(spec.type)||['code','accountId','phoneNumber'].includes(spec.key))input.dir='ltr';const label=labeled(spec.label,input);if(spec.type==='textarea')label.className='wide';return [label,input];}
function formBlock(parent,title,fields,endpoint,{method='POST',items=false,onSuccess}={}){
 const d=el('details');const form=el('form'), grid=el('div',null,'fields'), response=el('div'); const controls=fields.map(s=>{const [l,i]=field(s);grid.append(l);return [s,i];});
 form.append(grid);const rowList=[];
 if(items){const wrapper=el('div',null,'spacer');const add=()=>{const group=el('fieldset',null,'fields panel');group.append(el('legend','قلم دارو'));const list=medFields.map(s=>{const [l,i]=field(s);group.append(l);return [s,i];});const remove=btn('حذف قلم',()=>{if(rowList.length>1){rowList.splice(rowList.indexOf(list),1);group.remove();}});group.append(remove);rowList.push(list);wrapper.append(group);};form.append(wrapper,btn('افزودن قلم دارو',add));add();}
 const submit=el('button',demo?'ثبت در پیش‌نمایش غیرفعال است':'ثبت','btn primary');submit.disabled=demo;form.append(submit,response);d.append(el('summary',title),form);parent.append(d);
 const value=(s,i)=>{const v=i.value.trim();if(!v) {if(s.required)throw new Error(`«${s.label}» را وارد کنید.`);return null;}if(s.type==='bool')return v==='true';if(s.type==='number'||s.type==='enum')return Number(v);if(s.type==='datetime-local')return new Date(v).toISOString();return v;};
 form.onsubmit=async e=>{e.preventDefault();if(demo)return;submit.disabled=true;response.replaceChildren(notice('در حال ارسال…'));const signal=screen.signal;
 try{const body=Object.fromEntries(controls.map(([s,i])=>[s.key,value(s,i)]));for(const k of Object.keys(body))if(k.startsWith('_'))delete body[k];if(items)body.items=rowList.map(row=>Object.fromEntries(row.map(([s,i])=>[s.key,value(s,i)])));
 const ids=Object.fromEntries(controls.filter(([s])=>s.key.startsWith('_')).map(([s,i])=>[s.key,value(s,i)]));const data=await api(endpoint(ids),{auth:true,method,body,signal});if(signal.aborted)return;
 const message=notice('عملیات انجام شد.','success');if(data?.id!=null)message.append(el('div',`شناسه: ${num.format(data.id)}`));if(data?.medicalRecordId!=null)message.append(el('div',`شناسهٔ بیمار: ${num.format(data.patientId)} | شناسهٔ پرونده: ${num.format(data.medicalRecordId)}`));if(data?.appointment)message.append(el('div',`شناسهٔ نوبت: ${num.format(data.appointment.id)}`));if(data?.code)message.append(el('div','کد را فقط از کانال محرمانه برای بیمار بفرستید.'),el('code',data.code,'code'),el('div',`اعتبار تا ${date(data.expiresAt)}`)); response.replaceChildren(message);form.reset();onSuccess?.();}
 catch(err){if(!signal.aborted)response.replaceChildren(notice(err.message,'error'));}finally{submit.disabled=false;}};
}
const id=(label)=>f('_id',label,'number');
const medFields=[f('medicationId','شناسهٔ دارو','number'),f('doseAmount','مقدار مصرف','number',false),f('doseUnit','واحد مصرف','text',false),f('route','روش مصرف','text',false),f('frequency','دفعات مصرف','text',false),f('startsOn','تاریخ شروع','date',false),f('endsOn','تاریخ پایان','date',false),f('directions','دستور مصرف','textarea')];
function protectedPage(title,description){const p=page(title,description);tokenPanel(p);return demo||token?p:null;}
function portal(parts){const p=protectedPage('پنل بیمار','فقط نوبت‌های خودتان و نسخه‌ها و دستورهای به‌اشتراک‌گذاشته‌شده را می‌بینید.');if(!p)return;
 const pages={appointments:['نوبت‌ها',appt],prescriptions:['نسخه‌ها',prescription],'care-instructions':['دستورهای مراقبت',r=>card(r.title,r.instructions,stages[r.stage])]};const tab=Object.hasOwn(pages,parts[0])?parts[0]:'appointments'; const nav=el('div',null,'toolbar');for(const [k,[label]] of Object.entries(pages)){const a=link(label,`#portal/${k}`,`btn${k===tab?' primary':''}`);if(k===tab)a.setAttribute('aria-current','page');nav.append(a);}p.append(nav);const load=cards(p,`PatientPortal/${tab}`,r=>pages[tab][1](r),{auth:true});formBlock(p,'اتصال حساب با کد دعوت',[f('code','کد دعوت')],()=> 'PatientPortal/account-invitation/redeem',{onSuccess:load});
}
function clinic(parts){const p=protectedPage('میز کار مطب','فقط کارکنان مجاز می‌توانند عملیات مربوط به نقش خود را انجام دهند. شناسه‌ها را از نتیجهٔ ثبت یا فهرست نوبت‌ها بردارید.');if(!p)return;
 const sections={schedule:'پذیرش و نوبت‌دهی',care:'ویزیت و مراقبت',admin:'مدیریت و اطلاعات پایه'};const tab=Object.hasOwn(sections,parts[0])?parts[0]:'schedule';const nav=el('div',null,'toolbar');for(const [k,label] of Object.entries(sections)){const a=link(label,`#clinic/${k}`,`btn${k===tab?' primary':''}`);if(k===tab)a.setAttribute('aria-current','page');nav.append(a);}p.append(nav);
 const add=(title,fields,path,opts)=>formBlock(p,title,fields,typeof path==='string'?()=>path:path,opts);
 if(tab==='schedule'){
 let refresh;
 add('پذیرش بیمار و ایجاد پرونده',[f('givenName','نام'),f('familyName','نام خانوادگی'),f('dateOfBirth','تاریخ تولد (میلادی)','date',false),f('phoneNumber','شماره تماس','tel',false)],'Clinic/patients');
 add('صدور کد اتصال حساب',[id('شناسهٔ بیمار'),f('accountId','شناسهٔ تأییدشدهٔ حساب (sub)')],x=>`Clinic/patients/${x._id}/account-invitation`);
 add('ثبت نوبت',[f('patientId','شناسهٔ بیمار','number'),f('clinicianId','شناسهٔ پزشک','number'),f('mode','نوع نوبت','enum',true,modes.slice(1).map((x,i)=>[i+1,x])),f('startsAt','شروع (میلادی، ساعت محلی)','datetime-local'),f('endsAt','پایان (میلادی، ساعت محلی)','datetime-local')],'Clinic/appointments',{onSuccess:()=>refresh()});
 add('لغو نوبت',[id('شناسهٔ نوبت'),f('reason','دلیل لغو','textarea')],x=>`Clinic/appointments/${x._id}/cancel`,{onSuccess:()=>refresh()});
 p.append(el('h2','فهرست نوبت‌ها'));const {form}=filters(p,{search:false});const n=el('input');n.type='number';n.min='1';const status=select(statuses.slice(1).map((x,i)=>[i+1,x]),'همه');form.append(labeled('شناسهٔ بیمار',n),labeled('وضعیت',status));refresh=cards(p,'Clinic/appointments',r=>appt(r.appointment,r.patientId),{auth:true,makeQuery:()=>({...n.value&&{patientId:n.value},...status.value&&{status:status.value}})});filterSubmit(form,refresh);
 }else if(tab==='care'){
 add('ثبت ویزیت',[id('شناسهٔ نوبت'),f('startedAt','شروع (میلادی، ساعت محلی)','datetime-local'),f('endedAt','پایان (میلادی، ساعت محلی)','datetime-local')],x=>`Clinic/appointments/${x._id}/encounters`);
 add('امضای یادداشت بالینی',[id('شناسهٔ ویزیت'),f('assessment','ارزیابی','textarea'),f('plan','برنامهٔ درمان','textarea',false),f('amendsNoteId','شناسهٔ یادداشت قبلی برای اصلاح','number',false)],x=>`Clinic/encounters/${x._id}/notes`);
 add('ثبت عمل',[id('شناسهٔ ویزیت'),f('procedureDefinitionId','شناسهٔ نوع عمل','number'),f('scheduledAt','زمان برنامه‌ریزی (میلادی)','datetime-local',false),f('performedAt','زمان انجام (میلادی)','datetime-local',false),f('facilityName','مرکز درمانی','text',false),f('operativeReport','گزارش عمل','textarea',false)],x=>`Clinic/encounters/${x._id}/surgeries`);
 add('صدور نسخه',[id('شناسهٔ ویزیت')],x=>`Clinic/encounters/${x._id}/prescriptions`,{items:true});
 add('صدور دستور مراقبت',[id('شناسهٔ عمل'),f('stage','مرحله','enum',true,stages.slice(1).map((x,i)=>[i+1,x])),f('title','عنوان'),f('instructions','متن دستور','textarea')],x=>`Clinic/surgeries/${x._id}/instructions`);
 for(const [path,label] of [['prescriptions','نسخه'],['instructions','دستور مراقبت']])add(`تنظیم اشتراک ${label} با بیمار`,[id(`شناسهٔ ${label}`),f('share','وضعیت اشتراک','bool',true,[['true','اشتراک با بیمار'],['false','توقف اشتراک']])],x=>`Clinic/${path}/${x._id}/patient-sharing`,{method:'PUT'});
 }else{
 add('ثبت پزشک',[f('displayName','نام پزشک'),f('registrationNumber','شمارهٔ نظام پزشکی','text',false),f('specialty','تخصص','text',false),f('accountId','شناسهٔ حساب پزشک (sub)')],'Clinic/clinicians');
 for(const [path,label] of [['conditions','بیماری'],['procedures','نوع عمل']])add(`ثبت ${label}`,[f('name','نام'),f('terminologySystem','سامانهٔ کدگذاری','text',false),f('terminologyCode','کد مرجع','text',false)],`Clinic/reference/${path}`);
 add('ثبت دارو',[f('genericName','نام ژنریک'),f('brandName','نام تجاری','text',false),f('dosageForm','شکل دارویی','text',false),f('strength','قدرت دارو','text',false)],'Clinic/reference/medications');
 }
}
function productCard(r,detail=false){const a=card(r.title,detail?(r.description||r.summary):r.summary,r.productType); const url=safeUrl(r.pictureUrl);if(url&&r.pictureUrl){const img=el('img',null,'product-img'); img.src=url;img.alt=r.title;img.loading='lazy';img.onerror=()=>img.remove();a.prepend(img);}if(r.productBrand)a.append(el('p',r.productBrand,'meta'));if(r.price!=null)a.append(el('p',`قیمت ثبت‌شده: ${num.format(r.price)}`));if(!detail)a.append(link('جزئیات کالا',`#products/${encodeURIComponent(r.id)}`));return a;}
async function products(parts){const p=page('کاتالوگ محصولات','مشاهده و جست‌وجوی محصولات موجود در کاتالوگ.');if(parts[0]){p.append(link('بازگشت به کاتالوگ','#products'));const out=notice('در حال دریافت کالا…');p.append(out);try{const r=await api(`Products/${encodeURIComponent(parts[0])}`,{signal:screen.signal});out.replaceWith(productCard(r,true));}catch(e){if(e.name!=='AbortError')out.replaceWith(notice(e.message,'error'));}return;}
 const {form,searchInput}=filters(p);const type=select([],'همه'),brand=select([],'همه');form.append(labeled('نوع کالا',type),labeled('برند',brand));optionsFrom(type,'ProductType');optionsFrom(brand,'ProductBrand');const load=cards(p,'Products',r=>productCard(r),{makeQuery:()=>Object.fromEntries(Object.entries({search:searchInput.value.trim(),typeId:type.value,brandId:brand.value}).filter(([,v])=>v))});filterSubmit(form,load);
}
const sampleDate='2026-11-30T09:00:00Z';
const articles=[{id:1,slug:'prepare',languageCode:'fa',kind:4,title:'برای جلسهٔ پیش از عمل چه آماده کنیم؟',summary:'نمونهٔ نمایشی برای مرور ساختار یک مطلب آموزشی و فهرست سؤال‌های قابل طرح با پزشک.',publishedAt:sampleDate},{id:2,slug:'followup',languageCode:'fa',kind:5,title:'برنامهٔ پیگیری پس از عمل',summary:'نمونهٔ نمایشی برای آشنایی با بخش آموزش. دستورهای مخصوص خود را از تیم درمان بگیرید.',publishedAt:sampleDate},{id:3,slug:'visit',languageCode:'fa',kind:1,title:'در اولین جلسهٔ مشاوره چه می‌گذرد؟',summary:'یک کارت نمونه برای معرفی جلسهٔ مشاوره.',publishedAt:sampleDate}];
const sampleAppointment={id:12,clinicianId:1,clinicianName:'پزشک نمونه',mode:1,startsAt:sampleDate,endsAt:'2026-11-30T09:30:00Z',status:2};
const sampleProduct={id:1,title:'محصول نمونه',productType:'تجهیزات نمونه',productBrand:'برند نمونه',price:150000,summary:'صرفاً برای پیش‌نمایش کاتالوگ.'};
function samples(path){const [route,raw]=path.split('?'), q=new URLSearchParams(raw);const wrap=all=>{const page=Number(q.get('pageIndex')||1),size=Number(q.get('pageSize')||12);const rows=all.filter(r=>!q.get('search')||`${r.title||''} ${r.summary||''}`.includes(q.get('search')));return {count:rows.length,result:rows.slice((page-1)*size,page*size)};};
 if(route==='Education/topics')return wrap([{id:1,title:'مراقبت جراحی'}]);
 if(route==='Education/articles')return wrap(articles.filter(a=>!q.get('kind')||a.kind===Number(q.get('kind'))));
 if(route.startsWith('Education/articles/')){const article=articles.find(a=>a.slug===route.split('/').at(-1));if(!article)throw new Error('مطلب نمونه پیدا نشد.');return {article,blocks:[{heading:'یادداشت نمونه',text:'این صفحه فقط برای نمایش چیدمان مطلب است و توصیهٔ درمانی نیست.'}],sources:[]};}
 if(route==='Clinic/appointments')return wrap(Number(q.get('patientId')||8)===8&&Number(q.get('status')||2)===2?[{patientId:8,appointment:sampleAppointment}]:[]);
 if(route==='PatientPortal/appointments')return wrap([sampleAppointment]);
 if(route==='PatientPortal/care-instructions')return wrap([{id:1,title:'دستور نمونه برای نمایش رابط',instructions:'این متن آزمایشی است و دستور درمانی نیست.',stage:2,issuedAt:sampleDate}]);
 if(route==='PatientPortal/prescriptions')return wrap([{id:1,issuedAt:sampleDate,items:[{medicationName:'نام داروی نمونه',directions:'این نسخه واقعی نیست.'}]}]);
 if(route==='ProductType'||route==='ProductBrand')return [{id:1,title:'نمونه'}];if(route==='Products')return wrap([sampleProduct]);if(route.startsWith('Products/'))return sampleProduct;return wrap([]);
}
function render(){screen.abort();screen=new AbortController();root.replaceChildren();const [route,...parts]=location.hash.slice(1).split('/');const selected=route==='article'?'education':route||'home';document.querySelectorAll('header nav a').forEach(a=>{if(a.hash===`#${selected}`)a.setAttribute('aria-current','page');else a.removeAttribute('aria-current');});switch(route){case 'education':education();break;case 'article':article(parts);break;case 'portal':portal(parts);break;case 'clinic':clinic(parts);break;case 'products':products(parts);break;default:root.append(document.querySelector('#home').content.cloneNode(true));}}
window.addEventListener('hashchange',()=>{if(location.hash==='#main')return;render();window.scrollTo(0,0);root.querySelector('h1')?.focus({preventScroll:true});});
render();
