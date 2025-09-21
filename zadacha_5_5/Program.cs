using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha_5_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число N");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] t = new int[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    t[i, j] = ((i + j)%2==0) ? 1 : 0;
                    Console.Write(t[i, j]);
                }
                Console.WriteLine();
            }
            Console.ReadKey();  
        }
    }
        

     
       
            

        
}
