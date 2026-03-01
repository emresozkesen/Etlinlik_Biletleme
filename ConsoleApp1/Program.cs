using System;
using System.Collections.Generic;
using System.Linq;

public class Etkinlik
{
    public string etkinliks { get; set; }
    public string etkinlikadı { get; set; }
    public DateTime tarih { get; set; }
    public DateTime saat { get; set; }
    public int kapasite { get; set; }
    public int fiyat { get; set; }
    public int ekGelir { get; set; } = 0;
    public int satilanBilet { get; set; } = 0;
    public int iadeSayisi { get; set; } = 0;
    public int iadeTutari { get; set; } = 0;
}

public class Program
{
    public static void Main()
    {
        List<Etkinlik> etkinlikler = new List<Etkinlik>()
        {
            new Etkinlik { etkinliks = "Konser",    etkinlikadı = "Rock Fest",        tarih = new DateTime(2025,10,25), saat = new DateTime(2025,10,25,20,0,0),  kapasite = 10, fiyat = 150 },
            new Etkinlik { etkinliks = "Konferans", etkinlikadı = "Teknoloji 2025",   tarih = new DateTime(2025,12,10), saat = new DateTime(2025,12,10,9,0,0),   kapasite = 20, fiyat = 200 },
            new Etkinlik { etkinliks = "Tiyatro",   etkinlikadı = "Hamlet",           tarih = new DateTime(2025,11,5),  saat = new DateTime(2025,11,5,19,30,0),  kapasite = 30, fiyat = 100 },
            new Etkinlik { etkinliks = "Spor",      etkinlikadı = "Futbol Maçı",     tarih = new DateTime(2025,10,30), saat = new DateTime(2025,10,30,18,0,0),   kapasite = 40 , fiyat = 250 }
        };

        Dictionary<string, int> kategoriLimit = new Dictionary<string, int>()
        {
            {"Konser", 3},
            {"Spor", 3},
            {"Tiyatro", 2},
            {"Konferans", 2}
        };

        Console.WriteLine("Mevcut etkinlikler:");
        foreach (var e in etkinlikler)
            Console.WriteLine($"- {e.etkinliks}: {e.etkinlikadı} ({e.tarih.ToShortDateString()})");

        Console.WriteLine("\nHangi etkinliğe gitmek istersiniz?");
        string secim = Console.ReadLine();

        Etkinlik seciliEtkinlik = etkinlikler.Find(e => e.etkinliks.Equals(secim, StringComparison.OrdinalIgnoreCase));
        if (seciliEtkinlik == null)
        {
            Console.WriteLine("Böyle bir etkinlik bulunamadı.");
            return;
        }

        int maxBilet = 8;
        int kategoriMax = kategoriLimit[seciliEtkinlik.etkinliks];

        Console.WriteLine($"Bu kategori için en fazla {kategoriMax} bilet alabilirsiniz.");
        Console.WriteLine("Kaç tane bilet alacaksınız?");
        int biletsayisi = int.Parse(Console.ReadLine());

        if (biletsayisi > maxBilet)
        {
            Console.WriteLine("Toplam bilet limiti aşıldı! İşlem iptal edildi.");
            biletsayisi = 0;
        }
        else if (biletsayisi > kategoriMax)
        {
            Console.WriteLine("Kategori limiti aşıldı! İşlem iptal edildi.");
            biletsayisi = 0;
        }

        if (biletsayisi == 0)
        {
            Console.WriteLine("Bilet alımı gerçekleşmedi.");
        }
        else
        {
            
            int doluluk = seciliEtkinlik.satilanBilet + biletsayisi;
            int orjinalFiyat = seciliEtkinlik.fiyat;

            if (doluluk >= seciliEtkinlik.kapasite * 0.5 && doluluk < seciliEtkinlik.kapasite * 0.8)
                seciliEtkinlik.fiyat = (int)Math.Round(seciliEtkinlik.fiyat * 1.10);
            else if (doluluk >= seciliEtkinlik.kapasite * 0.8)
                seciliEtkinlik.fiyat = (int)Math.Round(seciliEtkinlik.fiyat * 1.15);

            seciliEtkinlik.ekGelir += seciliEtkinlik.fiyat - orjinalFiyat;

            Console.WriteLine("Hangi tarihte bilet alıyorsunuz:");
            DateTime almatarihi = DateTime.Parse(Console.ReadLine());

            
            bool erkenIndirimUygulandi = false;
            if (almatarihi <= seciliEtkinlik.tarih.AddDays(-14))
            {
                seciliEtkinlik.fiyat = (int)Math.Round(seciliEtkinlik.fiyat * 0.9);
                erkenIndirimUygulandi = true;
            }

            seciliEtkinlik.satilanBilet += biletsayisi;

            Console.WriteLine("Bileti iptal etmek ister misiniz ? (evet/hayır)");
            string iade = Console.ReadLine();

            if (iade.ToLower() == "evet")
            {
                Console.WriteLine("İptal tarihi ve saati giriniz (örn: 2025-10-20 14:30):");
                DateTime iadeTarihi = DateTime.Parse(Console.ReadLine());
                TimeSpan kalanSure = seciliEtkinlik.saat - iadeTarihi;

                int iadeTutar = 0;
                if (kalanSure.TotalHours > 72)
                    iadeTutar = seciliEtkinlik.fiyat * biletsayisi;
                else if (kalanSure.TotalHours >= 24)
                    iadeTutar = (seciliEtkinlik.fiyat * biletsayisi) / 2;

                if (iadeTutar > 0)
                {
                    seciliEtkinlik.iadeSayisi += 1;
                    seciliEtkinlik.iadeTutari += iadeTutar;
                    Console.WriteLine($"İade Tutarı: {iadeTutar} TL");
                }
                else
                {
                    Console.WriteLine("İade yapılmadı.");
                }
            }
        }

        
        Console.WriteLine("\n----- AYLIK RAPOR -----");
        foreach (var kategori in etkinlikler.GroupBy(e => e.etkinliks))
        {
            int toplamBilet = kategori.Sum(e => e.satilanBilet);
            int toplamGelir = kategori.Sum(e => e.satilanBilet * e.fiyat);
            int toplamEkGelir = kategori.Sum(e => e.ekGelir);
            int toplamIade = kategori.Sum(e => e.iadeTutari);

            Console.WriteLine($"Kategori: {kategori.Key} | Satılan Bilet: {toplamBilet} | Gelir: {toplamGelir} TL | Ek Gelir: {toplamEkGelir} TL | Toplam İade: {toplamIade} TL");
        }
       ;
    }
}




















