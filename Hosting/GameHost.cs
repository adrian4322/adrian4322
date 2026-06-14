using Silk.NET.SDL;
using TheAdventure.Core;
using TheAdventure.Rendering;
using Palette = TheAdventure.Rendering.Palette;

namespace TheAdventure.Hosting;

// clasa care se ocupa de loop-ul principal si de randare
internal sealed class GameHost : IDisposable
{
    public const int DimensiuneFereastra = 800;

    // pozitii si dimensiuni pentru layout
    private const int HeaderY         = 30;
    private const int TablaX          = 80;
    private const int TablaY          = 150;
    private const int TablaPixeli     = 640;
    private const int GolDintreCelule = 12;
    private const int DimensiuneCelula = (TablaPixeli - (Game.BoardSize + 1) * GolDintreCelule) / Game.BoardSize;

    private readonly Sdl _sdl;
    private readonly SdlRenderer _renderer;

    private Game _joc;
    private bool _iesire;
    private bool _disposed;

    public GameHost(Sdl sdl)
    {
        ArgumentNullException.ThrowIfNull(sdl);
        _sdl = sdl;
        // pornesc un joc nou, dar pastrez cel mai bun scor salvat anterior
        _joc = new Game(ScorStore.Incarca());
        _renderer = new SdlRenderer(sdl, "2048 - The Adventure", DimensiuneFereastra, DimensiuneFereastra);
    }

    // ruleaza loop-ul principal pe thread-ul apelant
    public void Run()
    {
        var eveniment = new Event();
        while (!_iesire)
        {
            // procesez toate evenimentele din coada
            while (_sdl.PollEvent(ref eveniment) != 0)
            {
                GestioneazaEveniment(eveniment);
            }
            Randeaza();
            _sdl.Delay(1);
        }
    }

    private void GestioneazaEveniment(Event ev)
    {
        switch ((EventType)ev.Type)
        {
            case EventType.Quit:
                _iesire = true;
                break;

            case EventType.Keydown:
                var tasta = (KeyCode)ev.Key.Keysym.Scancode;
                var comanda = InputMapper.Map(tasta);
                if (comanda is not null)
                    GestioneazaComanda(comanda);
                break;
        }
    }

    private void GestioneazaComanda(Command comanda)
    {
        switch (comanda)
        {
            case MoveCommand mutare:
                // dupa o mutare valida salvez cel mai bun scor pe disc
                if (_joc.TryMove(mutare.Direction))
                    ScorStore.Salveaza(_joc.BestScore);
                break;

            case ResetCommand:
                _joc.Reset();
                break;

            case ContinueCommand:
                _joc.Continue();
                break;

            case QuitCommand:
                _iesire = true;
                break;
        }
    }

    private void Randeaza()
    {
        _renderer.Clear(Palette.Background);
        RandeazaAntet();
        RandeazaTabla();
        RandeazaOverlay();
        _renderer.Present();
    }

    private void RandeazaAntet()
    {
        BitmapFont.DrawText(_renderer, 40, HeaderY, 8, "2048", Palette.HeaderLabel);

        RandeazaCasutaScor(460, HeaderY, 150, 80, "SCORE", _joc.Score);
        RandeazaCasutaScor(620, HeaderY, 150, 80, "BEST",  _joc.BestScore);

        // mesajul de hint depinde de starea jocului
        string hint;
        if (_joc.State == GameState.Won)
            hint = "ENTER TO CONTINUE   R RESTART   ESC QUIT";
        else if (_joc.State == GameState.Lost)
            hint = "R RESTART   ESC QUIT";
        else
            hint = "ARROWS OR WASD TO MOVE   R RESTART   ESC QUIT";

        var latimeHint = BitmapFont.Measure(hint, 2);
        BitmapFont.DrawText(_renderer, (DimensiuneFereastra - latimeHint) / 2, 125, 2, hint, Palette.HeaderLabel);
    }

