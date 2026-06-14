namespace TheAdventure.Hosting;

// salveaza cel mai bun scor intr-un fisier text simplu, ca sa ramana intre rulari
internal static class ScorStore
{
    private static readonly string Cale =
        Path.Combine(AppContext.BaseDirectory, "highscore.txt");

    public static int Incarca()
    {
        try
        {
            if (File.Exists(Cale))
            {
                string text = File.ReadAllText(Cale);
                if (int.TryParse(text, out int scor) && scor >= 0)
                    return scor;
            }
        }
        catch (IOException)
        {
            // daca nu pot citi fisierul, pornesc de la 0
        }

        return 0;
    }

    public static void Salveaza(int scor)
    {
        try
        {
            File.WriteAllText(Cale, scor.ToString());
        }
        catch (IOException)
        {
            // daca scrierea esueaza, nu opresc jocul
        }
    }
}
