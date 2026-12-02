namespace adventofcode;

public class Day02
{
    public static void Megoldas()
    {
        string szinek = "roygbv";

        string[] peldak = { "obbvb", "roygbv", "vbgyor", "vvvvvv" };

        foreach (string program in peldak)
        {
            int pozicio = 0;
            int tavolsag = 0;

            foreach (char utasitas in program)
            {
                int kovetkezo = szinek.IndexOf(utasitas);

                int lepes = kovetkezo - pozicio;

                if (lepes <= 0)
                {
                    lepes += 6;
                }

                tavolsag += lepes;
                pozicio = kovetkezo;
            }

            Console.WriteLine(program + " -> " + tavolsag);
        }

        Console.WriteLine();

        StreamReader be_file = new StreamReader("input/inputday2.txt");

        string sajatProgram = be_file.ReadLine();

        be_file.Close();

        int aktualisPozicio = 0;
        int osszesTavolsag = 0;

        foreach (char utasitas in sajatProgram)
        {
            int kovetkezo = szinek.IndexOf(utasitas);

            int lepes = kovetkezo - aktualisPozicio;

            if (lepes <= 0)
            {
                lepes += 6;
            }

            osszesTavolsag += lepes;
            aktualisPozicio = kovetkezo;
        }

        Console.WriteLine("Saját eredmény: " + osszesTavolsag);
    }
    public static void MegoldasPart2()
    {
        string szinek = "roygbv";

        string[] peldak = {
            "rybryb",
            "vrvbvg",
            "groovyyoyo",
            "roygbvroygbvroygbv"
        };

        foreach (string program in peldak)
        {
            int[] darabok = new int[6];

            foreach (char c in program)
            {
                darabok[szinek.IndexOf(c)]++;
            }

            int pozicio = 0;
            int tavolsag = 0;

            for (int i = 0; i < program.Length; i++)
            {
                for (int j = 6; j >= 1; j--)
                {
                    int kovetkezo = (pozicio + j) % 6;

                    if (darabok[kovetkezo] > 0)
                    {
                        darabok[kovetkezo]--;
                        tavolsag += j;
                        pozicio = kovetkezo;
                        break;
                    }
                }
            }

            Console.WriteLine(program + " -> " + tavolsag);
        }

        Console.WriteLine();

        StreamReader be_file = new StreamReader("input/inputday2.txt");
        string sajatProgram = be_file.ReadLine();
        be_file.Close();

        int[] sajatDarabok = new int[6];

        foreach (char c in sajatProgram)
        {
            sajatDarabok[szinek.IndexOf(c)]++;
        }

        int aktualisPozicio = 0;
        int osszesTavolsag = 0;

        for (int i = 0; i < sajatProgram.Length; i++)
        {
            for (int j = 6; j >= 1; j--)
            {
                int kovetkezo = (aktualisPozicio + j) % 6;

                if (sajatDarabok[kovetkezo] > 0)
                {
                    sajatDarabok[kovetkezo]--;
                    osszesTavolsag += j;
                    aktualisPozicio = kovetkezo;
                    break;
                }
            }
        }

        Console.WriteLine("Saját eredmény: " + osszesTavolsag);
    }
    
}