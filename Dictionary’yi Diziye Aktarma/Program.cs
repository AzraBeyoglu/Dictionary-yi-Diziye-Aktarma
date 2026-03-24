using System;
using System.Collections.Generic;

namespace DictionaryDiziAktarma
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dictionary oluştur (ÖğrenciNo → Bölüm)
            Dictionary<int, string> ogrenciler = new Dictionary<int, string>()
            {
                { 1001, "Oyun Geliştirme" },
                { 1002, "Yazılım" },
                { 1003, "Grafik" },
                { 1004, "Veri Bilimi" }
            };

            // Dizi oluştur
            KeyValuePair<int, string>[] dizi = new KeyValuePair<int, string>[10];

            // Dictionary'yi dizinin 3. indeksinden itibaren kopyala
            ((ICollection<KeyValuePair<int, string>>)ogrenciler).CopyTo(dizi, 3);

            // Diziyi yazdır
            Console.WriteLine("Dizi içeriği:");
            for (int i = 0; i < dizi.Length; i++)
            {
                // Boş eleman kontrolü (default KeyValuePair)
                if (dizi[i].Equals(default(KeyValuePair<int, string>)))
                {
                    Console.WriteLine($"Index {i}: BOŞ");
                }
                else
                {
                    Console.WriteLine($"Index {i}: {dizi[i].Key} - {dizi[i].Value}");
                }
            }

            // Dictionary'yi temizle
            ogrenciler.Clear();

            // Count değerini yazdır
            Console.WriteLine("\nDictionary temizlendi.");
            Console.WriteLine("Eleman sayısı: " + ogrenciler.Count);

            Console.ReadLine();
        }
    }
}