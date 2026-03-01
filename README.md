# Etkinlik Biletleme Konsol Uygulaması

Basit bir konsol uygulaması olarak etkinlik biletleme simülasyonu. Uygulama; etkinlik listesi, kategori başına maksimum bilet limiti, dinamik fiyatlama, erken alım indirimi ve iade işlemlerini gösterir.

Özellikler
- Etkinlik kategorileri: Konser, Spor, Tiyatro, Konferans
- Kapasite ve kategori bazlı bilet limiti kontrolleri
- Doluluk oranına göre fiyat artışı
- Etkinlik tarihinden en az 14 gün önce alımlarda %10 erken alım indirimi
- İptal/iade politikası: 72+ saat tam iade, 24-72 saat arası yarı iade
- Aylık kategori bazında raporlama

Gereksinimler
- .NET 8 SDK
- C# 12

Notlar
- Kullanıcı girdileri `int.Parse` ve `DateTime.Parse` ile alınıyor; gerçek uygulamada `TryParse` ve hata yakalama ekleyin.
- README içeriğini ihtiyaçlarınıza göre düzenleyebilirsiniz.
