public class Piece
{
    public int Width { get; set; }
    public int Height { get; set; }
    public bool[] Tiles { get; set; }
    public char Display { get; set; }

    public Piece(int width, int height, char look, bool[] tiles)
    {
        Width = width;
        Height = height;
        Tiles = tiles;
        Display = look;
        if (Width * Height != Tiles.Length)
        {
            throw new InvalidProgramException();
        }
    }

    public bool this[int x, int y] => Tiles[x + y * Width];

    public override string ToString()
    {
        var result = "";
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                result += this[x, y] ? $"{Display} " : "· ";
            }
            result += "\n";
        }
        return result;
    }
}