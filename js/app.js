let oturum=null;try{oturum=JSON.parse(sessionStorage.getItem(K+'-o'))}catch(e){}
let sekme=null;
const ui={doktorId:1,tarih:isGunu(),bas:'',bit:'',sure:20,kalemler:[],rHasta:1};
const VIEWS={};

/* ================= GİRİŞ KAPISI & KİMLİK DOĞRULAMA ================= */
function girisEkrani(err){
  $('app').innerHTML=`<div class="login"><h2>Klinik Randevu ve Reçete Sistemi</h2><p class="sub">Hasta ve personel girişi</p>
  <form class="card" id="fGiris"><label for="rol">Rol</label><select id="rol"><option value="hasta">Hasta</option><option value="doktor">Doktor</option><option value="yonetici">Yönetici</option></select>
  <div style="height:10px"></div><label for="kad">Kullanıcı adı</label><input id="kad" autocomplete="username">
  <div style="height:10px"></div><label for="sif">Şifre</label><input id="sif" type="password" autocomplete="current-password">
  ${err?`<div class="msg e">${esc(err)}</div>`:''}<div style="height:14px"></div><button class="btn" style="width:100%">Giriş yap</button></form>
  <div class="card"><b>Deneme hesapları</b><table class="demo"><tr><td>Hasta (SGK var)</td><td>ayse / 1234</td></tr><tr><td>Hasta (SGK yok)</td><td>mehmet / 1234</td></tr>
  <tr><td>Doktor</td><td>alikaya / 1234</td></tr><tr><td>Doktor</td><td>elif / 1234</td></tr><tr><td>Yönetici</td><td>admin / admin</td></tr></table></div></div>`;
  $('fGiris').onsubmit=e=>{e.preventDefault();
    const rol=$('rol').value,u=$('kad').value.trim(),p=$('sif').value;
    const liste={hasta:S.hastalar,doktor:S.doktorlar,yonetici:S.yoneticiler}[rol];
    const k=liste.find(x=>x.user===u&&x.pass===p);
    if(!k)return girisEkrani('Kullanıcı adı, şifre veya rol hatalı.');
    oturum={rol,id:k.id};try{sessionStorage.setItem(K+'-o',JSON.stringify(oturum))}catch(e){}
    Object.assign(ui,{doktorId:1,tarih:isGunu(),bas:'',bit:'',kalemler:[],rHasta:1});sekme=null;ciz()};
}
const SEKMELER={
  hasta:[['doktorlar','Doktor Listesi'],['randevu','Randevu Al'],['randevularim','Randevularım'],['receteler','Reçetelerim'],['tahliller','Tahlillerim']],
  doktor:[['doktorlar','Doktor Listesi'],['randevularim','Randevularım'],['receteyaz','Reçete Yaz'],['receteler','Reçeteler'],['tahliller','Tahliller'],['mesai','Mesai & Nöbet']],
  yonetici:[['doktorlar','Doktor Listesi'],['randevularim','Tüm Randevular'],['randevu','Randevu Oluştur'],['stok','İlaç Stok'],['uyarilar','Uyarılar'],['mesai','Mesai & Nöbet'],['hastalar','Hastalar'],['testler','Kural Testleri']]
};
function ciz(){
  if(!oturum)return girisEkrani();
  const k=oturum.rol==='hasta'?hasta(oturum.id):oturum.rol==='doktor'?doktor(oturum.id):S.yoneticiler[0];
  const sk=SEKMELER[oturum.rol].filter(([id])=>VIEWS[id]);if(!sekme||!VIEWS[sekme])sekme=sk[0]?.[0];
  const ok=S.uyarilar.filter(u=>!u.okundu).length;
  $('app').innerHTML=`<header><h1>Klinik Randevu ve Reçete Sistemi</h1><div class="u"><span>${esc(k.ad)} · ${{hasta:'Hasta',doktor:'Doktor',yonetici:'Yönetici'}[oturum.rol]}</span><button class="btn s" id="cikis">Çıkış</button></div></header>
  <nav>${sk.map(([id,ad])=>`<button data-s="${id}" class="${id===sekme?'on':''}">${ad}${id==='uyarilar'&&ok?`<span class="badge">${ok}</span>`:''}</button>`).join('')}</nav><main id="ic"></main>`;
  $('cikis').onclick=()=>{oturum=null;try{sessionStorage.removeItem(K+'-o')}catch(e){}ciz()};
  document.querySelectorAll('nav button').forEach(b=>b.onclick=()=>{sekme=b.dataset.s;ciz()});
  if(!sekme){$('ic').innerHTML='<h2>Hoş geldiniz</h2><p class="sub">Modüller yükleniyor.</p>';return}
  VIEWS[sekme]();
}

window.addEventListener('DOMContentLoaded',ciz);
