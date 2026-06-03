using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_elemanli_dizi_elemanlari_siralama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                double enbuyuk;
                string metin = "";
                double[] sayidizisi = new double[3];

                for (int i = 0; i < sayidizisi.Length; i++)
                {
                    Console.Write(" Sayı dizisinin {0}. elemanını giriniz : ", i + 1);
                    sayidizisi[i] = Convert.ToDouble(Console.ReadLine());
                    metin += sayidizisi[i] + "-";
                }
                
                enbuyuk = sayidizisi[0];

                for (int i = 0; i < sayidizisi.Length; i++)
                {
                    if (enbuyuk < sayidizisi[i])
                    {
                        enbuyuk = sayidizisi[i];
                    }
                }

                Console.WriteLine(" Girilen {0} sayılarından en büyüğü : {1} ", metin.Trim('-'), enbuyuk);
            }
            catch (Exception ex)
            {
                Console.WriteLine(" HATA : {0} ", ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
            
        }
    }
}
