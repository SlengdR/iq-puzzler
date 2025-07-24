using System.Diagnostics;

var pieces = new Piece[]{
    new Piece(4, 2, 'A', [
        true, true, false, false,
        false, true, true, true,
    ]),
    new Piece(3, 3, 'B', [
        true, false, false,
        true, false, false,
        true, true, true,
    ]),
    new Piece(2, 2, 'C', [
        true, false,
        true, true,
    ]),
    new Piece(4, 2, 'D', [
        false, true, false, false,
        true, true, true, true,
    ]),
    new Piece(4, 2, 'E', [
        true, false, false, false,
        true, true, true, true,
    ]),
    new Piece(3, 2, 'F', [
        true, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, 'G', [
        true, false, false,
        true, true, true,
        false, true, false,
    ]),
    new Piece(3, 2, 'H', [
        true, false, true,
        true, true, true,
    ]),
    new Piece(3, 2, 'I', [
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, 'J', [
        false, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, 'K', [
        true, false, false,
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, 'L', [
        true, false, false,
        true, true, true,
    ]),
};

var board = new Board();
var sw = Stopwatch.StartNew();
var successes = 0;
var total = 0;

foreach (var piece in pieces)
{
    var list = GetValidPositions(board, piece);
    Console.WriteLine($"{piece} - {list.Count} valid configurations.");
}

Console.WriteLine($"Found {successes} solutions out of {total} tested in {sw.Elapsed.TotalMilliseconds}ms");

static bool Evaluate(ref Board board, Piece[] pieces, int seed)
{
    var random = new Random(seed);

    Span<int> pieceIndices = stackalloc int[pieces.Length];
    for (var i = 0; i < pieces.Length; i++)
    {
        pieceIndices[i] = i;
    }
    random.Shuffle(pieceIndices);

    foreach (var pieceIndex in pieceIndices)
    {
        var transform = (PieceTransform)random.Next(8);
        var extents = transform.GetExtents(pieces[pieceIndex]);
        var x = random.Next(Board.Width - extents.Width + 1);
        var y = random.Next(Board.Height - extents.Height + 1);

        try
        {
            if (board.TryAddPiece(pieces[pieceIndex], x, y, transform) == false)
                return false;
        }
        catch
        {
            Console.WriteLine(board);
            Console.WriteLine(pieces[pieceIndex]);
            Console.WriteLine($"{x}, {y}, {transform}");
            throw;
        }
    }
    return true;
}

static List<PiecePosition> GetValidPositions(in Board board, Piece piece)
{
    var list = new List<PiecePosition>(320);

    foreach (var transform in PieceTransformExtensions.Values)
    {
        var extents = transform.GetExtents(piece);
        var maxX = Board.Width - extents.Width;
        var maxY = Board.Height - extents.Height;

        for (var y = 0; y <= maxY; y++)
        {
            for (var x = 0; x <= maxX; x++)
            {
                if (board.CanPlace(piece, x, y, transform))
                {
                    list.Add(new PiecePosition
                    {
                        Piece = piece,
                        X = x,
                        Y = y,
                        Transform = transform,
                    });
                }
            }
        }
    }

    return list;
}