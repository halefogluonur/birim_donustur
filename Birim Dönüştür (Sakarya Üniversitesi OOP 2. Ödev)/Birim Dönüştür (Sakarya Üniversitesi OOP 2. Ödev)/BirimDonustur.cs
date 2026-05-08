/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2025-2026 BAHAR DÖNEMİ
**
**				ÖDEV NUMARASI..........: Ödev II
**				ÖĞRENCİ ADI............: Onur Halefoğlu
**				ÖĞRENCİ NUMARASI.......: B251210073
**				DERSİN ALINDIĞI GRUP...: B
****************************************************************************/

using System;


namespace OlcuBirimleriDonusturucu
{
    public static class BirimDonustur // Tüm dönüşüm işlemlerini içeren statik sınıf
    {
        
        public static double UzunlukDonustur(double deger, string kaynak, string hedef) // Uzunluk birimleri arasında dönüşüm yapan metot
        {
            double metre = 0;
            switch (kaynak) // Kaynak birime göre metre cinsine dönüştürme
            {
                case "Milimetre": metre = deger / 1000; break;
                case "Santimetre": metre = deger / 100; break;
                case "Metre": metre = deger; break;
                case "Kilometre": metre = deger * 1000; break;
            }
            switch (hedef) // Hedef birime göre metre cinsinden sonucu dönüştürme
            {
                case "Milimetre": return metre * 1000;
                case "Santimetre": return metre * 100;
                case "Metre": return metre;
                case "Kilometre": return metre / 1000;
                default: return 0; // Geçersiz hedef birimi durumunda 0 döndür
            }
        }

        public static double KutleDonustur(double deger, string kaynak, string hedef) //Kütle birimleri arasında dönüşüm yapan metot
        {
            double gram = 0;
            switch (kaynak) // Kaynak birime göre gram cinsine dönüştürme
            {
                case "Miligram": gram = deger / 1000; break;
                case "Gram": gram = deger; break;
                case "Kilogram": gram = deger * 1000; break;
                case "Ton": gram = deger * 1000000; break;
            }
            switch (hedef) // Hedef birime göre gram cinsinden sonucu dönüştürme
            {
                case "Miligram": return gram * 1000;
                case "Gram": return gram;
                case "Kilogram": return gram / 1000;
                case "Ton": return gram / 1000000;
                default: return 0;
            }
        }
 
        public static double ZamanDonustur(double deger, string kaynak, string hedef) // Zaman birimleri arasında dönüşüm yapan metot
        {
            double saniye = 0;
            switch (kaynak) // Kaynak birime göre saniye cinsine dönüştürme
            {
                case "Saniye": saniye = deger; break;
                case "Dakika": saniye = deger * 60; break;
                case "Saat": saniye = deger * 3600; break;
                case "Gün": saniye = deger * 86400; break;
                case "Hafta": saniye = deger * 604800; break;
                case "Ay": saniye = deger * 2629800; break;
                case "Yıl": saniye = deger * 31557600; break;
            }
            switch (hedef) // Hedef birime göre saniye cinsinden sonucu dönüştürme
            {
                case "Saniye": return saniye;
                case "Dakika": return saniye / 60;
                case "Saat": return saniye / 3600;
                case "Gün": return saniye / 86400;
                case "Hafta": return saniye / 604800;
                case "Ay": return saniye / 2629800;
                case "Yıl": return saniye / 31557600;
                default: return 0;
            }
        }
        
        public static double HizDonustur(double deger, string kaynak, string hedef) // Hız birimleri arasında dönüşüm yapan metot
        {
            double metreSaniye = 0;

            
            switch (kaynak) // Kaynak birime göre metre/saniye cinsine dönüştürme
            {
                case "Metre/Saniye": metreSaniye = deger; break;
                
                case "Kilometre/Saat": metreSaniye = deger / 3.6; break;
                
                case "Mil/Saat": metreSaniye = deger * 0.44704; break;
            }

            
            switch (hedef) // Hedef birime göre metre/saniye cinsinden sonucu dönüştürme
            {
                case "Metre/Saniye": return metreSaniye;
                case "Kilometre/Saat": return metreSaniye * 3.6;
                case "Mil/Saat": return metreSaniye / 0.44704;
                default: return 0;
            }
        }
        
