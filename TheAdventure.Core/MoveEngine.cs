namespace TheAdventure.Core;

// motorul de mutare - aplica slide + merge pentru o directie
public static class MoveEngine
{
    public static MoveResult ApplyMove(Grid<Tile> tabla, Direction directie)
    {
        ArgumentNullException.ThrowIfNull(tabla);

        bool s_aSchimbat = false;
        int puncteAdaugate = 0;

        // parcurg fiecare linie/coloana in functie de directie
        foreach (var linie in EnumerateLines(tabla, directie))
        {
            var (schimbat, puncte) = SlideazaLinie(linie);
            if (schimbat)
                s_aSchimbat = true;
            puncteAdaugate += puncte;
        }

        return new MoveResult(s_aSchimbat, puncteAdaugate);
    }

    // returneaza view-uri liniare peste tabla, cu indexul 0 spre directia de miscare
    public static IEnumerable<LineView<Tile>> EnumerateLines(Grid<Tile> tabla, Direction directie)
    {
        ArgumentNullException.ThrowIfNull(tabla);

        if (directie == Direction.Left)
        {
            for (int r = 0; r < tabla.Rows; r++)
                yield return new LineView<Tile>(tabla, r, 0, 0, 1, tabla.Cols);
        }
        else if (directie == Direction.Right)
        {
            for (int r = 0; r < tabla.Rows; r++)
                yield return new LineView<Tile>(tabla, r, tabla.Cols - 1, 0, -1, tabla.Cols);
        }
        else if (directie == Direction.Up)
        {
            for (int c = 0; c < tabla.Cols; c++)
                yield return new LineView<Tile>(tabla, 0, c, 1, 0, tabla.Rows);
        }
        else if (directie == Direction.Down)
        {
            for (int c = 0; c < tabla.Cols; c++)
                yield return new LineView<Tile>(tabla, tabla.Rows - 1, c, -1, 0, tabla.Rows);
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(directie));
        }
    }

    private static (bool Changed, int ScoreDelta) SlideazaLinie(LineView<Tile> linie)
    {
        int n = linie.Length;

        // copiez valorile originale si o copie de lucru
        int[] original = new int[n];
        int[] lucru = new int[n];

        for (int i = 0; i < n; i++)
        {
            original[i] = linie[i].Value;
            lucru[i]    = linie[i].Value;
        }

        // mut toate tile-urile spre stanga (compactare)
        Compacteaza(lucru);

        // fac merge-urile
        int puncte = 0;
        for (int i = 0; i < n - 1; i++)
        {
            if (lucru[i] != 0 && lucru[i] == lucru[i + 1])
            {
                lucru[i] = lucru[i] * 2;
                puncte += lucru[i];
                lucru[i + 1] = 0;
                i++; // sar peste tile-ul absorbit
            }
        }

        // compactez din nou dupa merge
        Compacteaza(lucru);

        // verific daca ceva s-a schimbat
        bool s_aSchimbat = false;
        for (int i = 0; i < n; i++)
        {
            if (lucru[i] != original[i])
            {
                s_aSchimbat = true;
                break;
            }
        }

        // daca s-a schimbat, scriu valorile noi in tabla
        if (s_aSchimbat)
        {
            for (int i = 0; i < n; i++)
            {
              linie[i] = new Tile(lucru[i]);
            }
        }

        return (s_aSchimbat, puncte);
    }

    // mut toate valorile nenule spre inceputul vectorului
    private static void Compacteaza(int[] linie)
    {
        int pozScriere = 0;
        for (int i = 0; i < linie.Length; i++)
        {
            if (linie[i] == 0)
                continue;

            if (i != pozScriere)
            {
                linie[pozScriere] = linie[i];
                linie[i] = 0;
            }
            pozScriere++;
        }
    }
}
