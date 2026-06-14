namespace TheAdventure.Core;

// clasa care tine tabla de joc ca un vector 1D
public sealed class Grid<T> where T : struct, IEquatable<T>
{
    private readonly T[] date; // datele efective, row-major
    public int Rows { get; }
    public int Cols { get; }

    public Grid(int randuri, int coloane)
    {
      if (randuri <= 0) throw new ArgumentOutOfRangeException(nameof(randuri));
        if (coloane <= 0) throw new ArgumentOutOfRangeException(nameof(coloane));
        Rows = randuri;
        Cols = coloane;
        date = new T[randuri * coloane];
    }

    // indexer - convertesc (rand, col) la pozitie in vector
    public T this[int rand, int col]
    {
      get
      {
        return date[rand * Cols + col];
      }
      set
      {
          date[rand * Cols + col] = value;
      }
    }

    // parcurg toate celulele si returnez (rand, coloana, valoare)
    public IEnumerable<(int Row, int Col, T Value)> Cells
    {
        get
        {
            for (int r = 0; r < Rows; r++)
            {
              for (int c = 0; c < Cols; c++)
              {
                    yield return (r, c, date[r * Cols + c]);
              }
            }
        }
    }
}
