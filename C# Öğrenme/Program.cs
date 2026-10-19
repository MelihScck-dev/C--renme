using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using System.Globalization; // CultureInfo sınıfı için gerekli olan namespace

namespace C__Öğrenme
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; // Kültür ayarlarını değiştirir, sayıları ve tarihleri standart formatta gösterir.
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture; // Kültür ayarlarını değiştirir, sayıları ve tarihleri standart formatta gösterir.

            
             Console.Write("Merhaba \n\n");
             Console.WriteLine("\tHello");
             Console.WriteLine("\tC#");
             Console.WriteLine("\tProgramlama");
             Console.Write("!");

             Console.ReadLine(); // Kullanıcıdan bir tuşa basmasını bekler
             Console.Read(); // tek karakter okur, int (tamsayı) döner 
            

            string isim1 = "Ahmet";

            Console.WriteLine("Bir varmış bir yokmuş, uzak bir köyde " + isim1 + " adında bir çocuk yaşar.");
            Console.WriteLine(isim1 + " her gün ormanın içindeki gizemli patikayı merak edermiş.");
            Console.WriteLine("Bir sabah cesaretini toplayıp o patikadan içeri yürümüş.");
            Console.WriteLine("Ve o günden sonra " + isim1 + " için hiçbir gün eskisi gibi olmamış.");
            

            // Değişken isimlendirmede temel kurallar
            // Değiken ismi
              /* 1. rakamla başlamaz.
               2. boşluk içermez
               3. - , . ; ? ! gibi özel karakterler içermez (sadece _ kullanılabilir)
               4. Büyük/küçük harf duyarlıdır. (sayi ile Sayi farklı değişkenlerdir)
            */

            
            string kahramanİsmi= "Köroğlu";
            string ogrenciAdi = "Ali";
            

            // Pascal Case
            //Car DizelOtomabil

            // KARAKTER ve Metin
            string isim = "Ahmet";
            Console.WriteLine(isim);
            
            char harf = 'Y';  // char değişkeni tek karakter tutar, tek tırnak kullanılır.
            Console.Write(harf);

            Console.WriteLine(sizeof(char)); // char veri tipinin boyutunu byte cinsinden verir, 2 byte'tır.
            Console.WriteLine(isim.Length); // string veri tipinin uzunluğunu verir, 7 karakterdir.); 


            // Tamsayılar
            int yas = 25; // tam sayı
            Console.WriteLine(isim + "isimli öğrencinin yaşı: " + yas);

            short s = 45;  // Küçük tam sayılar 2 byte (-32768 ile 32762 arasında değer alır)
            Console.WriteLine(s);
            Console.WriteLine(short.MinValue);
            Console.WriteLine(short.MaxValue);
            
            long dunyaNufusu = 8000000000; // Büyük tam sayılar 8 byte (-9,223,372,036,854,775,808 ile 9,223,372,036,854,775,807 arasında değer alır)
            Console.WriteLine(dunyaNufusu);


            // ONDALIKLI SAYILAR:

            float sicaklik = 36.5f; // float veri tipi ondalıklı sayılar için kullanılır, sonuna f eklenir.
            Console.WriteLine("Sıcaklık: " + sicaklik);

            double pi = 3.14; // double tiğinde hassas ondalıklı sayılar için kullanılır.
            Console.WriteLine(pi);

            decimal para = 100.99m;  // para işlemleri için ideal en hassas ondalıklı sayı için kullanılır.
            Console.WriteLine(para);


            // BOOOLEAN 

            bool ogrenciMi = true; // true ya da false şeklinde mantıksal veri tutar.
            Console.WriteLine($"Kişi öğrenci mi? : {ogrenciMi}");
            Console.WriteLine($"Kişi öğrenci mi? : " + ogrenciMi);

            string metin1 = $"Kişi öğrenci mi? : {ogrenciMi}";
            string metin2 = "Kişi öğrenci mi? : " + ogrenciMi;
            Console.WriteLine(metin1);
            Console.WriteLine(metin2);
            Console.WriteLine(metin1 + " " + yas);



            // MATEMATİKSEL İŞLEMLER ve ATAMA OPERATÖRLERİ

            Console.WriteLine(7 - 3);
            Console.WriteLine(7 + 5);
            Console.WriteLine(7 * 5);
            double sonuc = 7.0 / 2.0; // double veri tipinde bölme işlemi yapar, sonuç 3.5 olur.
            Console.WriteLine(sonuc);
            int kalan1 = 7 % 2; // int veri tipinde mod alma işlemi yapar, sonuç 1 olur.
            Console.WriteLine(kalan1);
            double kalan2 = 7.1 % 2; // double veri tipinde mod alma işlemi yapar, sonuç 1.1 olur.
            Console.WriteLine(kalan2);


            int x = 7;
            int y = 3;
            double kalan3 = 1.0 * x / y;
            Console.WriteLine(kalan3);

            int z = 3;
             // veya z++; şekilinde de yazılabilir. z--; de olabilir. z += 1; de yazılabilir.
            Console.WriteLine(z++); // z'nin değerini ekrana yazdırır ve sonra 1 artırır. z = 4 olur.
            Console.WriteLine(z); 
            Console.WriteLine(--z); // z'nin değerini 1 azaltır ve sonra ekrana yazdırır. z = 3 olur.
            Console.WriteLine(z++ + " acaba z değiştimi? yeni hali: " + z); // z'nin değerini ekrana yazdırır ve sonra 1 artırır. z = 4 olur.

            // Kısa yazımlar
            int w = 10;
            w = w + 5; 
            Console.WriteLine(w);

            int a = 10;
            a += 5; // a = a + 5; ile aynı işlemi yapar.
            Console.WriteLine(a);
            a -= 4; // a = a - 4; ile aynı işlemi yapar.
            Console.WriteLine(a);
            a *= 2; // a = a * 2; ile aynı işlemi yapar.
            Console.WriteLine(a);
            a /= 3; // a = a / 3; ile aynı işlemi yapar.
            Console.WriteLine(a);
            a %= 2; // a = a % 2; ile aynı işlemi yapar.

            // Matematiksel işlem önceliği
            /*
             * 1. Parantez içi işlemler
             * 2. Çarpma/Bölme/Mod alma işlemleri
             * 3. Toplama/Çıkarma işlemleri
            */
            
            Console.WriteLine(2 + 4 * 3);
            Console.WriteLine((2 + 3) * 4);

            int b = 5;
            double c = 2.5;
            double toplam = b + c;
            Console.WriteLine(toplam);


            // Math sınıfı
            Console.WriteLine(Math.Pow(2, 3)); // 2 üzeri 3 = 8
            Console.WriteLine(Math.Sqrt(16)); // 16'nın karekökü = 4)
            Console.WriteLine(Math.Round(3.2)); // 3.2'yi en yakın tam sayıya yuvarlar = 3


            // **Var** Kullanımı
            // var yazınca değişkenin tipi kaybolmuyor
            // C# derleme anında tipi kendi otomatik belirliyor. (= işaretinin sağ tarfına göre tip belirleniyor.)
            // int x = 5;
            var m = 5.1m;
            Console.WriteLine(m);
            m = m + 2;
            Console.WriteLine(m);

            // var kullanırken mutlaka atama yapmalıyız. Yoksa hata verir.
            int q;
            q = 4;

            var r = "Ali";
            var sayac = 0;
            sayac++;
            

             // Kullanıcıdan veri alma
           Console.Write("Lütfen adınızı yazınız: ");
           string ad = Console.ReadLine();
           Console.Write("Lütfen doğum yılınızı yazınız: ");
           // int dogumYili = Convert.ToInt32(Console.ReadLine()); // Convert.ToInt32() metodu ile string veriyi int veri tipine dönüştürür.
           int dogumYili = int.Parse(Console.ReadLine()); // int.Parse() metodu ile string veriyi int veri tipine dönüştürür.
           int yas1 = 2025 - dogumYili;

           Console.WriteLine("Merhaba " + ad + " sen " + yas1 + " yaşındasın! ");
            

            // Toplama Örneği
            Console.Write("Lütfen 1. sayıyı giriniz: ");
            double sayi1= Convert.ToDouble(Console.ReadLine());
            Console.Write("Lütfen 2. sayıyı giriniz: ");
            double sayi2 = Convert.ToDouble(Console.ReadLine());
            double toplam1 = sayi1 + sayi2;
            Console.WriteLine("Toplam: " + toplam1);
            

            /* C# Programlama Ödevi:
             
             
               Kullanıcdan 3 tam sayı alan, ortalamasını aşağıda belirtildiği şelilde hesaplayıp ve ekrana yazan C# kodunu yazınız:
               a. Ortalamayyı önce tamsayı olarak hesaplayıp yazdırınız (ondalık kısım olmadan)
               b. Daha sonra ortalamyı ondalıklı sayı olarak (ondalık kısmı ile birlikte) yazdırınız.
            */

            
            Console.Write("1. notu giriniz: ");
            int n1 = int.Parse(Console.ReadLine());

            Console.Write("2. notu giriniz: ");
            int n2 = int.Parse(Console.ReadLine());

            Console.Write("3. notu giriniz: ");
            int n3 = int.Parse(Console.ReadLine());

            double ortalama = (n1 + n2 + n3) / 3.0;
            Console.WriteLine("Not ortalaması : " + ortalama.ToString("0.00"));
            

            
            // Koşullar
            Console.Write("Not 1: ");
            int not1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Not 2: ");
            int not2 = Convert.ToInt32(Console.ReadLine());

            int ortalama1 = (not1 + not2) / 2;

            if (ortalama1 >= 50)
            {
                Console.WriteLine("Geçtiniz!");
                Console.WriteLine("Çok tebrik ederiz!");
            }
            else
                Console.WriteLine("Kaldınız!");


            Console.WriteLine("\nHoşçakalınız...\n");
            

            
            // Mantıksal Operatörler
            int x1 = 5;
            int y1 = 3;
            int z1 = 20;

            // && (and - VE) -> Hepsi true olmalı
            Console.WriteLine(x1 > 0 && y1 > 0 && z1 > 15);

            // || (or - VEYA) -> Bir tanesi true olsa yeter
            Console.WriteLine(x1 == 5 || y1 >= 7);

            // ! (not - Değil) -> Sonucu ters çeviri
            Console.WriteLine(!(x1 > y1));
           

            /* Soru 1:
             * 
             * 0-100 arası girilen not için harf notunu yazdırın:
             * 85-100 = A
             * 70-84 = B
             * 55-69 = C
             * 45-54 = D
             * 0-44 = F
             * (0-100 dışı ise 'hatalı giriş')
             */

            Console.Write("Notunuzu giriniz (0-100): ");
            int not = Convert.ToInt32(Console.ReadLine());

            if (not < 0 || not > 100)
            {
                Console.WriteLine("Hatalı giriş! 0-100 arasında olmalı!");
            }
            else if (not >= 85)
            {
                Console.WriteLine("Not: A");
            }
            else if (not >= 70)
            {
                Console.WriteLine("Not: B");
            }
            else if (not >= 55)
            {
                Console.WriteLine("Not: C");
            }
            else if (not >=45)
            {
                Console.WriteLine("Not: D");
            }
            else
            {
                Console.WriteLine("Not: F (Kaldı)");
            }
            

            
            // Composite Formatting (Birleşik Biçimlendirme)
            int x2 = 5;
            int y2 = 7;
            Console.WriteLine("x: {0} y: {1}", x2, y2);

            // Ternary (üçlü) Koşul Operatörü (Condition Operator)
            int z2 = (x > 10) ? 100 : 0;
            Console.WriteLine("z: {0}", z2);
            

            //Kodlama sınav sorusu:
            // Kullanıcı tarafından girilen tamsayının pozitif/negatif/sıfır ve tek/çift olduğunu yazdıran C# kodunu yazınız:

            Console.WriteLine("Bir sayı giriniz: ");
            int x3 = int.Parse(Console.ReadLine());

            if (x3 == 0)
            {
                Console.WriteLine("Sayı: 0 (ne pozitif ne negatif)");
            }
            else
            {
                if (x3 > 0)
                    Console.WriteLine("Pozitif");
                else
                    Console.WriteLine("Negatif");

                if (x3 % 2 == 0)
                    Console.WriteLine("Çift");
                else
                    Console.WriteLine("Tek");
            }

            /* 
             * Kullanıcdan sepet tutarunu (TL) alın.
             * Tutar 1000 TL ve üzeriyse %20
             * 500 <= Tutar < 1000 Tl arasındaysa %10
             * 500 TL'den küçükse indirim yok %0 olacak şekilde indirimki ödenecek tutarı hesaplayıp ekrana yazınız.
             */

            Console.Write("Sepet tutarınızı giriniz (TL): ");
            double tutar = double.Parse(Console.ReadLine());

            double indirimOrani = 0;

            if (tutar >= 1000)
                indirimOrani = 0.2;
            else if (tutar >= 500)
                indirimOrani = 0.1;

            double indirim = tutar * indirimOrani;
            double odenecekTutar = tutar - indirim;

            Console.WriteLine($"İndirim Oranı: % {indirimOrani * 100}");
            Console.WriteLine($"İndirim Tutarı: % {indirim} TL");
            Console.WriteLine($"Ödenecek Tutar: % {odenecekTutar} TL");
        }
    }
}
