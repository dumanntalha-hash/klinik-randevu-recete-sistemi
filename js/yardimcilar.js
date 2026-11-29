/* ================= YARDIMCILAR ================= */
const pad=n=>String(n).padStart(2,'0');
const saat=m=>pad(Math.floor(m/60))+':'+pad(m%60);
const dk=s=>{const[h,m]=s.split(':').map(Number);return h*60+m};
const yuvarla=x=>Math.round(x*100)/100;
const tl=x=>x.toLocaleString('tr-TR',{minimumFractionDigits:2,maximumFractionDigits:2})+' ₺';
const esc=v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const isoTarih=d=>d.getFullYear()+'-'+pad(d.getMonth()+1)+'-'+pad(d.getDate());
const trTarih=s=>{const[y,m,d]=s.split('-');return `${d}.${m}.${y}`};
const GUNLER=['Pazar','Pazartesi','Salı','Çarşamba','Perşembe','Cuma','Cumartesi'];
let sayac=1000;const yeniId=()=>++sayac;
const $=id=>document.getElementById(id);
function toast(t,ok){$('toast').innerHTML=`<div class="msg ${ok?'o':'e'}">${esc(t)}</div>`;clearTimeout(toast.t);toast.t=setTimeout(()=>$('toast').innerHTML='',4200)}

// Mobilde tablo hücrelerine sütun başlığı etiketi ekler
new MutationObserver(()=>{for(const c of document.querySelectorAll('.stack td:not([data-l])')){let i=0,p=c;while(p=p.previousElementSibling)i+=p.colSpan;c.dataset.l=c.closest('table').rows[0].cells[i]?.textContent||''}}).observe(document,{childList:true,subtree:true});
