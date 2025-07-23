public struct PiecesList
{
    public struct Element
    {
        public Piece Piece;
        public int X, Y;
        public PieceTransform Transform;
    }

    private Element
        _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11;

    public const int Capacity = 12;
    public int Count { get; private set; }

    public Element this[int index] => ElementAt(index);

    public void Add(Element element)
    {
        if (Count >= Capacity)
            throw new InvalidOperationException();

        ElementAt(Count) = element;
        Count++;
    }

    public unsafe ref Element ElementAt(int index)
    {
        fixed (void* ptr = &_0)
        {
            return ref ((Element*)ptr)[index];
        }
    }
}

public struct Board
{
    private const int MaxPieces = 12;

    public const int Width = 11, Height = 5;
    public ulong Occupancy;
    public PiecesList Pieces;

    public bool this[int x, int y]
    {
        get => (Occupancy & 1ul << x + y * Width) != 0ul;
        set
        {
            int index = x + y * Width;
            if (value)
            {
                Occupancy |= 1ul << index;
            }
            else
            {
                Occupancy &= ~(1ul << index);
            }
        }
    }

    public override string ToString()
    {
        var result = "";
        var display = new char[Width * Height];
        for (var i = 0; i < display.Length; i++)
            display[i] = '·';

        for (var i = 0; i < Pieces.Count; i++)
        {
            var element = Pieces[i];
            var extents = element.Transform.GetExtents(element.Piece);

            for (int pieceY = 0; pieceY < extents.Height; pieceY++)
            {
                for (int pieceX = 0; pieceX < extents.Width; pieceX++)
                {
                    var local = element.Transform.GetLocalPosition(element.Piece, pieceX, pieceY);
                    if (element.Piece[local.X, local.Y])
                    {
                        var displayX = element.X + pieceX;
                        var displayY = element.Y + pieceY;
                        display[displayX + displayY * Width] = element.Piece.Display;
                    }
                }
            }
        }

        for (int i = 0; i < Width * Height; i++)
        {
            if (i % Width == 0)
            {
                result += "\n";
            }
            result += $"{display[i]} ";
        }
        return result;
    }

    public void Clear()
    {
        Occupancy = default;
        Pieces = default;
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
                }
            }
        }

        Pieces.Add(new PiecesList.Element
        {
            Piece = piece,
            X = x,
            Y = y,
            Transform = transform,
        });

        return true;
    }
}