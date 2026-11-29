/* ================= İŞ KURALLARI (backend mantığı) ================= */
const KURAL={GUNLUK_LIMIT:20,STOK_ESIK:10,SGK_ODEME_ORANI:0.20};

// 4.1 SGK indirimi
function receteTutar(fiyat,adet,sgk){const t=fiyat*adet;return yuvarla(sgk?t*KURAL.SGK_ODEME_ORANI:t)}
// 4.2 Zaman aralığı kesişimi (interval overlap)
function cakisiyor(aBas,aBit,bBas,bBit){return aBas<bBit&&bBas<aBit}
// 4.3 Günlük limit
function gunlukSayi(randevular,doktorId,tarih){return randevular.filter(r=>r.doktorId===doktorId&&r.tarih===tarih&&r.durum==='Onaylı').length}
function randevuKontrol(doktor,randevular,tarih,bas,bit){
  if(!(bit>bas))return 'Bitiş saati başlangıçtan sonra olmalıdır.';
  const gun=new Date(tarih+'T12:00').getDay();
  if(!doktor.gunler.includes(gun))return 'Hekim seçilen gün çalışmamaktadır.';
  if(bas<doktor.mesai.bas||bit>doktor.mesai.bit)return `Saat aralığı hekimin mesaisi (${saat(doktor.mesai.bas)}–${saat(doktor.mesai.bit)}) dışında.`;
  if(gunlukSayi(randevular,doktor.id,tarih)>=KURAL.GUNLUK_LIMIT)return `Günlük hasta limiti (${KURAL.GUNLUK_LIMIT}) dolmuştur. Hekimin bu güne ait slotları kapatılmıştır.`;
  const c=randevular.find(r=>r.doktorId===doktor.id&&r.tarih===tarih&&r.durum==='Onaylı'&&cakisiyor(bas,bit,r.bas,r.bit));
  if(c)return `Çakışma: hekimin ${saat(c.bas)}–${saat(c.bit)} arasında aktif randevusu var.`;
  return null;
}
// 4.4 Kritik stok
function stokKontrol(ilac){
  if(ilac.stok<KURAL.STOK_ESIK){
    S.uyarilar.unshift({id:yeniId(),zaman:new Date().toLocaleString('tr-TR'),ilacId:ilac.id,
      mesaj:`KRİTİK STOK: ${ilac.ad} stoğu ${ilac.stok} adede düştü (eşik: ${KURAL.STOK_ESIK}).`,okundu:false});
    return true}
  return false;
}
