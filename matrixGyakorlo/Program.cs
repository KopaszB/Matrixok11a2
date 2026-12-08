using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace matrixGyakorlo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matrix = {
                {3,1,9},
                {7,8,2},
                {5,6,4}
            };

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(matrix[i,j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();


            //mátrix feltöltése véletlenszerű számokkal
            int[,] matrixV = new int[3,3];
            Random rnd = new Random();
            for (int i = 0; i < matrixV.GetLength(0); i++)
            {
                int osszeg = 0;
                for (int j = 0; j < matrixV.GetLength(1); j++)
                {
                    matrixV[i, j] = rnd.Next(1, 20);
                    Console.Write($"{matrixV[i,j],4}");
                    osszeg += matrixV[i, j];
                }
                Console.Write($" | sorösszeg: {osszeg}");
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
