using System;
using System.Collections.Generic;

namespace Cwiczenia3
{
    internal class Program
    {
        static void Main()
        {
            Zad1();
            Console.Write("Meow Meow");
        }
        static void Zad1()
        {
            int rozmiar = 10;
            int[,] tab = GenerujTablice(rozmiar, 3, 10);
            Console.WriteLine("Wygenerowana tablica:");
            WypiszTablice(tab);
            ZnajdzMinIMax(tab);
            Console.WriteLine($"Min: {ZnajdzMinIMax(tab).Min} (wiersz: {ZnajdzMinIMax(tab).MinRow + 1}, kolumna: {ZnajdzMinIMax(tab).MinCol + 1}), Max: {ZnajdzMinIMax(tab).Max} (wiersz: {ZnajdzMinIMax(tab).MaxRow + 1}, kolumna: {ZnajdzMinIMax(tab).MaxCol + 1})");
            Console.WriteLine($"Dominanta: {ZnajdzDominante(tab).Value}, występuje {ZnajdzDominante(tab).Count} razy");
        }
        private static int[,] GenerujTablice(int rozmiar, int min, int max)
        {
            Random r = new Random();
            int[,] tab = new int[rozmiar, rozmiar];
            for (int i = 0; i < rozmiar; i++)
            {
                for (int j = 0; j < rozmiar; j++)
                {
                    tab[i, j] = r.Next(min, max + 1);
                    tab[i, j] = r.Next(min, max + 1);
                }
            }
            return tab;
        }
        private static void WypiszTablice(int[,] tab)
        {
            int wiersze = tab.GetLength(0);
            int kolumny = tab.GetLength(1);

            for (int i = 0; i < wiersze; i++)
            {
                for (int j = 0; j < kolumny; j++)
                {
                    Console.Write(tab[i, j]);
                    if (j < kolumny - 1) Console.Write("\t");
                }
                Console.WriteLine();
            }
        }
        private static (int Min, int MinRow, int MinCol, int Max, int MaxRow, int MaxCol) ZnajdzMinIMax(int[,] tab)
        {
            int wiersze = tab.GetLength(0);
            int kolumny = tab.GetLength(1);
            int min = tab[0, 0];
            int max = tab[0, 0];
            int minRow = 0;
            int minCol = 0;
            int maxRow = 0;
            int maxCol = 0;

            for (int i = 0; i < wiersze; i++)
            {
                for (int j = 0; j < kolumny; j++)
                {
                    int v = tab[i, j];
                    if (v < min)
                    {
                        min = v;
                        minRow = i;
                        minCol = j;
                    }
                    if (v > max)
                    {
                        max = v;
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }
            return (min, minRow, minCol, max, maxRow, maxCol);
        }

        private static (int Value, int Count) ZnajdzDominante(int[,] tab)
        {
            int rows = tab.GetLength(0);
            int cols = tab.GetLength(1);

            int total = rows * cols;
            int[] flat = new int[total];
            int idx = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    flat[idx++] = tab[i, j];
                }
            }

            Array.Sort(flat);

            int dominantValue = flat[0];
            int maxCount = 1;
            int currentValue = flat[0];
            int currentCount = 1;

            for (int i = 1; i < total; i++)
            {
                if (flat[i] == currentValue)
                {
                    currentCount++;
                }
                else
                {
                    if (currentCount > maxCount || (currentCount == maxCount && currentValue < dominantValue))
                    {
                        maxCount = currentCount;
                        dominantValue = currentValue;
                    }
                    currentValue = flat[i];
                    currentCount = 1;
                }
            }

            // sprawdź ostatnią wartość
            if (currentCount > maxCount || (currentCount == maxCount && currentValue < dominantValue))
            {
                maxCount = currentCount;
                dominantValue = currentValue;
            }

            return (dominantValue, maxCount);
        }
    }
}

