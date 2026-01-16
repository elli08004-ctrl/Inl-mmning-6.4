using System;
namespace upg_6._4
{
    class Program
    {
        static double Upphöjt(int tal1, int tal2)
        {
            double svar = tal1;
            for (int i  = 0; i < tal2 -1; i++)
            {
                svar *= tal1;
            }
            return svar;
        }

        static void Main(String[] args)
        {
            Console.WriteLine("Skriv in din bas:");
            int bas = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv in din exponent:");
            int exp = int.Parse(Console.ReadLine());

            Console.WriteLine(Upphöjt(bas, exp));
        }
    }
}