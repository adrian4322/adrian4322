namespace TheAdventure.Core;

// un view 1D peste o linie sau coloana din Grid
// folosit ca sa pot reutiliza codul de slide pentru toate 4 directii
public readonly struct LineView<T> where T : struct, IEquatable<T>
{
    private readonly Grid<T> _tabla;
    private readonly int _randStart;
    private readonly int _colStart;
    private readonly int _deltaRand; // cat sa cresc randul la fiecare pas
    private readonly int _deltaCol;  // cat sa cresc coloana la fiecare pas

    public int Length { get; }

    public LineView(Grid<T> tabla, int randStart, int colStart, int deltaRand, int deltaCol, int lungime)
    {
        ArgumentNullException.ThrowIfNull(tabla);
        _tabla     = tabla;
        _randStart = randStart;
        _colStart  = colStart;
        _deltaRand = deltaRand;
        _deltaCol  = deltaCol;
        Length     = lungime;
    }

    // indexez linia: elementul k e la pozitia (randStart + k*deltaRand, colStart + k*deltaCol)
    public T this[int k]
    {
      get
      {
        return _tabla[_randStart + k * _deltaRand, _colStart + k * _deltaCol];
      }
      set
      {
          _tabla[_randStart + k * _deltaRand, _colStart + k * _deltaCol] = value;
      }
    }
}
