/* ================= DOKTOR LİSTESİ ================= */
function vDoktorlar(){
  const t=isGunu();const bugun=isoTarih(new Date());
  $('ic').innerHTML=`<h2>Doktor Listesi</h2><p class="sub">Uzmanlık alanı ve ${trTarih(t)} tarihli müsaitlik durumu</p>
  <div class="row" style="margin-bottom:14px"><div style="flex:1 1 220px"><label for="fb">Branş</label><select id="fb"><option value="">Tümü</option>${[...new Set(S.doktorlar.map(d=>d.brans))].map(b=>`<option>${esc(b)}</option>`).join('')}</select></div></div>
  <div class="grid" id="dl"></div>`;
  const ciz2=()=>{const b=$('fb').value;
    $('dl').innerHTML=S.doktorlar.filter(d=>!b||d.brans===b).map(d=>{
      const n=gunlukSayi(S.randevular,d.id,t),calis=d.gunler.includes(new Date(t+'T12:00').getDay()),dolu=n>=KURAL.GUNLUK_LIMIT;
      const nob=S.nobetler.some(x=>x.doktorId===d.id&&x.tarih===t);
      return `<div class="card" style="margin:0"><b>${esc(d.ad)}</b><div class="sub" style="margin:0">${esc(d.brans)} · Sicil ${esc(d.sicil)}</div>
      <div style="margin:8px 0">${!calis?'<span class="tag t-m">Çalışmıyor</span>':dolu?'<span class="tag t-w">Slotlar kapalı</span>':'<span class="tag t-ok">Müsait</span>'} ${nob?'<span class="tag t-a">Nöbetçi</span>':''}</div>
      <div style="font-size:14px">Mesai ${saat(d.mesai.bas)}–${saat(d.mesai.bit)} · ${d.gunler.map(g=>GUNLER[g].slice(0,3)).join(', ')}</div>
      <div style="font-size:14px;margin-top:6px">Günlük doluluk: <b>${n}/${KURAL.GUNLUK_LIMIT}</b></div><div class="meter ${dolu?'full':''}"><i style="width:${n/KURAL.GUNLUK_LIMIT*100}%"></i></div></div>`}).join('')};
  $('fb').onchange=ciz2;ciz2();
}
VIEWS.doktorlar=vDoktorlar;
