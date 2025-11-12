using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
   
    static int ObliczNWD(int liczbaA, int liczbaB)
    {
        while (liczbaB != 0)
        {
            int tymczasowa = liczbaB;
            liczbaB = liczbaA % liczbaB;
            liczbaA = tymczasowa;
        }
        return liczbaA;
    }

    public static void Main(string[] args)
    {
        bool czyKontynuowac = true;
        while (czyKontynuowac)
        {
            Console.WriteLine("\n--- START NOWEGO PORÓWNANIA ---");
          
            var uczniowie = new List<(string Imie, int SumaOcen)>();
         
            for (int i = 1; i <= 2; i++)
            {
                Console.WriteLine($"\nUCZEŃ {i}:");
                Console.Write("Podaj Imię: ");
                string imie = Console.ReadLine();
                int suma = 0;
                Console.WriteLine("Wprowadź Oceny (1-6). 0 kończy wprowadzanie.");
                int ocena;
                while (true)
                {
                    Console.Write("Ocena: ");
                    if (int.TryParse(Console.ReadLine(), out ocena) && ocena >= 0)
                    {
                        if (ocena == 0) break;
                        if (ocena >= 1 && ocena <= 6) suma += ocena;
                        else Console.WriteLine("Uwaga: Ocena powinna być w zakresie 1-6.");
                    }
                    else
                    {
                      
                        Console.WriteLine("Błąd odczytu liczby. Spróbuj ponownie.");
                    }
                }
                uczniowie.Add((imie, suma));
            }
        
            var pierwszyUczen = uczniowie[0];
            var drugiUczen = uczniowie[1];
            var posortowani = uczniowie.OrderByDescending(u => u.SumaOcen).ToList();
          
            int nwd = ObliczNWD(pierwszyUczen.SumaOcen, drugiUczen.SumaOcen);
        
            Console.WriteLine("\n================== WYNIK PORÓWNANIA ==================");
            Console.WriteLine($"\nLista Ocen (posortowana):");
            Console.WriteLine($"- {posortowani[0].Imie}: Suma {posortowani[0].SumaOcen}");
            Console.WriteLine($"- {posortowani[1].Imie}: Suma {posortowani[1].SumaOcen}");
            string zwyciezca = pierwszyUczen.SumaOcen > drugiUczen.SumaOcen
                               ? pierwszyUczen.Imie
                               : (drugiUczen.SumaOcen > pierwszyUczen.SumaOcen
                                  ? drugiUczen.Imie
                                  : "REMIS");
            Console.WriteLine($"\nWartość NWD sum ocen: **{nwd}**");
            Console.WriteLine($"Zwycięzca: **{zwyciezca}**");
            Console.WriteLine("====================================================\n");
         
            Console.Write("Chcesz wykonać kolejne porównanie? (T/N): ");
            if (Console.ReadLine().ToUpper() != "T")
            {
                czyKontynuowac = false;
                Console.WriteLine("Zakończenie działania programu.");
            }
        }
    }
}