using PolynomialLibrary;
using System;

namespace PolynomialDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Polynomial p1 = new Polynomial(-5, 2, 3);
            Polynomial p2 = new Polynomial(-4, 1);

            Console.WriteLine("Задані поліноми:");
            Console.WriteLine($"P1(x) = {p1}");
            Console.WriteLine($"P2(x) = {p2}");

            Console.WriteLine("\nТестування арифметики:");
            Console.WriteLine($"P1 + P2 = {p1 + p2}");
            Console.WriteLine($"P1 - P2 = {p1 - p2}");
            Console.WriteLine($"P1 * P2 = {p1 * p2}");
            Console.WriteLine($"P1 + 10 = {p1 + 10}");
            Console.WriteLine($"5 * P2 = {5 * p2}");

            Console.WriteLine("\nТестування індексаторів:");
            double x_val = 2;
            Console.WriteLine($"Значення P1 при x = {x_val} -> {p1[x_val]}");
            Console.WriteLine($"Коефіцієнт P1 при x^2 (p1[2]) -> {p1[2]}");

            p1[0] = 100;
            Console.WriteLine($"P1 після зміни P1[0] = {p1}");
            p1[0] = -5;

            Console.WriteLine("\nТестування порівнянь:");
            Polynomial p3 = new Polynomial(-5, 2, 3);
            Console.WriteLine($"P1 == P3 (очікуємо True) : {p1 == p3}");
            Console.WriteLine($"P1 == P2 (очікуємо False) : {p1 == p2}");
            Console.WriteLine($"P1 != P2 (очікуємо True) : {p1 != p2}");
            Console.WriteLine($"P1 > P2 (порівняння степенів) : {p1 > p2}");

            Console.WriteLine("\nТестування true/false:");
            Polynomial pZero = new Polynomial(0);

            if (p1)
                Console.WriteLine("P1 - не нульовий (true)");
            else
                Console.WriteLine("P1 - нульовий (false)");

            if (pZero)
                Console.WriteLine("P_Zero - не нульовий (true)");
            else
                Console.WriteLine("P_Zero - нульовий (false)");

            Console.WriteLine("\nТестування приведення типів:");

            Polynomial p_const = 5.5;
            Console.WriteLine($"Неявне з 5.5: {p_const}");

            int degree = (int)p1;
            Console.WriteLine($"Явне в int (степінь P1): {degree}");

            double[] coeffs = (double[])p1;
            Console.WriteLine($"Явне в double[] (коефіцієнти P1): [{string.Join(", ", coeffs)}]");

            Console.ReadLine();
        }
    }
}