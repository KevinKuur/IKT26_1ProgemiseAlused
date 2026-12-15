using System;

namespace GeomeetriaKalkulaator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool toota = true;

            while (toota)
            {
                Console.Clear();
                Console.WriteLine("=== GEOMEETRIALISTE KUJUNDITE KALKULAATOR ===");
                Console.WriteLine("Vali kujund:");
                Console.WriteLine("1. Ruut");
                Console.WriteLine("2. Ristkülik");
                Console.WriteLine("3. Ring");
                Console.WriteLine("4. Kolmnurk (täisnurkne / üldine pindala)");
                Console.WriteLine("0. Välju");
                Console.Write("\nSinu valik: ");

                string valik = Console.ReadLine();
                Console.WriteLine();

                switch (valik)
                {
                    case "1":
                        ArvutaRuut();
                        break;
                    case "2":
                        ArvutaRistkulik();
                        break;
                    case "3":
                        ArvutaRing();
                        break;
                    case "4":
                        ArvutaKolmnurk();
                        break;
                    case "0":
                        toota = false;
                        Console.WriteLine("Programm suletakse...");
                        break;
                    default:
                        Console.WriteLine("Vigane valik! Proovi uuesti.");
                        break;
                }

                if (toota)
                {
                    Console.WriteLine("\nVajuta suvalist klahvi, et naasta menüüsse...");
                    Console.ReadKey();
                }
            }
        }

        static void ArvutaRuut()
        {
            Console.WriteLine("--- RUUT ---");
            Console.Write("Sisesta külje pikkus (a): ");
            if (double.TryParse(Console.ReadLine(), out double a) && a > 0)
            {
                // Valemid: S = a * a (või Math.Pow(a, 2)), P = 4 * a
                double pindala = Math.Pow(a, 2);
                double umbermoot = 4 * a;

                Console.WriteLine($"Pindala (S): {pindala:F2}");
                Console.WriteLine($"Ümbermõõt (P): {umbermoot:F2}");
            }
            else
            {
                Console.WriteLine("Viga: Palun sisesta positiivne arv!");
            }
        }

        static void ArvutaRistkulik()
        {
            Console.WriteLine("--- RISTKÜLIK ---");
            Console.Write("Sisesta pikkus (a): ");
            bool aOk = double.TryParse(Console.ReadLine(), out double a);

            Console.Write("Sisesta laius (b): ");
            bool bOk = double.TryParse(Console.ReadLine(), out double b);

            if (aOk && bOk && a > 0 && b > 0)
            {
                // Valemid: S = a * b, P = 2 * (a + b)
                double pindala = a * b;
                double umbermoot = 2 * (a + b);

                Console.WriteLine($"Pindala (S): {pindala:F2}");
                Console.WriteLine($"Ümbermõõt (P): {umbermoot:F2}");
            }
            else
            {
                Console.WriteLine("Viga: Mõlemad küljed peavad olema positiivsed arvud!");
            }
            string mark;
            if (row == column || row + column <= +1)
            {
                mark = "*";
            }
            else
            {
                mark = "*";
            }
            Console.Write(mark);
        }
        Console.WriteLine()
        }

        static void ArvutaRing()
        {
            Console.WriteLine("--- RING ---");
            Console.Write("Sisesta raadius (r): ");
            if (double.TryParse(Console.ReadLine(), out double r) && r > 0)
            {
                // Valemid: S = π * r², C = 2 * π * r
                double pindala = Math.PI * Math.Pow(r, 2);
                double umbermoot = 2 * Math.PI * r;

                Console.WriteLine($"Pindala (S): {pindala:F2}");
                Console.WriteLine($"Ümbermõõt (C): {umbermoot:F2}");
            }
            else
            {
                Console.WriteLine("Viga: Raadius peab olema positiivne arv!");
            }
        }

        static void ArvutaKolmnurk()
        {
            Console.WriteLine("--- KOLMNURK ---");
            Console.Write("Sisesta alus (a): ");
            bool aOk = double.TryParse(Console.ReadLine(), out double a);

            Console.Write("Sisesta kõrgus (h): ");
            bool hOk = double.TryParse(Console.ReadLine(), out double h);

            Console.Write("Sisesta külg b (ümbermõõdu jaoks): ");
            bool bOk = double.TryParse(Console.ReadLine(), out double b);

            Console.Write("Sisesta külg c (ümbermõõdu jaoks): ");
            bool cOk = double.TryParse(Console.ReadLine(), out double c);

            if (aOk && hOk && bOk && cOk && a > 0 && h > 0 && b > 0 && c > 0)
            {
                // Kontrollime, kas selline kolmnurk saab üldse eksisteerida
                if (a + b > c && a + c > b && b + c > a)
                {
                    // Valemid: S = (a * h) / 2, P = a + b + c
                    double pindala = (a * h) / 2;
                    double umbermoot = a + b + c;

                    Console.WriteLine($"Pindala (S): {pindala:F2}");
                    Console.WriteLine($"Ümbermõõt (P): {umbermoot:F2}");
                }
                else
                {
                    Console.WriteLine("Viga: Selliste küljepikkustega kolmnurka ei saa moodustada!");
                }
            }
            else
            {
                Console.WriteLine("Viga: Kõik sisestatud mõõdud peavad olema positiivsed arvud!");
            }
        }
    }
}