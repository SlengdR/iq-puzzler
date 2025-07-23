public class Board
{
    public int Width { get; set; }
    public int Height { get; set; }
    public bool[] Tiles { get; set; }
    public char[] Pieces { get; set; }

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
        Tiles = new bool[Width * Height];
        Pieces = new char[Width * Height];
        for (int i = 0; i < Pieces.Length; i++)
        {
            Pieces[i] = '·';
        }
    }

    public bool this[int x, int y]
    {
        get => Tiles[x + y * Width];
        set => Tiles[x + y * Width] = value;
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
            result += $"{Pieces[i]} ";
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
                if (piece[local.X, local.Y])
                {
                    this[pieceX + x, pieceY + y] = true;
                    Pieces[pieceX + x + (pieceY + y) * Width] = piece.Look;
                }
            }
        }
        return true;
    }
}