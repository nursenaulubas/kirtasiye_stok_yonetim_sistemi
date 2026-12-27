using System.ComponentModel;

string[] urun_adlari = {"Kağıt", "Kalem", "Silgi", "Kalemtıraş", "Uç"};

int[] urun_fiyatlari = {20, 30, 40, 50, 60};

int[] urun_stoklari = {10, 8, 13, 15, 17};

string secim_ana_menu;

string urun_no_satin_al;

string adet_satin_al;

int toplam_tutar = 0;

bool onay = false;

string cevap;

int int_secim_ana_menu = 0;

string stok_ekle_urun_no;

int int_stok_ekle_urun_no = 0;

string stok_ekle_adet;

int int_stok_ekle_adet = 0;

while (true)
{
    Console.WriteLine("====KIRTASİYE STOK SİSTEMİ====");
    Console.WriteLine();

    Console.WriteLine("1 - Ürünleri Listele");
    Console.WriteLine("2 - Ürün Sat");
    Console.WriteLine("3 - Stok Ekle");
    Console.WriteLine("4 - Stoğu Tükenen Ürünleri Göster");
    Console.WriteLine("0 - Çıkış");

    Console.Write("Seçiminizi giriniz : ");
    secim_ana_menu = Console.ReadLine() ?? "";

    if(int.TryParse(secim_ana_menu, out int_secim_ana_menu))
    {
        if(1 <= int_secim_ana_menu && int_secim_ana_menu <= 4)
        {

        }else if(int_secim_ana_menu == 0)
        {
            Console.WriteLine("Çıkış yapılıyor....");
            break;
        }
    }
    else
    {
        Console.WriteLine("Lütfen geçerli bir tam sayı giriniz!!");
    }

    switch (int_secim_ana_menu)
    {
        // 1- ürünleri listele
        case 1:
            for(int i =0; i < urun_adlari.Length; i++)
            {
                Console.WriteLine($"{i+1} - {urun_adlari[i]}, {urun_fiyatlari[i]} TL, {urun_stoklari[i]} adet stokta mevcuttur");
            }
            break;

        //2-ürün sat
        case 2:
            Console.Write("Satmak istediğiniz ürünün numarası nedir?");
            urun_no_satin_al = Console.ReadLine() ?? "";

            if(int.TryParse(urun_no_satin_al, out int int_urun_no_satin_al))
            {
                if(1 <= int_urun_no_satin_al && int_urun_no_satin_al <= urun_adlari.Length)
                {
                    Console.Write("Kaç adet satmak istiyorsunuz? :");
                    adet_satin_al = Console.ReadLine() ?? "";

                    if(int.TryParse(adet_satin_al, out int int_adet_satin_al))
                    {
                        if(1<=int_adet_satin_al && int_adet_satin_al <= urun_stoklari[int_urun_no_satin_al - 1])
                        {
                            toplam_tutar = int_adet_satin_al * urun_fiyatlari[int_urun_no_satin_al - 1];
                            Console.WriteLine($"Toplam tutar : {toplam_tutar}");

                            Console.Write("Satımı onaylıyor musunuz? (E /H)");
                            cevap = Console.ReadLine() ?? "";
                            cevap = cevap.Trim().ToUpper();

                            if(cevap == "E")
                            {
                                onay = true;
                            }
                            else if(cevap == "H")
                            {
                                Console.WriteLine("Satmaktan vazgeçildi...");
                                onay = false;
                            }
                            else
                            {
                                Console.WriteLine("Lütfen E / H harflerinde birini giriniz");
                            }

                            if (onay)
                            {
                                urun_stoklari[int_urun_no_satin_al - 1] -= int_adet_satin_al;
                                Console.WriteLine($"=====FİŞ=====");
                                Console.WriteLine($"Satılan ürün : {urun_adlari[int_urun_no_satin_al - 1]}");
                                Console.WriteLine($"Satılan adet : {int_adet_satin_al}");
                                Console.WriteLine($"Toplam tutar : {toplam_tutar}");
                                Console.WriteLine($"Kalan güncel stok miktarı : {urun_stoklari[int_urun_no_satin_al - 1]}");
                                break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Lütfen geçerli bir sayı giriniz!!!");
                    }
                }
                else
                {
                    Console.WriteLine("Lütfen geçerli bir ürün numarası giriniz!!!!!");
                }
            }
            break;
        
        // 3- stok ekle
        case 3:
            Console.WriteLine("Stok eklemek istediğiniz ürünün numarası nedir?");
            stok_ekle_urun_no = Console.ReadLine() ?? "";

            if(int.TryParse(stok_ekle_urun_no, out int_stok_ekle_urun_no))
            {
                if(int_stok_ekle_urun_no > urun_adlari.Length)
                {
                    break;
                }
                Console.WriteLine("Kaç adet stok eklemek istiyorsunuz?");
                stok_ekle_adet = Console.ReadLine() ?? "";

                if(int.TryParse(stok_ekle_adet, out int_stok_ekle_adet))
                {

                    if(int_stok_ekle_adet <= 0)
                    {
                        Console.WriteLine("Stok 0 veya negatif sayı kadar artırılamaz!!!!");
                        break;
                    }
                    urun_stoklari[int_stok_ekle_urun_no - 1] += int_stok_ekle_adet;
                    Console.WriteLine($"{urun_adlari[int_stok_ekle_urun_no -1]} stoğu, {int_stok_ekle_adet} kadar artırıldı.");
                    Console.WriteLine($"Ürünün güncel stoğu : {urun_stoklari[int_stok_ekle_urun_no - 1]}");
                }
                else
                {
                    Console.WriteLine("Lütfen geçerli bir sayı giriniz");
                }
            }
            else
            {
                Console.WriteLine("Lütfen geçerli bir sayı giriniz");
            }
            break;

        // stoğu tükenen ürünleri göster
        case 4:

            for(int i=0; i < urun_adlari.Length; i++)
            {
                if(urun_stoklari[i] <= 0)
                {
                    Console.WriteLine($"{urun_stoklari[i]}");
                }
                else
                {
                    Console.WriteLine("Tükenen stok yoktur...");
                }
            }
            break; 
    }

}











