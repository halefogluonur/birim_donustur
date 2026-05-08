using System;
using System.Windows.Forms;

namespace Birim_Dönüştür__Sakarya_Üniversitesi_OOP_2._Ödev_
{
    static class Program  // Program sınıfı uygulamanın giriş noktasıdır
    {
        [STAThread]
        static void Main()
        {
            TestDonusturucu.MenuGoster(); // TestDonusturucu sınıfındaki MenuGoster() metodu çağrılarak test menüsü gösterir

            Application.EnableVisualStyles(); // Uygulamanın görsel stillerini etkinleştirir
            Application.SetCompatibleTextRenderingDefault(false); // Metin işleme için uyumlu varsayılanları ayarlar
            Application.Run(new Form1()); // Form1 sınıfından yeni bir form oluşturur ve uygulamayı bu form üzerinde çalıştırır
        }
    }
}