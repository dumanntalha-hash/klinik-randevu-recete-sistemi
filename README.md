# Klinik Randevu ve Reçete Sistemi

Klinik içi randevu yönetimi, hekim mesai/nöbet takibi, reçete fiyatlandırması ve ilaç stok operasyonlarını yöneten web uygulaması.

## Çalıştırma

Kurulum gerektirmez; `index.html` dosyasını tarayıcıda açın.

## Geliştirme Durumu

- [x] Proje iskeleti ve arayüz stilleri
- [x] İş kuralları (`js/is-mantigi.js`): SGK indirimi, randevu çakışması, günlük limit, kritik stok
- [x] Veri modeli ve örnek veriler (`js/veri.js`)
- [x] Giriş ekranı ve rol bazlı yetkilendirme (`js/app.js`)
- [ ] Doktor listesi (`js/views/doktorlar.js`)
- [ ] Randevu alma (`js/views/randevu.js`)
- [ ] Randevu takibi (`js/views/randevular.js`)
- [ ] Reçete yazma ve görüntüleme (`js/views/recete.js`)
- [ ] Tahlil talep ve sonuçları (`js/views/tahlil.js`)
- [ ] Mesai ve nöbet takvimi (`js/views/mesai.js`)
- [ ] İlaç stok, kritik stok uyarıları ve hasta yönetimi (`js/views/stok.js, js/views/hastalar.js`)
- [ ] Kural testleri ve dokümantasyon

## Deneme Hesapları

| Rol | Kullanıcı | Şifre |
|---|---|---|
| Hasta | ayse | 1234 |
| Doktor | alikaya | 1234 |
| Yönetici | admin | admin |
