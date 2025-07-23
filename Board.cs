public class Board
{
    private const int MaxPieces = 12;

    public int Width { get; set; }
    public int Height { get; set; }
    public bool[] Occupancy { get; set; }
    public char[] Display { get; set; }
    public ulong Hash { get; set; }

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
        Occupancy = new bool[Width * Height];
        Display = new char[Width * Height];
        for (int i = 0; i < Display.Length; i++)
        {
            Display[i] = '·';
        }
    }

    public bool this[int x, int y]
    {
        get => Occupancy[x + y * Width];
        set
        {
            Occupancy[x + y * Width] = value;
            if (value)
            {
                Hash |= 1ul << 12 + x + y * Width;
            }
            else
            {
                Hash &= ~(1ul << 12 + x + y * Width);
            }
        }
    }

    public override string ToString()
    {
        var result = "";
        for (int i = 0; i < Width * Height; i++)
        {
            if (i % Width == 0)
            {
                result += "\n";
            }
            result += $"{Display[i]} ";
        }
        result += $"\nHash: {Hash}";
        return result;
    }

    public bool TryAddPiece(Piece piece, int x, int y, PieceTransform transform, int pieceIndex)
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
                if (piece[local.X, local.Y])
                {
                    this[pieceX + x, pieceY + y] = true;
                    Display[pieceX + x + (pieceY + y) * Width] = piece.Display;
                }
            }
        }

        if (pieceIndex >= MaxPieces)
            throw new InvalidProgramException();

        Hash |= 1ul << pieceIndex;
        return true;
    }
}