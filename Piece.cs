using Spectre.Console;

public enum Symmetry
{
    None,
    Mirror,
    Rotational,
}

public struct Piece
{
    public int Width, Height;
    public uint Tiles;
    public int LineLength;
    public Color Display;
    public Symmetry Symmetry;

    public Piece(int width, int height, int lineLength, Color display, Symmetry symmetry, bool[] tiles)
    {
        if (width * height != tiles.Length)
        {
            throw new InvalidProgramException();
        }

        Width = width;
        Height = height;
        LineLength = lineLength;
        Tiles = default;

        for (var i = 0; i < tiles.Length; i++)
        {
            if (tiles[i])
                Tiles |= 1u << i;
        }
        Display = display;
        Symmetry = symmetry;
    }

    public bool this[int x, int y] => (Tiles & 1u << x + y * Width) != 0;

    public override string ToString()
    {
        var result = "";
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                result += this[x, y] ? $"[{Display}]#[/] " : "· ";
            }
            result += "\n";
        }
        return result;
    }
}