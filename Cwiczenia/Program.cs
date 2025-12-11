using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cwiczenia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zad7();
        }
        static void Zad1()
        {
            Console.WriteLine("Podaj liczbę");
            int number = int.Parse(Console.ReadLine());
            if (number % 2 == 0)
            {
                Console.WriteLine("Liczba jest parzysta");
            }
            else
            {
                Console.WriteLine("Liczba jest nieparzysta");
            }
        }
        static void Zad2()
        {
            List<double> lista = new List<double>();
            Random r = new Random();
            for (int i = 0; i < 20; i++)
            {
                double number = (r.NextDouble()) * 20 - 10;
                lista.Add(number);
            }
            Console.WriteLine("Wylosowana liczba: ");
            foreach (double d in lista)
            {
                Console.WriteLine(d);
            }
        }
        static void Zad3()
        {
            double sum = 0;
            for (int n = 1; n < 20; n++) 
            {
                Console.WriteLine("Podaj liczbę");
                double number = double.Parse(Console.ReadLine());
                sum+=number;
                double średnia = sum / n;
                Console.WriteLine("Średnia podanych liczb to: " + średnia);
            }
        }
        static void Zad4()
        {
            int suma= 0;
            Random r = new Random();
            List<double> lista = new List<double>();
            Console.WriteLine("Podaj jaką liczbą sprawdzić ");
            double number = double.Parse(Console.ReadLine());
            for (int i = 0; i < 100; i++)
            {
                double num = (r.Next(5,30));
                lista.Add(num);
                if (num == number)
                {
                    suma++;
                }
            }
            Console.WriteLine("Ilość liczby " +number+ " którą wylosował program jest "+suma);
        }
        static void Zad5()
        {
            Console.WriteLine("Podaj liczbę");
            int liczba = int.Parse(Console.ReadLine());
            if (liczba<=1)
            {
                Console.WriteLine("liczba nie jest liczbą pierwszą!!");
                return;
            }
            if (liczba == 2)
            {
                Console.WriteLine("Liczba jest pierwsza");
                return;
            }
            if (liczba % 2 == 0)
            {
                Console.WriteLine("liczba nie jest liczbą pierwszą!!");
                return;
            }

            int limit = (int)Math.Sqrt(liczba);
            for (int i = 3; i <= limit; i+=2)
            {
                if (liczba%i == 0) 
                {
                    Console.WriteLine("liczba nie jest pierwsza"); return; 
                }
            }

            Console.WriteLine("Liczba jest pierwsza");
        }
        static void Zad6()
        {
            Console.WriteLine("Podaj swoją wagę w kg: ");
            int waga = int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj swój wzrost w cm: ");
            double wzrost = double.Parse(Console.ReadLine());
            double BMI = waga / Math.Pow(wzrost/100, 2);
            if(BMI <= 18)
            {
                Console.WriteLine("Masz niedowagę!!!");
                return;
            }
            if(BMI <= 25)
            {
                Console.WriteLine("Twoje BMI mieści się w normie");
                return;
            }
            if(BMI <=29)
            {
                Console.WriteLine("Masz nadwagę!!!");
                return;
            }
            if(BMI <= 39)
            {
                Console.WriteLine("Masz otyłość!!!");
                return;
            }
            else
            {
                Console.WriteLine("Masz poważną otyłość!!!");
                return;
            }
        }
        static void Zad7()
        {
            Random r = new Random();
            int liczba = r.Next(0, 10);
            Console.WriteLine("Podaj liczbę od 0 do 10 żeby sprawdzić czy zgadłeś jaką program wylosował");
            int liczbagracza = int.Parse(Console.ReadLine());
            while(liczba != liczbagracza)
            {
                if (liczba < liczbagracza)
                {
                    Console.WriteLine("twoja liczba jest zbyt duża");
                }
                else
                {
                    Console.WriteLine("twoja liczba jest zbyt mała");
                }
                Console.WriteLine("Podaj inną liczbę");
                liczbagracza = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Gratulacje! Zgadłeś liczbę.");
        }
        static void Zad8()
        {

        }
    }
}
