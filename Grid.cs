namespace TheAdventure;

public sealed class Grid<T>
{
    private readonly T[] _cells;

    public Grid(int rows, int columns, T defaultValue = default!)
    {
        if (rows <= 0 || columns <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rows));
        }

        Rows = rows;
        Columns = columns;
        _cells = new T[rows * columns];
        if (!Equals(defaultValue, default(T)))
        {
            Array.Fill(_cells, defaultValue);
        }
    }

    public int Rows { get; }

    public int Columns { get; }

    public T this[int row, int column]
    {
        get => _cells[row * Columns + column];
        set => _cells[row * Columns + column] = value;
    }

    public IEnumerable<T> GetRow(int row)
    {
        for (var column = 0; column < Columns; column++)
        {
            yield return this[row, column];
        }
    }

    public void Clear(T value = default!)
    {
        Array.Fill(_cells, value);
    }
}
