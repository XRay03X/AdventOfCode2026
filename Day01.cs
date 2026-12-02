using System;
using System.IO;
using System.Linq;
namespace adventofcode;

public class Day01
{
 public static void Megoldas()
    {
        StreamReader be_file=new StreamReader("input/input.txt");
        List<int> szamok = new List<int>();
        while (!be_file.EndOfStream)
        {
            string sor=be_file.ReadLine();
            szamok.Add(int.Parse(sor));
        }
        be_file.Close();

        var gyakorisag = szamok
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3);

        int eredmeny = 1;

        foreach (var csoport in gyakorisag)
        {
            Console.WriteLine(csoport.Key + " - " + csoport.Count() + " db");
            eredmeny *= csoport.Key;
        }

        Console.WriteLine("Eredmény: " + eredmeny);
    }
    public static void MegoldasPart2()
    {
        List<int> szamok = new List<int>();

        StreamReader be_file = new StreamReader("input/input.txt");

        while (!be_file.EndOfStream)
        {
            string sor = be_file.ReadLine();
            szamok.Add(int.Parse(sor));
        }

        be_file.Close();

        var gyakorisag = szamok
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .Take(3);

        int eredmeny = 1;

        foreach (var csoport in gyakorisag)
        {
            Console.WriteLine($"{csoport.Key} - {csoport.Count()} db");
            eredmeny *= csoport.Key;
        }

        Console.WriteLine("Eredmény: " + eredmeny);
    }
}