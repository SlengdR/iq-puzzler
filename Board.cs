public class Board
{
    public int Width { get; set; }
    public int Height { get; set; }
    public bool[] Tiles { get; set; }

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
        Tiles = new bool[Width * Height];
    }

    public bool this[int x, int y]
    {
        get => Tiles[x + y * Width];
        set => Tiles[x + y * Width] = value;
    }

    public override string ToString()
    {
        var result = "";
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                result += this[x, y] ? "# " : "· ";
            }
            result += "\n";
        }
        return result;
    }

    public bool TryAddPiece(Piece piece, int x, int y, PieceTransform transform)
    {
        var extents = transform.GetExtents(piece);
        if (x + extents.Width > Width || y + extents.Height > Height)
        {
            return false;
        }

        for (int pieceY = 0; pieceY < extents.Height; pieceY++)
        {
            for (int pieceX = 0; pieceX < extents.Width; pieceX++)
            {
                var local = transform.GetLocalPosition(piece, pieceX, pieceY);
                if (this[pieceX + x, pieceY + y] && piece[local.X, local.Y])
                {
                    return false;
                }
            }
        }
        for (int pieceY = 0; pieceY < extents.Height; pieceY++)
        {
            for (int pieceX = 0; pieceX < extents.Width; pieceX++)
            {
                var local = transform.GetLocalPosition(piece, pieceX, pieceY);
                this[pieceX + x, pieceY + y] |= piece[local.X, local.Y];
            }
        }
        return true;
    }
}