    private void RandeazaCasutaScor(int x, int y, int latime, int inaltime, string eticheta, int valoare)
    {
        _renderer.FillRect(x, y, latime, inaltime, Palette.ScoreBoxBg);

        var latimeEticheta = BitmapFont.Measure(eticheta, 2);
        BitmapFont.DrawText(_renderer, x + (latime - latimeEticheta) / 2, y + 10, 2, eticheta, Palette.ScoreBoxLabel);

        var textValoare = valoare.ToString();

        // aleg scala textului in functie de cat de mare e numarul
        int scala;
        if (valoare < 1000)
            scala = 5;
        else if (valoare < 100000)
            scala = 4;
        else
            scala = 3;

        var latimeValoare = BitmapFont.Measure(textValoare, scala);
        BitmapFont.DrawText(_renderer, x + (latime - latimeValoare) / 2, y + 35, scala, textValoare, Palette.ScoreBoxValue);
    }

    private void RandeazaTabla()
    {
        _renderer.FillRect(TablaX, TablaY, TablaPixeli, TablaPixeli, Palette.BoardBackground);

        for (int r = 0; r < Game.BoardSize; r++)
        {
            for (int c = 0; c < Game.BoardSize; c++)
            {
                int cx = TablaX + GolDintreCelule + c * (DimensiuneCelula + GolDintreCelule);
                int cy = TablaY + GolDintreCelule + r * (DimensiuneCelula + GolDintreCelule);
                RandeazaCelula(cx, cy, _joc.Board[r, c]);
            }
        }
    }

    private void RandeazaCelula(int x, int y, Tile tile)
    {
        if (tile.IsEmpty)
        {
            _renderer.FillRect(x, y, DimensiuneCelula, DimensiuneCelula, Palette.EmptyCell);
            return;
        }

        var (culoareFundal, culoareText) = Palette.ForTile(tile.Value);
        _renderer.FillRect(x, y, DimensiuneCelula, DimensiuneCelula, culoareFundal);

        string text = tile.Value.ToString();
        int scala = ScalaTextPentruValoare(tile.Value);

        int latimeText = BitmapFont.Measure(text, scala);
        int inaltimeText = BitmapFont.LineHeight(scala);

        // centrez textul in celula
        int tx = x + (DimensiuneCelula - latimeText) / 2;
        int ty = y + (DimensiuneCelula - inaltimeText) / 2;

        BitmapFont.DrawText(_renderer, tx, ty, scala, text, culoareText);
    }

    // scala fontului depinde de numarul de cifre
    private static int ScalaTextPentruValoare(int valoare)
    {
        if (valoare < 10)    return 14;
        if (valoare < 100)   return 11;
        if (valoare < 1000)  return 8;
        if (valoare < 10000) return 6;
        return 5;
    }

    private void RandeazaOverlay()
    {
        // nu afisez nimic daca jocul e in desfasurare
        if (_joc.State == GameState.Playing) return;

        var culoareOverlay = _joc.State == GameState.Won ? Palette.WinOverlay : Palette.LoseOverlay;
        _renderer.FillRect(TablaX, TablaY, TablaPixeli, TablaPixeli, culoareOverlay);

        string banner = _joc.State == GameState.Won ? "YOU WIN!" : "GAME OVER";
        const int scalaBanner = 10;

        int latimeBanner  = BitmapFont.Measure(banner, scalaBanner);
        int inaltimeBanner = BitmapFont.LineHeight(scalaBanner);

        int bx = TablaX + (TablaPixeli - latimeBanner) / 2;
        int by = TablaY + (TablaPixeli - inaltimeBanner) / 2 - 30;

        BitmapFont.DrawText(_renderer, bx, by, scalaBanner, banner, Palette.HeaderLabel);

        string hint = _joc.State == GameState.Won
            ? "ENTER TO CONTINUE   R RESTART"
            : "PRESS R TO RESTART";

        const int scalaHint = 3;
        int latimeHint = BitmapFont.Measure(hint, scalaHint);
        BitmapFont.DrawText(_renderer,
            TablaX + (TablaPixeli - latimeHint) / 2,
            by + inaltimeBanner + 30,
            scalaHint, hint, Palette.HeaderLabel);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _renderer.Dispose();
    }
}
