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

using OlcuBirimleriDonusturucu;

namespace Birim_Dönüştür__Sakarya_Üniversitesi_OOP_2._Ödev_ 
{
    public partial class Form1 : Form // Formun tasarımında oluşturulan kontrollerin olaylarını işleyen metotları içeren sınıf
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cmKategori_SelectedIndexChanged(object sender, EventArgs e) // Kategori seçildiğinde birimlerin güncellenmesini sağlayan metot
        {
            // Birim kutularını temizle
            textBirim1.Clear(); 
            textBirim2.Clear();

            // Birim seçim kutularını aktif hale getir
            textBirim1.Enabled = true; 
            textBirim2.Enabled = true;

            // Birim seçim kutularını temizle
            cmbBirim1.Items.Clear();
            cmbBirim2.Items.Clear();

            
            string secilenKategori = cmbKategori.SelectedItem.ToString(); // Seçilen kategoriye göre birim seçeneklerini doldur

            if (secilenKategori == "Uzunluk") 
            {
                string[] uzunlukBirimleri = { "Milimetre", "Santimetre", "Metre", "Kilometre" };
                cmbBirim1.Items.AddRange(uzunlukBirimleri);
                cmbBirim2.Items.AddRange(uzunlukBirimleri);
            }
            else if (secilenKategori == "Kütle")
            {
                string[] kutleBirimleri = { "Miligram", "Gram", "Kilogram" };
                cmbBirim1.Items.AddRange(kutleBirimleri);
                cmbBirim2.Items.AddRange(kutleBirimleri);
            }
            else if (secilenKategori == "Zaman")
            {
                string[] zamanBirimleri = { "Saniye", "Dakika", "Saat", "Gün", "Hafta", "Ay", "Yıl" };
                cmbBirim1.Items.AddRange(zamanBirimleri);
                cmbBirim2.Items.AddRange(zamanBirimleri);
            }
            else if (secilenKategori == "Hız")
            {
                string[] hizBirimleri = { "Metre/Saniye", "Kilometre/Saat", "Mil/Saat" };
                cmbBirim1.Items.AddRange(hizBirimleri);
                cmbBirim2.Items.AddRange(hizBirimleri);
            }
            else if (secilenKategori == "Hacim")
            {
                string[] hacimBirimleri = { "Mililitre", "Litre", "Metreküp" };
                cmbBirim1.Items.AddRange(hacimBirimleri);
                cmbBirim2.Items.AddRange(hacimBirimleri);

            }
            else if (secilenKategori == "Elektrik")
            {
                
                string[] elektrikBirimleri = { "Watt", "Kilowatt", "Megawatt" };
                cmbBirim1.Items.AddRange(elektrikBirimleri);
                cmbBirim2.Items.AddRange(elektrikBirimleri);
            }
            else if (secilenKategori == "Isı")
            {
                string[] isiBirimleri = { "Joule", "Kalori", "Elektronvolt" };
                cmbBirim1.Items.AddRange(isiBirimleri);
                cmbBirim2.Items.AddRange(isiBirimleri);
            }

            else if (secilenKategori == "Hafıza")
            {
                string[] hafizaBirimleri = { "Bit", "Byte", "Kilobyte", "Megabyte", "Gigabyte" };
                cmbBirim1.Items.AddRange(hafizaBirimleri);
                cmbBirim2.Items.AddRange(hafizaBirimleri);
            }
            else if (secilenKategori == "Termodinamik")
            {
                string[] termoDinamikBirimleri = { "Derece (Celsius)", "Fahrenheit", "Kelvin" };
                cmbBirim1.Items.AddRange(termoDinamikBirimleri);
                cmbBirim2.Items.AddRange(termoDinamikBirimleri);
            }
            

            
            if (cmbBirim1.Items.Count > 0) // Eğer birim seçenekleri eklendiyse, varsayılan olarak ilk iki birimi seç
            {
                cmbBirim1.SelectedIndex = 0;
                cmbBirim2.SelectedIndex = 1; 
            }
        }

