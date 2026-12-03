namespace adventofcode;

public class Day03
{
    public static void Megoldas()
    {
        List<string> terkep = new List<string>();

        StreamReader be_file = new StreamReader("input/day03.txt");

        while (!be_file.EndOfStream)
        {
            string sor = be_file.ReadLine();
            terkep.Add(sor);
        }

        be_file.Close();

        int sorok = terkep.Count;
        int oszlopok = terkep[0].Length;

        int darab = 0;

        for (int i = 0; i < sorok; i++)
        {
            for (int j = 0; j < oszlopok; j++)
            {
                if (terkep[i][j] == '#')
                {
                    for (int meret = 1; i + meret < sorok && j + meret < oszlopok; meret++)
                    {
                        if (terkep[i][j + meret] == '#' &&
                            terkep[i + meret][j] == '#' &&
                            terkep[i + meret][j + meret] == '#')
                        {
                            darab++;
                        }
                    }
                }
            }
        }

        Console.WriteLine("Négyzetek száma: " + darab);
    }
    public static void MegoldasPart2()
    {
        List<(int x, int y)> fak = new List<(int x, int y)>();

        StreamReader be_file = new StreamReader("input/day03.txt");

        int y = 0;

        while (!be_file.EndOfStream)
        {
            string sor = be_file.ReadLine();

            for (int x = 0; x < sor.Length; x++)
            {
                if (sor[x] == '#')
                {
                    fak.Add((x, y));
                }
            }

            y++;
        }

        be_file.Close();

        HashSet<(int x, int y)> poziciok = new HashSet<(int x, int y)>(fak);

        long darab = 0;

        for (int i = 0; i < fak.Count; i++)
        {
            for (int j = i + 1; j < fak.Count; j++)
            {
                int dx = fak[j].x - fak[i].x;
                int dy = fak[j].y - fak[i].y;

                int x3 = fak[i].x - dy;
                int y3 = fak[i].y + dx;

                int x4 = fak[j].x - dy;
                int y4 = fak[j].y + dx;

                if (poziciok.Contains((x3, y3)) &&
                    poziciok.Contains((x4, y4)))
                {
                    darab++;
                }

                x3 = fak[i].x + dy;
                y3 = fak[i].y - dx;

                x4 = fak[j].x + dy;
                y4 = fak[j].y - dx;

                if (poziciok.Contains((x3, y3)) &&
                    poziciok.Contains((x4, y4)))
                {
                    darab++;
                }
            }
        }

        Console.WriteLine("Négyzetek száma: " + darab / 4);
    }
}