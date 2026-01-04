using System;
using System.IO;
using System.Text;

namespace VirusProjesi
{
    class Program
    {
        // Hedef klasör yolunu dinamik alıyoruz
        static string hedefKlasor = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestKutusu");

        static void Main(string[] args)
        {
            try
            {
                // --- PROGRAMIN ANA KISMI ---

                // Önce test ortamını hazırlayalım
                OrtamiHazirla();

                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Green; // Yazıları yeşil yap (Hacker gibi görünsün)
                    Console.WriteLine("\n==================================");
                    Console.WriteLine("   FİNAL ÖDEVİ: VİRÜS SİMÜLASYONU");
                    Console.WriteLine("==================================");
                    Console.ResetColor();

                    Console.WriteLine("1 - Virüsü Başlat (Dosyaları Şifrele)");
                    Console.WriteLine("2 - Antivirüsü Başlat (Dosyaları Kurtar)");
                    Console.WriteLine("3 - Test Dosyalarını Sıfırla");
                    Console.WriteLine("4 - Çıkış");
                    Console.Write("Seçiminiz: ");

                    string secim = Console.ReadLine();

                    switch (secim)
                    {
                        case "1":
                            VirusuCalistir();
                            break;
                        case "2":
                            AntivirusuCalistir();
                            break;
                        case "3":
                            OrtamiHazirla();
                            Console.WriteLine("Test dosyaları sıfırlandı.");
                            break;
                        case "4":
                            return;
                        default:
                            Console.WriteLine("Geçersiz seçim!");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                // --- HATA YAKALAMA KISMI ---
                // Eğer program çökerse buraya düşecek ve kapanmayacak
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n!!! KRİTİK BİR HATA OLUŞTU !!!");
                Console.WriteLine("Hata Detayı: " + ex.Message);
                Console.ResetColor();
                Console.WriteLine("\nProgramın kapanması için Enter'a basın...");
                Console.ReadLine(); // İşte pencerenin kapanmasını engelleyen fren burası!
            }
        }

        static void VirusuCalistir()
        {
            Console.WriteLine("\n[!] Virüs aktifleşti... Hedef: .txt dosyaları");
            if (!Directory.Exists(hedefKlasor)) Directory.CreateDirectory(hedefKlasor);

            string[] dosyalar = Directory.GetFiles(hedefKlasor, "*.txt");

            foreach (var dosya in dosyalar)
            {
                try
                {
                    string icerik = File.ReadAllText(dosya);
                    byte[] baytlar = Encoding.UTF8.GetBytes(icerik);
                    string sifreliIcerik = Convert.ToBase64String(baytlar);
                    File.WriteAllText(dosya, sifreliIcerik);
                    Console.WriteLine($"> ENFEKTE EDİLDİ: {Path.GetFileName(dosya)}");
                }
                catch { Console.WriteLine($"Hata: {dosya} işlenemedi."); }
            }
            Console.WriteLine("[!] Virüs işlemi tamamlandı.");
        }

        static void AntivirusuCalistir()
        {
            Console.WriteLine("\n[+] Antivirüs taraması başlatılıyor...");
            if (!Directory.Exists(hedefKlasor)) Directory.CreateDirectory(hedefKlasor);

            string[] dosyalar = Directory.GetFiles(hedefKlasor, "*.txt");

            foreach (var dosya in dosyalar)
            {
                try
                {
                    string icerik = File.ReadAllText(dosya);
                    byte[] baytlar = Convert.FromBase64String(icerik);
                    string temizIcerik = Encoding.UTF8.GetString(baytlar);
                    File.WriteAllText(dosya, temizIcerik);
                    Console.WriteLine($"> KURTARILDI: {Path.GetFileName(dosya)}");
                }
                catch (FormatException)
                {
                    Console.WriteLine($"> BİLGİ: {Path.GetFileName(dosya)} zaten temiz.");
                }
            }
            Console.WriteLine("[+] Sistem güvenli hale getirildi.");
        }

        static void OrtamiHazirla()
        {
            if (!Directory.Exists(hedefKlasor))
            {
                Directory.CreateDirectory(hedefKlasor);
            }

            if (Directory.GetFiles(hedefKlasor).Length == 0)
            {
                File.WriteAllText(Path.Combine(hedefKlasor, "notlarim.txt"), "Bu benim cok gizli final odevimdir.");
                File.WriteAllText(Path.Combine(hedefKlasor, "sifreler.txt"), "Banka sifresi: 123456");
            }
        }
    }
}