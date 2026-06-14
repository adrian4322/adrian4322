namespace TheAdventure.Core;

// clasa principala care gestioneaza starea jocului 2048
public sealed class Game
{
    public const int BoardSize = 4;
    public const int WinTile = 2048;

    private readonly Random _rng = new Random();
    private bool _amCastigat; // daca playerul a apasat enter dupa win
    private GameState _stareJoc;
    private int _puncte;
    private int _celMaiBunScor;

    public Grid<Tile> Board { get; private set; }
    public GameState State => _stareJoc;
    public int Score => _puncte;
    public int BestScore => _celMaiBunScor;

    // constructor pentru joc nou; primeste cel mai bun scor salvat anterior
    public Game(int celMaiBunScorAnterior = 0)
    {
        if (celMaiBunScorAnterior < 0)
            throw new ArgumentOutOfRangeException(nameof(celMaiBunScorAnterior));

        _celMaiBunScor = celMaiBunScorAnterior;
        Board = new Grid<Tile>(BoardSize, BoardSize);
        _stareJoc = GameState.Playing;

        // la inceput pun 2 tile-uri random pe tabla
        SpawnTileRandom();
        SpawnTileRandom();
    }

    public bool TryMove(Direction directie)
    {
        // nu poti muta daca ai pierdut
        if (_stareJoc == GameState.Lost) return false;

        var rezultat = MoveEngine.ApplyMove(Board, directie);

        // daca tabla nu s-a schimbat, mutarea nu e valida
        if (!rezultat.BoardChanged) return false;

        _puncte += rezultat.ScoreDelta;

        // actualizeaza cel mai bun scor daca e cazul
        if (_puncte > _celMaiBunScor)
            _celMaiBunScor = _puncte;

        SpawnTileRandom();
        _stareJoc = CalculeazaStarea();
        return true;
    }

    public void Reset()
    {
        Board = new Grid<Tile>(BoardSize, BoardSize);
        _puncte = 0;
        _amCastigat = false;
        _stareJoc = GameState.Playing;
        SpawnTileRandom();
        SpawnTileRandom();
    }

    // dupa ce jucatorul castiga, poate continua jocul daca apasa Enter
    public void Continue()
    {
        if (_stareJoc == GameState.Won)
        {
            _amCastigat = true;
            _stareJoc = CalculeazaStarea();
        }
    }

    private GameState CalculeazaStarea()
    {
        // daca exista un tile >= 2048 si nu am confirmat inca, jocul e castigat
        if (!_amCastigat && Board.Cells.Any(celula => celula.Value.Value >= WinTile))
            return GameState.Won;

        if (AmPierdut())
            return GameState.Lost;

        return GameState.Playing;
    }

    private bool AmPierdut()
    {
        // cat timp exista o celula goala mai sunt mutari posibile
        if (Board.Cells.Any(celula => celula.Value.IsEmpty))
            return false;

        // daca nu sunt celule goale, verific daca mai sunt mutari posibile
        for (int r = 0; r < Board.Rows; r++)
        {
            for (int c = 0; c < Board.Cols; c++)
            {
                int val = Board[r, c].Value;

                // verific vecinul din dreapta
                if (c + 1 < Board.Cols && Board[r, c + 1].Value == val)
                    return false;

                // verific vecinul de jos
                if (r + 1 < Board.Rows && Board[r + 1, c].Value == val)
                    return false;
            }
        }

        return true;
    }

    private void SpawnTileRandom()
    {
        // colectez toate celulele goale folosind LINQ
        var celuleGoale = Board.Cells
            .Where(celula => celula.Value.IsEmpty)
            .Select(celula => (celula.Row, celula.Col))
            .ToList();

        if (celuleGoale.Count == 0) return;

        // aleg o celula random
        int index = _rng.Next(celuleGoale.Count);
        var (rand, col) = celuleGoale[index];

        // 90% sansa sa fie 2, 10% sansa sa fie 4
        int valoare = _rng.NextDouble() < 0.9 ? 2 : 4;
        Board[rand, col] = new Tile(valoare);
    }
}