        public static double HacimDonustur(double deger, string kaynak, string hedef) // Hacim birimleri arasında dönüşüm yapan metot
        {
            double litre = 0;

            
            switch (kaynak) // Kaynak birime göre litre cinsine dönüştürme
            {
                case "Mililitre": litre = deger / 1000; break;
                case "Litre": litre = deger; break;
                case "Metreküp": litre = deger * 1000; break;
            }

            
            switch (hedef) // Hedef birime göre litre cinsinden sonucu dönüştürme
            {
                case "Mililitre": return litre * 1000;
                case "Litre": return litre;
                case "Metreküp": return litre / 1000;
                default: return 0;
            }
        }
        
        public static double ElektrikDonustur(double deger, string kaynak, string hedef) // Elektrik birimleri arasında dönüşüm yapan metot
        {
            double watt = 0;

            
            switch (kaynak) // Kaynak birime göre watt cinsine dönüştürme
            {
                case "Watt": watt = deger; break;
                case "Kilowatt": watt = deger * 1000; break;
                case "Megawatt": watt = deger * 1000000; break;
            }

            
            switch (hedef) // Hedef birime göre watt cinsinden sonucu dönüştürme
            {
                case "Watt": return watt;
                case "Kilowatt": return watt / 1000;
                case "Megawatt": return watt / 1000000;
                default: return 0;
            }
        }
        
        public static double SicaklikDonustur(double deger, string kaynak, string hedef) // Sıcaklık birimleri arasında dönüşüm yapan metot
        {
            double celsius = 0;
            if (kaynak == "Derece (Celsius)") celsius = deger; // Kaynak Celsius ise direkt olarak celsius değişkenine atama
            else if (kaynak == "Fahrenheit") celsius = (deger - 32) * 5 / 9; // Kaynak Fahrenheit ise Celsius'a dönüştürme
            else if (kaynak == "Kelvin") celsius = deger - 273.15; // Kaynak Kelvin ise Celsius'a dönüştürme

            if (hedef == "Derece (Celsius)") return celsius;
            else if (hedef == "Fahrenheit") return (celsius * 9 / 5) + 32; // Celsius'tan Fahrenheit'a dönüştürme
            else if (hedef == "Kelvin") return celsius + 273.15; // Celsius'tan Kelvin'e dönüştürme
            return 0;
        }

       
        public static double HafizaDonustur(double deger, string kaynak, string hedef) // Hafıza birimleri arasında dönüşüm yapan metot
        {
            double byteDeger = 0;
            switch (kaynak) // Kaynak birime göre byte cinsine dönüştürme
            {
                case "Bit": byteDeger = deger / 8; break;
                case "Byte": byteDeger = deger; break;
                case "Kilobyte": byteDeger = deger * 1024; break;
                case "Megabyte": byteDeger = deger * Math.Pow(1024, 2); break;
                case "Gigabyte": byteDeger = deger * Math.Pow(1024, 3); break;
                case "Terabyte": byteDeger = deger * Math.Pow(1024, 4); break;
            }
            switch (hedef) //   Hedef birime göre byte cinsinden sonucu dönüştürme
            {
                case "Bit": return byteDeger * 8;
                case "Byte": return byteDeger;
                case "Kilobyte": return byteDeger / 1024;
                case "Megabyte": return byteDeger / Math.Pow(1024, 2);
                case "Gigabyte": return byteDeger / Math.Pow(1024, 3);
                case "Terabyte": return byteDeger / Math.Pow(1024, 4);
                default: return 0;
            }
        }
        
        public static double IsiDonustur(double deger, string kaynak, string hedef) // Isı birimleri arasında dönüşüm yapan metot
        {
            double joule = 0;

            
            switch (kaynak) // Kaynak birime göre joule cinsine dönüştürme
            {
                case "Joule": joule = deger; break;
                case "Kalori": joule = deger * 4.184; break;
                case "Elektronvolt": joule = deger * 1.602e-19; break;
            }

            
            switch (hedef) // Hedef birime göre joule cinsinden sonucu dönüştürme
            {
                case "Joule": return joule;
                case "Kalori": return joule / 4.184;
                case "Elektronvolt": return joule / 1.602e-19;
                default: return 0;
            }
        }
    }
}
