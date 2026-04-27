using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] sorok = File.ReadAllLines("beosztas.txt");

        int bejegyzesekSzama = sorok.Length / 4;
        Console.WriteLine("2. feladat");
        Console.WriteLine($"A fájlban {bejegyzesekSzama} bejegyzés van.");

        // Adatszerkezet
        List<Bejegyzes> lista = new List<Bejegyzes>();

        for (int i = 0; i < sorok.Length; i += 4)
        {
            lista.Add(new Bejegyzes
            {
                Tanar = sorok[i],
                Tantargy = sorok[i + 1],
                Osztaly = sorok[i + 2],
                Oraszam = int.Parse(sorok[i + 3])
            });
        }

        // 3. feladat – összes óraszám
        int osszOraszam = lista.Sum(x => x.Oraszam);

        Console.WriteLine("\n3. feladat");
        Console.WriteLine($"Az iskolában a heti összóraszám: {osszOraszam}");

        // 4. feladat – tanár óraszáma
        Console.WriteLine("\n4. feladat");
        Console.Write("Adjon meg egy tanárnevet: ");
        string tanarNev = Console.ReadLine();

        int tanarOraszam = lista
            .Where(x => x.Tanar == tanarNev)
            .Sum(x => x.Oraszam);

        Console.WriteLine($"A tanár heti óraszáma: {tanarOraszam}");

        // 6. feladat – csoportbontás
        Console.WriteLine("\n6. feladat");
        Console.Write("Osztály: ");
        string osztaly = Console.ReadLine();

        Console.Write("Tantárgy: ");
        string tantargy = Console.ReadLine();

        int db = lista.Count(x =>
            x.Osztaly == osztaly && x.Tantargy == tantargy);

        if (db > 1)
            Console.WriteLine("Csoportbontásban tanulják.");
        else
            Console.WriteLine("Osztályszinten tanulják.");

        // 7. feladat – tanárok száma
        Console.WriteLine("\n7. feladat");

        int tanarokSzama = lista
            .Select(x => x.Tanar)
            .Distinct()
            .Count();

        Console.WriteLine($"Az iskolában {tanarokSzama} tanár tanít.");
    }
}

class Bejegyzes
{
    public string Tanar { get; set; }
    public string Tantargy { get; set; }
    public string Osztaly { get; set; }
    public int Oraszam { get; set; }
}