        private void textBirim1_TextChanged(object sender, EventArgs e) // Birinci birim kutusuna değer girildiğinde dönüşümü gerçekleştiren metot
        {
            if (textBirim1.Focused) // Sadece kullanıcı tarafından tetiklendiğinde çalışması için kontrol
            {   
                if (string.IsNullOrWhiteSpace(textBirim1.Text)) // Eğer kutu boşsa, diğer kutuyu temizle ve çık
                {
                    textBirim2.Clear();
                    return;
                }
                try // Girilen değeri al, seçilen kategori ve birimleri belirle, dönüşümü gerçekleştir ve sonucu diğer kutuya yaz
                {
                    double girilenDeger = Convert.ToDouble(textBirim1.Text);
                    string kategori = cmbKategori.SelectedItem.ToString();
                    string kaynak = cmbBirim1.SelectedItem.ToString();
                    string hedef = cmbBirim2.SelectedItem.ToString();

                    double sonuc = 0;

                    if (kategori == "Uzunluk")
                        sonuc = BirimDonustur.UzunlukDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Kütle")
                        sonuc = BirimDonustur.KutleDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Zaman")
                        sonuc = BirimDonustur.ZamanDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Hız")
                        sonuc = BirimDonustur.HizDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Hacim")
                        sonuc = BirimDonustur.HacimDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Elektrik")
                        sonuc = BirimDonustur.ElektrikDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Termodinamik")
                        sonuc = BirimDonustur.SicaklikDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Hafıza")
                        sonuc = BirimDonustur.HafizaDonustur(girilenDeger, kaynak, hedef);
                    else if (kategori == "Isı")
                        sonuc = BirimDonustur.IsiDonustur(girilenDeger, kaynak, hedef);


                    
                    textBirim2.Text = sonuc.ToString();
                }
                catch // Eğer geçersiz bir değer girildiyse, diğer kutuyu temizle
                {
                    textBirim2.Clear();
   
                }
            }
        }

        private void textBirim2_TextChanged(object sender, EventArgs e) // İkinci birim kutusuna değer girildiğinde dönüşümü gerçekleştiren metot
        {
            if (textBirim2.Focused) // Sadece kullanıcı tarafından tetiklendiğinde çalışması için kontrol
            {
                if (string.IsNullOrWhiteSpace(textBirim2.Text)) // Eğer kutu boşsa, diğer kutuyu temizle ve çık
                {
                    textBirim1.Clear();
                    return;
                }

                try // Girilen değeri al, seçilen kategori ve birimleri belirle, dönüşümü gerçekleştir ve sonucu diğer kutuya yaz
                {
                    double girilenDeger = Convert.ToDouble(textBirim2.Text);
                    string kategori = cmbKategori.SelectedItem.ToString();

                    // DİKKAT: Burada yön tam tersi! Kaynak 2. kutu, Hedef 1. kutu.
                    string kaynakBirim = cmbBirim2.SelectedItem.ToString();
                    string hedefBirim = cmbBirim1.SelectedItem.ToString();
                    double sonuc = 0;

                    if (kategori == "Uzunluk")
                        sonuc = BirimDonustur.UzunlukDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Kütle")
                        sonuc = BirimDonustur.KutleDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Zaman")
                        sonuc = BirimDonustur.ZamanDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Hız")
                        sonuc = BirimDonustur.HizDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Hacim")
                        sonuc = BirimDonustur.HacimDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Elektrik")
                        sonuc = BirimDonustur.ElektrikDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Termodinamik")
                        sonuc = BirimDonustur.SicaklikDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Hafıza")
                        sonuc = BirimDonustur.HafizaDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    else if (kategori == "Isı")
                        sonuc = BirimDonustur.IsiDonustur(girilenDeger, kaynakBirim, hedefBirim);
                    textBirim1.Text = sonuc.ToString();
                }
                catch // Eğer geçersiz bir değer girildiyse, diğer kutuyu temizle
                {
                    textBirim1.Clear();
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e) // Form yüklendiğinde arayüzü düzenleyen metot
        {
            // Başlangıçta birim kutularını devre dışı bırak
            textBirim1.Enabled = false;
            textBirim2.Enabled = false;

            // Arayüz renklerini koyu tema olarak ayarla
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            foreach (Control nesne in this.Controls) // Tüm kontrolleri dolaşarak renklerini ayarla
            {
                if (nesne is TextBox || nesne is ComboBox)
                {
                    nesne.BackColor = Color.FromArgb(45, 45, 48);
                    nesne.ForeColor = Color.White;
                }
                else if (nesne is Label)
                {
                    nesne.ForeColor = Color.White;
                }
            }

            try // Uygulama simgesi ve logo resmini yüklemeye çalış, hata olursa görmezden gel
            {
                this.Icon = new Icon("logo.ico");
                pictureBoxLogo.Image = Image.FromFile("sakarya.jpg");
                pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
                // Resim veya simge yüklenemezse hata verme
            }
        }

        private void cmbBirim1_SelectedIndexChanged(object sender, EventArgs e) // Birinci birim seçildiğinde diğer kutuyu temizleyen metot
        {
            textBirim1.Clear();
            textBirim2.Clear();
        }

        private void cmbBirim2_SelectedIndexChanged(object sender, EventArgs e) // İkinci birim seçildiğinde diğer kutuyu temizleyen metot
        {
            textBirim1.Clear();
            textBirim2.Clear();
        }
    }
}
