using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using Spectre.Console;

var pieces = new Piece[]{
    new Piece(4, 2, 2, Color.Pink1, Symmetry.None, [
        true, true, false, false,
        false, true, true, true,
    ]),
    new Piece(3, 3, 2, Color.Blue, Symmetry.Mirror, [
        true, false, false,
        true, false, false,
        true, true, true,
    ]),
    new Piece(2, 2, 1, Color.LightSkyBlue1, Symmetry.Mirror, [
        true, false,
        true, true,
    ]),
    new Piece(4, 2, 2, Color.Yellow1, Symmetry.None, [
        false, true, false, false,
        true, true, true, true,
    ]),
    new Piece(4, 2, 3, Color.Red1, Symmetry.Mirror, [
        true, false, false, false,
        true, true, true, true,
    ]),
    new Piece(3, 2, 1, Color.Cyan1, Symmetry.None, [
        true, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, 1, Color.Orange1, Symmetry.None, [
        true, false, false,
        true, true, true,
        false, true, false,
    ]),
    new Piece(3, 2, 1, Color.Olive, Symmetry.Mirror, [
        true, false, true,
        true, true, true,
    ]),
    new Piece(3, 2, 1, Color.DarkRed, Symmetry.Rotational, [
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, 1, Color.DarkCyan, Symmetry.Mirror, [
        false, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, 1, Color.Purple_1, Symmetry.Mirror, [
        true, false, false,
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, 2, Color.DarkBlue, Symmetry.Mirror, [
        true, false, false,
        true, true, true,
    ]),
};

pieces = [.. pieces.OrderByDescending(p => p.LineLength)];

Console.WriteLine($"Started solving at {DateTime.Now}");

var board = new Board();
var stopwatch = Stopwatch.StartNew();
var solvedBoards = new List<Board>();
var finishedBoards = 0;
Solve(board, pieces, 0, solvedBoards, ref finishedBoards, stopwatch);

Console.WriteLine($"Found {solvedBoards.Count:N0} solutions out of {finishedBoards:N0} in {stopwatch.Elapsed}");

static bool Solve(Board board, Piece[] pieces, int index, List<Board> solvedBoards, ref int finishedBoards, Stopwatch stopwatch)
{
    if (pieces.Length == index)
    {
        finishedBoards++;
        solvedBoards.Add(board);
        AnsiConsole.Write(new Markup($"Solved board #{solvedBoards.Count:N0} out of {finishedBoards:N0}:{board}"));

        return solvedBoards.Count >= 10_000; 
    }
    var piece = pieces[index];
    var positions = GetValidPositions(board, piece, pieces.AsSpan(index + 1));
    if (positions.Count == 0)
    {
        finishedBoards++;
        if (finishedBoards % 100_000 == 0)
        {
            AnsiConsole.Write(new Markup($"Finished boards {finishedBoards:N0} in {stopwatch.Elapsed}. Latest tried:{board}"));
        }
        return false;
    }
    foreach (var position in positions)
    {
        var newBoard = board;
        newBoard.AddPiece(
            position.Piece,
            position.X,
            position.Y,
            position.Transform);
        if (Solve(newBoard, pieces, index + 1, solvedBoards, ref finishedBoards, stopwatch))
        {
            // Do one success per intial setup. 
            // if (index == 0)
            //     continue;

            return true;
        }
    }
    return false;
}

static List<PiecePosition> GetValidPositions(in Board board, Piece piece, Span<Piece> remainingPieces)
{
    var list = new List<PiecePosition>(320);

    var transforms = piece.Symmetry switch
    {
        Symmetry.None => PieceTransformExtensions.AllValues,
        Symmetry.Mirror => PieceTransformExtensions.NativeValues,
        Symmetry.Rotational => PieceTransformExtensions.RotationalSymmetryValues,
        _ => throw new IndexOutOfRangeException(),
    };

    foreach (var transform in transforms)
    {
        var extents = transform.GetExtents(piece);
        var maxX = Board.Width - extents.Width;
        var maxY = Board.Height - extents.Height;

        for (var y = 0; y <= maxY; y++)
        {
            for (var x = 0; x <= maxX; x++)
            {
                if (IsValidPlacement(board, piece, x, y, transform, extents, remainingPieces) == false)
                    continue;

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

    return list;
}

static bool IsValidPlacement(Board board, Piece piece, int posX, int posY, PieceTransform transform, (int Width, int Height) extents, Span<Piece> remainingPieces)
{
    if (board.CanPlace(piece, posX, posY, transform) == false)
        return false;

    var lineLength = 0;
    foreach (var remainingPiece in remainingPieces)
        lineLength = Math.Max(lineLength, remainingPiece.LineLength);

    board.AddPiece(piece, posX, posY, transform);
    for (var y = 0; y < Board.Height; y++)
    {
        for (var x = 0; x < Board.Width; x++)
        {
            // Skip occupied slots; We only need to check if any of the empty slots left makes this placement invalid.
            if (board[x, y])
                continue;

            if (Pathing.HasPathToMultipleDimensions(board, x, y, lineLength))
                continue;

            return false;
        }
    }
    return true;
}

public static class Pathing
{
    static readonly HashSet<(int X, int Y)> Traversed = new();
    static readonly Queue<(int X, int Y, int Step)> PathQueue = new();

    static readonly (int X, int Y)[] Offsets = [
        (1, 0),
        (0, -1),
        (-1, 0),
        (0, 1),
    ];

    static public bool HasPathToMultipleDimensions(in Board board, int x, int y, int lineLength)
    {
        bool xAxis = false,
             yAxis = false;

        Traversed.Clear();
        PathQueue.Clear();
        PathQueue.Enqueue((x, y, 0));
        while (PathQueue.TryDequeue(out var pos))
        {
            xAxis |= pos.X != x;
            yAxis |= pos.Y != y;
            if (xAxis && yAxis)
                return true;

            if (pos.Step > lineLength)
                continue;

            foreach (var offset in Offsets)
            {
                var newPos = (X: pos.X + offset.X, Y: pos.Y + offset.Y);
                if (newPos.X < 0 || newPos.X >= Board.Width ||
                    newPos.Y < 0 || newPos.Y >= Board.Height)
                    continue;

                // Occupied slot.
                if (board[newPos.X, newPos.Y])
                    continue;

                if (Traversed.Add(newPos) == false)
                    continue;

                PathQueue.Enqueue((newPos.X, newPos.Y, Step: pos.Step + 1));
            }
        }

        return false;
    }
}