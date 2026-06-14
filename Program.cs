using Silk.NET.SDL;
using TheAdventure.Hosting;

namespace TheAdventure;

public static class Program
{
    public static int Main()
    {
        try
        {
            return PornesteJocul();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Jocul s-a oprit neasteptat:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine();
            Console.Error.WriteLine(ex);
            AsteaptaInchidere();
            return 1;
        }
    }

    private static int PornesteJocul()
    {
        var sdl = new Sdl(new SdlContext());

        int rezultatInit = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (rezultatInit < 0)
        {
            var ex = sdl.GetErrorAsException();
            Console.Error.WriteLine($"SDL nu a putut fi initializat: {ex?.Message ?? "eroare necunoscuta"}.");
            AsteaptaInchidere();
            return 1;
        }

        try
        {
            using var host = new GameHost(sdl);
            host.Run();
            return 0;
        }
        finally
        {
            sdl.Quit();
        }
    }

    private static void AsteaptaInchidere()
    {
        Console.Error.WriteLine();
        Console.Error.WriteLine("Apasa Enter pentru a inchide...");
        Console.ReadLine();
    }
}
