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
using OlcuBirimleriDonusturucu;

namespace Birim_Dönüştür__Sakarya_Üniversitesi_OOP_2._Ödev_ 
{
    public class TestDonusturucu // Tüm birim dönüşümlerini test etmek ve sonuçları konsola yazdırmak için kullanılan sınıf
    {
        public static void MenuGoster() // Kullanıcıya test seçeneklerini gösteren ve seçim yapmasını sağlayan metot
        {
            string KullaniciSecimi = ""; // Kullanıcının menüden yaptığı seçimi tutan değişken


            while (KullaniciSecimi != "10") // Kullanıcı "10" seçeneğini seçene kadar menüyü göstermeye devam eder
            {
                Console.Clear();
                Console.WriteLine("=========================================================");
                Console.WriteLine("    SAKARYA ÜNİVERSİTESİ BİRİM DÖNÜŞTÜRÜCÜ TEST PANELİ   ");
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Uzunluk Birimleri Testi");
                Console.WriteLine("2. Kütle Birimleri Testi");
                Console.WriteLine("3. Zaman Birimleri Testi");
                Console.WriteLine("4. Hız Birimleri Testi");
                Console.WriteLine("5. Hacim Birimleri Testi");
                Console.WriteLine("6. Elektrik Birimleri Testi");
                Console.WriteLine("7. Termodinamik (Sıcaklık) Testi");
                Console.WriteLine("8. Hafıza Birimleri Testi");
                Console.WriteLine("9. Isı Birimleri Testi");
                Console.WriteLine("10. TESTİ ATLA VE DİREKT FORM UYGULAMASINI AÇ");
                Console.WriteLine("=========================================================");
                Console.Write("Lütfen bir seçenek giriniz (1-10): ");

                KullaniciSecimi = Console.ReadLine(); // Kullanıcının girdiği seçimi alır


                switch (KullaniciSecimi) // Kullanıcının seçimine göre ilgili birim dönüşüm testlerini gerçekleştirir ve sonuçları konsola yazdırır
                {
                    case "1":
                        
                        double UzunlukDegeri = BirimDonustur.UzunlukDonustur(1, "Kilometre", "Metre");
                        Console.WriteLine("\n[UZUNLUK] 1 Kilometre = {0} Metre", UzunlukDegeri);
                        Console.WriteLine("\n[UZUNLUK] 1 Metre = {0} Milimetre", BirimDonustur.UzunlukDonustur(1, "Metre", "Milimetre"));
                        Console.WriteLine("\n[UZUNLUK] 1 Metre = {0} Santimetre", BirimDonustur.UzunlukDonustur(1, "Metre", "Santimetre"));
                        Console.WriteLine("\n[UZUNLUK] 1 Santimetre = {0} Milimetre", BirimDonustur.UzunlukDonustur(1, "Santimetre", "Milimetre"));
                        TestSonrasiBekle();
                        break;

                    case "2":
                        
                        double KutleDegeri = BirimDonustur.KutleDonustur(1, "Kilogram", "Gram");
                        Console.WriteLine("\n[KÜTLE] 1 Kilogram = {0} Gram", KutleDegeri);
                        Console.WriteLine("\n[KÜTLE] 1 Ton = {0} Kilogram", BirimDonustur.KutleDonustur(1, "Ton", "Kilogram"));
                        Console.WriteLine("\n[KÜTLE] 1 Gram = {0} Miligram", BirimDonustur.KutleDonustur(1, "Gram", "Miligram"));
                        TestSonrasiBekle();
                        break;

                    case "3":
                        
                        double ZamanDegeri = BirimDonustur.ZamanDonustur(1, "Yıl", "Gün");
                        Console.WriteLine("\n[ZAMAN] 1 Yıl = {0} Gün", ZamanDegeri);
                        Console.WriteLine("\n[ZAMAN] 1 Ay = {0} Gün", BirimDonustur.ZamanDonustur(1, "Ay", "Gün"));
                        Console.WriteLine("\n[ZAMAN] 1 Hafta = {0} Gün", BirimDonustur.ZamanDonustur(1, "Hafta", "Gün"));
                        Console.WriteLine("\n[ZAMAN] 1 Gün = {0} Saat", BirimDonustur.ZamanDonustur(1, "Gün", "Saat"));
                        Console.WriteLine("\n[ZAMAN] 1 Saat = {0} Dakika", BirimDonustur.ZamanDonustur(1, "Saat", "Dakika"));
                        Console.WriteLine("\n[ZAMAN] 1 Dakika = {0} Saniye", BirimDonustur.ZamanDonustur(1, "Dakika", "Saniye"));
                        TestSonrasiBekle();
                        break;

                    case "4":
                        
                        double HizDegeri = BirimDonustur.HizDonustur(10, "Metre/Saniye", "Kilometre/Saat");
                        Console.WriteLine("\n[HIZ] 10 m/s = {0} km/h", HizDegeri);
                        Console.WriteLine("\n[HIZ] 1 km/h = {0} m/s", BirimDonustur.HizDonustur(1, "Kilometre/Saat", "Metre/Saniye"));
                        Console.WriteLine("\n[HIZ] 1 Mil/Saat = {0} km/h", BirimDonustur.HizDonustur(1, "Mil/Saat", "Kilometre/Saat"));
                        TestSonrasiBekle();
                        break;

                    case "5":
                        
                        double HacimDegeri = BirimDonustur.HacimDonustur(1, "Metreküp", "Litre");
                        Console.WriteLine("\n[HACİM] 1 Metreküp = {0} Litre", HacimDegeri);
                        Console.WriteLine("\n[HACİM] 1 Litre = {0} Mililitre", BirimDonustur.HacimDonustur(1, "Litre", "Mililitre"));
                        TestSonrasiBekle();
                        break;

                    case "6":
                        
                        double ElektrikDegeri = BirimDonustur.ElektrikDonustur(1, "Kilowatt", "Watt");
                        Console.WriteLine("\n[ELEKTRİK] 1 Kilowatt = {0} Watt", ElektrikDegeri);
                        Console.WriteLine("\n[ELEKTRİK] 1 Megawatt = {0} Kilowatt", BirimDonustur.ElektrikDonustur(1, "Megawatt", "Kilowatt"));
                        TestSonrasiBekle();
                        break;

                    case "7":
                        
                        double SicaklikDegeri = BirimDonustur.SicaklikDonustur(0, "Derece (Celsius)", "Fahrenheit");
                        Console.WriteLine("\n[SICAKLIK] 0 Derece (C) = {0} Fahrenheit", SicaklikDegeri);
                        Console.WriteLine("\n[SICAKLIK] 100 Derece (C) = {0} Fahrenheit", BirimDonustur.SicaklikDonustur(100, "Derece (Celsius)", "Fahrenheit"));
                        Console.WriteLine("\n[SICAKLIK] 32 Derece (F) = {0} Celsius", BirimDonustur.SicaklikDonustur(32, "Fahrenheit", "Derece (Celsius)"));
                        Console.WriteLine("\n[SICAKLIK] 212 Derece (F) = {0} Celsius", BirimDonustur.SicaklikDonustur(212, "Fahrenheit", "Derece (Celsius)"));
                        Console.WriteLine("\n[SICAKLIK] 0 Derece (C) = {0} Kelvin", BirimDonustur.SicaklikDonustur(0, "Derece (Celsius)", "Kelvin"));
                        Console.WriteLine("\n[SICAKLIK] 100 Derece (C) = {0} Kelvin", BirimDonustur.SicaklikDonustur(100, "Derece (Celsius)", "Kelvin"));
                        Console.WriteLine("\n[SICAKLIK] 0 Kelvin = {0} Celsius", BirimDonustur.SicaklikDonustur(0, "Kelvin", "Derece (Celsius)"));
                        Console.WriteLine("\n[SICAKLIK] 273.15 Kelvin = {0} Celsius", BirimDonustur.SicaklikDonustur(273.15, "Kelvin", "Derece (Celsius)"));
                        TestSonrasiBekle();
                        break;

                    case "8":
                        
                        double HafizaDegeri = BirimDonustur.HafizaDonustur(8, "Bit", "Byte");
                        Console.WriteLine("\n[HAFIZA] 8 Bit = {0} Byte", HafizaDegeri);
                        Console.WriteLine("\n[HAFIZA] 1 Kilobyte = {0} Byte", BirimDonustur.HafizaDonustur(1, "Kilobyte", "Byte"));
                        Console.WriteLine("\n[HAFIZA] 1 Megabyte = {0} Byte", BirimDonustur.HafizaDonustur(1, "Megabyte", "Byte"));
                        Console.WriteLine("\n[HAFIZA] 1 Gigabyte = {0} Byte", BirimDonustur.HafizaDonustur(1, "Gigabyte", "Byte"));
                        Console.WriteLine("\n[HAFIZA] 1 Terabyte = {0} Byte", BirimDonustur.HafizaDonustur(1, "Terabyte", "Byte"));
                        TestSonrasiBekle();
                        break;

                    case "9":
                        
                        double IsiDegeri = BirimDonustur.IsiDonustur(1, "Kalori", "Joule");
                        Console.WriteLine("\n[ISI] 1 Kalori = {0} Joule", IsiDegeri);
                        Console.WriteLine("\n[ISI] 1 Kalori = {0} Elektronvolt", BirimDonustur.IsiDonustur(1, "Kalori", "Elektronvolt"));
                        TestSonrasiBekle();
                        break;

                    case "10":
                        
                        Console.WriteLine("\nForm uygulamasına geçiliyor...");
                        System.Threading.Thread.Sleep(500);
                        break;

                    default: // Kullanıcı geçersiz bir seçenek girdiğinde uyarı verir ve menüyü tekrar gösterir

                        Console.WriteLine("\nLütfen 1 ile 10 arasında geçerli bir numara giriniz!");
                        System.Threading.Thread.Sleep(1500);
                        break;
                }
            }
        }

        // Her testten sonra kullanıcıya devam etmek için bir tuşa basmasını isteyen metot
        private static void TestSonrasiBekle() 
        {
            Console.WriteLine("\nDevam etmek için bir tuşa basınız...");
            Console.ReadKey();
        }
    }
}