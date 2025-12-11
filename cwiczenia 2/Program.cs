using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cwiczenia_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zad11();
        }
        static void Zad1()
        {
            Random r = new Random();
            int lbelementow = 20;
            int[] tab = new int[lbelementow];
            double[] tab2 = new double[lbelementow];
            for (int i = 0; i < lbelementow; i++)
            {
                tab[i] = r.Next(0, 10);
            }
            for (int i = 0; i < lbelementow; i++)
            {
                tab2[i] = Math.Pow(tab[i], 2);
            }
            for (int i = 0; i < lbelementow; i++)
            {
                Console.Write(tab[i] + " ");
                Console.Write(tab2[i] + " \n");
            }

        }
        static void Zad2()
        {
            Random r = new Random();
            int lbelementow = 30;
            int[] tab = new int[lbelementow];
            int suma = 0;
            for (int i = 0; i < lbelementow; i++)
            {
                tab[i] = r.Next(0, 20) - 10;
            }
            for (int i = 0; i < lbelementow; i++)
            {
                if (tab[i] % 3 == 0 && tab[i] > 3 && tab[i] < 12)
                {
                    suma += tab[i];
                }
            }
            Console.WriteLine("Suma liczb podzielnych przez 3 z przedziału (3,12) wynosi: " + suma);
        }
        static void Zad3()
        {
            int lbelementow = 15;
            int[] Tab = new int[lbelementow];
            int[] Tab2 = new int[lbelementow];
            int[] val = new int[lbelementow];
            Random random = new Random();
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 10);
                Tab2[i] = random.Next(0, 10);
                val[i] = Tab[i] + Tab2[i];
            }
        }
        static void Zad4()
        {
            int lbelementow = 40;
            int[] Tab = new int[lbelementow];
            int[] val = new int[lbelementow];
            Random random = new Random();
            Console.WriteLine("Podaj skalar: ");
            int skalar = int.Parse(Console.ReadLine());
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 20);
                if (Tab[i] <= 10)
                {
                    val[i] = Tab[i] + skalar;
                }
                if (Tab[i] > 10)
                {
                    val[i] = Tab[i] * skalar;
                }
            }
        }
        static void Zad5()
        {
            int lbelementow = 50;
            int[] Tab = new int[lbelementow];
            int x = 0;
            Random random = new Random();
            Console.WriteLine("Podaj liczbę do wyszukania: ");
            int szukana = int.Parse(Console.ReadLine());
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 100);
            }
            for (int i = 0; i < lbelementow; i++)
            {
                if (Tab[i] == szukana)
                {
                    Console.WriteLine("Liczba " + szukana + " została znaleziona na pozycji " + i);
                    x++;
                }
            }
            if (x == 0)
            {
                Console.WriteLine("Liczba " + szukana + " nie została znaleziona w tablicy.");
            }
        }
        static void Zad6()
        {
            int lbelementow = 100;
            int[] Tab = new int[lbelementow];
            int counter = 0;
            Console.WriteLine("Podaj klucz do wyszukania: ");
            int key = int.Parse(Console.ReadLine());
            Random random = new Random();
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 10);
            }
            for (int i = 0; i < lbelementow; i++)
            {
                if (Tab[i] == key)
                {
                    counter++;
                }
            }
        }
        static void Zad7()
        {
            int[] Tab = new int[100];
            int lbelementow = 100;
            Random random = new Random();
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 50);
            }
            int min = Tab[1];
            int minvalueIndex = 1;
            int max = Tab[1];
            int maxvalueIndex = 1;
            for (int i = 0; i < lbelementow - 1; i++)
            {
                if (Tab[i] < min)
                {
                    min = Tab[i];
                    minvalueIndex = i;
                }
                if (Tab[i] > max)
                {
                    max = Tab[i];
                    maxvalueIndex = i;
                }
            }
            Console.WriteLine("Minimalna wartość to: " + min + " na pozycji " + minvalueIndex);
            Console.WriteLine("Maksymalna wartość to: " + max + " na pozycji " + maxvalueIndex);
        }
        static void Zad8()
        {
            int lbelementow = 100;
            int[] Tab = new int[lbelementow];
            int[] counts = new int[11];
            Random random = new Random();
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 11);
                counts[Tab[i]]++;
            }
            int dominantValue = 0;
            int maxCount = counts[0];
            for (int v = 1; v <= 10; v++)
            {
                if (counts[v] > maxCount)
                {
                    maxCount = counts[v];
                    dominantValue = v;
                }
            }
            Console.WriteLine("Tablica:");
            for (int i = 0; i < lbelementow; i++)
            {
                Console.Write(Tab[i] + (i == lbelementow - 1 ? "" : " "));
            }
            Console.WriteLine("Dominanta: " + dominantValue + " — wystąpień: " + maxCount);
        }
        static void Zad9()
        {
            Console.WriteLine("Podaj o ile elementów przesunąć tablicę: ");
            int n = int.Parse(Console.ReadLine());
            int lbelementow = 20;
            int[] Tab = new int[lbelementow];
            int[] Tab2 = new int[lbelementow];
            Random random = new Random();
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 100);
            }
            for (int i = 0; i < lbelementow; i++)
            {
                Tab2[(i + n) % lbelementow] = Tab[i];
            }
        }
        static void Zad10()
        {
            int lbelementow = 20;
            int[] Tab = new int[lbelementow];
            int suma = 0;
            Random random = new Random();
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(0, 10);
            }
            for (int i = 0; i < lbelementow; i++)
            {
                suma += Tab[i];
            }
            Console.WriteLine("Suma wynosi: " + (suma ));
        }
        static void Zad11()
        {
            int lbelementow = 4;
            int[] Tab = new int[lbelementow];
            Random random = new Random();
            int iloczyn = 1;
            for (int i = 0; i < lbelementow; i++)
            {
                Tab[i] = random.Next(1, 4);
            }
            for(int i = 0; i < lbelementow; i++)
            {
                iloczyn *= Tab[i];
            }
        }
    }
}
