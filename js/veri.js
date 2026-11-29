/* ================= VERİ (seed) ================= */
function isGunu(){const d=new Date();while(d.getDay()===0||d.getDay()===6)d.setDate(d.getDate()+1);return isoTarih(d)}
function seed(){
  const g=isGunu();
  const s={
    hastalar:[
      {id:1,ad:'Ayşe Yılmaz',tc:'11111111110',tel:'0532 111 22 33',sgk:true,user:'ayse',pass:'1234'},
      {id:2,ad:'Mehmet Demir',tc:'22222222220',tel:'0533 444 55 66',sgk:false,user:'mehmet',pass:'1234'},
      {id:3,ad:'Zeynep Kara',tc:'33333333330',tel:'0534 777 88 99',sgk:true,user:'zeynep',pass:'1234'}],
    doktorlar:[
      {id:1,ad:'Dr. Ali Kaya',brans:'Dahiliye',sicil:'D-1001',mesai:{bas:480,bit:1020},gunler:[1,2,3,4,5],user:'alikaya',pass:'1234'},
      {id:2,ad:'Dr. Elif Şahin',brans:'Kardiyoloji',sicil:'D-1002',mesai:{bas:540,bit:1080},gunler:[1,2,3,4,5,6],user:'elif',pass:'1234'},
      {id:3,ad:'Dr. Murat Öz',brans:'Ortopedi',sicil:'D-1003',mesai:{bas:510,bit:990},gunler:[1,3,5],user:'murat',pass:'1234'}],
    yoneticiler:[{id:1,ad:'Klinik Yöneticisi',user:'admin',pass:'admin'}],
    ilaclar:[
      {id:1,ad:'Parol 500 mg',fiyat:45.5,stok:120},{id:2,ad:'Augmentin 1000 mg',fiyat:189.9,stok:12},
      {id:3,ad:'Nexium 40 mg',fiyat:142.75,stok:40},{id:4,ad:'Coraspin 100 mg',fiyat:38,stok:11},
      {id:5,ad:'Majezik 100 mg',fiyat:76.4,stok:60}],
    randevular:[],receteler:[],tahliller:[],uyarilar:[],nobetler:[{id:1,doktorId:2,tarih:g},{id:2,doktorId:1,tarih:g}]
  };
  // Dr. Ali Kaya için 19 randevu: limit kuralı test edilebilsin (1 boş yer kalır)
  for(let i=0;i<19;i++){const b=480+i*20;s.randevular.push({id:100+i,hastaId:(i%3)+1,doktorId:1,tarih:g,bas:b,bit:b+20,durum:'Onaylı'})}
  s.randevular.push({id:200,hastaId:1,doktorId:2,tarih:g,bas:600,bit:630,durum:'Onaylı'});
  s.receteler.push({id:300,hastaId:1,doktorId:1,tarih:g,sgk:true,kalemler:[{ilacId:1,ad:'Parol 500 mg',fiyat:45.5,adet:2,doz:'Günde 3x1'}],toplam:receteTutar(45.5,2,true)});
  s.tahliller.push({id:400,hastaId:1,doktorId:1,tur:'Tam Kan Sayımı (Hemogram)',tarih:g,durum:'Onaylandı',sonuc:'Değerler referans aralığında.'},
                   {id:401,hastaId:2,doktorId:2,tur:'Lipid Profili',tarih:g,durum:'Bekliyor',sonuc:''});
  return s;
}
const K='klinik-rrs-v1';
let S;try{S=JSON.parse(localStorage.getItem(K))}catch(e){}
if(!S||!S.hastalar)S=seed();
sayac=Math.max(1000,...['randevular','receteler','tahliller','uyarilar','nobetler'].flatMap(k=>S[k].map(x=>x.id)));
const kaydet=()=>{try{localStorage.setItem(K,JSON.stringify(S))}catch(e){}};

const hasta=id=>S.hastalar.find(h=>h.id===id);
const doktor=id=>S.doktorlar.find(d=>d.id===id);
const ilac=id=>S.ilaclar.find(i=>i.id===id);
