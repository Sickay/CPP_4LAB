using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApplication1
{
    class Program
    {
        // ====== ОСНОВНА ФУНКЦІЯ ТА ЇЇ ПОХІДНІ ======
        public static double f(double x)
        {
            return x * x * x - x - 2; // Приблизний корінь: x ≈ 1.521
        }

        public static double fp(double x, double D)
        {
            // Перша похідна (центральна різниця — точніше)
            return (f(x + D) - f(x - D)) / (2.0 * D);
        }

        public static double f2p(double x, double D)
        {
            // Друга похідна (центральна різниця)
            return (f(x + D) + f(x - D) - 2.0 * f(x)) / (D * D);
        }

        // ====== МЕТОД БІСЕКЦІЇ ======
        static bool Bisection(double a, double b, double eps, out double root, out int iters, out string message)
        {
            root = double.NaN;
            iters = 0;
            message = "";

            if (a > b) { message = "Невірні межі (a > b)."; return false; }
            if (f(a) * f(b) > 0) { message = "Немає зміни знаку на інтервалі."; return false; }

            double left = a, right = b;
            while (Math.Abs(right - left) > eps)
            {
                double c = 0.5 * (left + right);
                iters++;

                if (Math.Abs(f(c)) < eps) { root = c; return true; }

                if (f(left) * f(c) < 0)
                    right = c;
                else
                    left = c;
            }

            root = 0.5 * (left + right);
            return true;
        }

        // ====== МЕТОД НЬЮТОНА ======
        static bool NewtonMethod(double a, double b, double eps, int kmax, out double root, out int iters, out string message)
        {
            root = double.NaN;
            iters = 0;
            message = "";

            double D = eps / 100.0;
            double x = b;

            // Початкове наближення
            if (f(x) * f2p(x, D) < 0) x = a;

            for (int i = 1; i <= kmax; i++)
            {
                double fval = f(x);
                double fpval = fp(x, D);

                if (Math.Abs(fpval) < 1e-14)
                {
                    message = $"Похідна близька до нуля при x = {x}.";
                    return false;
                }

                double Dx = fval / fpval;
                x -= Dx;
                iters = i;

                if (Math.Abs(Dx) <= eps)
                {
                    root = x;
                    return true;
                }
            }

            message = $"Не знайдено корінь за {kmax} ітерацій.";
            return false;
        }

        // ====== ТАБУЛЮВАННЯ ======
        static List<(double a, double b)> Tabulate(double xStart, double xEnd, double h)
        {
            var list = new List<(double, double)>();
            if (Math.Abs(h) < 1e-15) return list;

            bool ascend = xEnd >= xStart;
            if (!ascend) h = -Math.Abs(h); else h = Math.Abs(h);

            double xPrev = xStart;
            double fPrev = f(xPrev);
            double epsZero = 1e-14;

            if (Math.Abs(fPrev) <= epsZero)
                list.Add((xPrev, xPrev));

            for (double x = xPrev + h;
                 ascend ? x <= xEnd + 1e-12 : x >= xEnd - 1e-12;
                 x += h)
            {
                double fCurr = f(x);
                if (Math.Abs(fCurr) <= epsZero)
                    list.Add((x, x));
                else if (fPrev * fCurr < 0)
                    list.Add((xPrev, x));

                xPrev = x;
                fPrev = fCurr;
            }

            return list;
        }

        // ====== ОСНОВНЕ МЕНЮ ======
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Виберіть дію:");
            Console.WriteLine("1 - Метод бісекції");
            Console.WriteLine("2 - Метод Ньютона");
            Console.WriteLine("3 - Табулювання інтервалів");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Введіть a, b, Eps:");
                if (!double.TryParse(Console.ReadLine(), out double a) ||
                    !double.TryParse(Console.ReadLine(), out double b) ||
                    !double.TryParse(Console.ReadLine(), out double eps))
                {
                    Console.WriteLine("Невірний ввід."); return;
                }

                bool ok = Bisection(a, b, eps, out double root, out int iters, out string msg);
                Console.WriteLine(ok ? $"Корінь: x = {root}\nІтерацій: {iters}" : $"Помилка: {msg}");
            }
            else if (choice == "2")
            {
                Console.WriteLine("Метод Ньютона. Введіть a, b, Eps, Kmax:");
                if (!double.TryParse(Console.ReadLine(), out double a) ||
                    !double.TryParse(Console.ReadLine(), out double b) ||
                    !double.TryParse(Console.ReadLine(), out double eps) ||
                    !int.TryParse(Console.ReadLine(), out int kmax))
                {
                    Console.WriteLine("Невірний ввід."); return;
                }

                bool ok = NewtonMethod(a, b, eps, kmax, out double root, out int iters, out string msg);
                Console.WriteLine(ok ? $"Корінь: x = {root}\nІтерацій: {iters}" : $"Результат: {msg}");
            }
            else if (choice == "3")
            {
                Console.WriteLine("Табулювання. Введіть xStart, xEnd, крок h:");
                if (!double.TryParse(Console.ReadLine(), out double xStart) ||
                    !double.TryParse(Console.ReadLine(), out double xEnd) ||
                    !double.TryParse(Console.ReadLine(), out double h))
                {
                    Console.WriteLine("Невірний ввід."); return;
                }

                var intervals = Tabulate(xStart, xEnd, h);
                if (intervals.Count == 0)
                {
                    Console.WriteLine("Підінтервалів не знайдено.");
                }
                else
                {
                    Console.WriteLine("Знайдені підінтервали (a,b):");
                    foreach (var t in intervals)
                        Console.WriteLine($"[{t.a}, {t.b}]  f(a)={f(t.a)}  f(b)={f(t.b)}");
                }
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }

            Console.ReadLine();
        }
    }
}
