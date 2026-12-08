using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Mekkora legyen az nxn mátrix mérete: ");
            //int meret = int.Parse(Console.ReadLine());

            int.TryParse(Console.ReadLine(), out int meret);
            
            int[,] matrix = new int[meret,meret];
            Random random = new Random();
            int sorOsszeg = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i,j] = random.Next(-10,21);
                    sorOsszeg += matrix[i,j];
                    Console.Write($"{matrix[i,j],4}");
                }
                Console.WriteLine($" | sorösszeg: {sorOsszeg}");
                sorOsszeg = 0;
            }
            //átlóban lévő elemek átlaga
            int atloOsszeg = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                atloOsszeg += matrix[i, i];
            }
            Console.WriteLine($"\nA főátló elemeinek átlaga: {(double)atloOsszeg/meret:f2}");    

            Console.ReadKey();
        }
    }
}
