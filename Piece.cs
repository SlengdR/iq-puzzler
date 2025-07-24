using Spectre.Console;

public struct Piece
{
    public int Width, Height;
    public uint Tiles;
    public Color Display;
    public bool IsSymmetric;

    public Piece(int width, int height, Color display, bool isSymmetric, bool[] tiles)
    {
        if (width * height != tiles.Length)
        {
            throw new InvalidProgramException();
        }

        Width = width;
        Height = height;
        Tiles = default;

        for (var i = 0; i < tiles.Length; i++)
        {
            if (tiles[i])
                Tiles |= 1u << i;
        }
        Display = display;
        IsSymmetric = isSymmetric;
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