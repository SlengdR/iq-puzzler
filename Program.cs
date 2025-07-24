using System.Diagnostics;
using Spectre.Console;

var pieces = new Piece[]{
    new Piece(4, 2, Color.Pink1, false, [
        true, true, false, false,
        false, true, true, true,
    ]),
    new Piece(3, 3, Color.Blue, true, [
        true, false, false,
        true, false, false,
        true, true, true,
    ]),
    new Piece(2, 2, Color.LightSkyBlue1, true, [
        true, false,
        true, true,
    ]),
    new Piece(4, 2, Color.Yellow1, false, [
        false, true, false, false,
        true, true, true, true,
    ]),
    new Piece(4, 2, Color.Red1, true, [
        true, false, false, false,
        true, true, true, true,
    ]),
    new Piece(3, 2, Color.Cyan1, false, [
        true, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, Color.Orange1, false, [
        true, false, false,
        true, true, true,
        false, true, false,
    ]),
    new Piece(3, 2, Color.Olive, true, [
        true, false, true,
        true, true, true,
    ]),
    new Piece(3, 2, Color.DarkRed, false, [
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, Color.DarkCyan, true, [
        false, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, Color.Purple_1, true, [
        true, false, false,
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, Color.DarkBlue, true, [
        true, false, false,
        true, true, true,
    ]),
};

var board = new Board();
var sw = Stopwatch.StartNew();
var solvedBoards = new List<Board>();
var finishedBoards = 0;
Solve(board, pieces, 0, solvedBoards, ref finishedBoards);

Console.WriteLine($"Found {solvedBoards.Count} solutions out of {solvedBoards.Count} in {sw.Elapsed.TotalMilliseconds}ms");

static bool Solve(Board board, Piece[] pieces, int index, List<Board> solvedBoards, ref int finishedBoards)
{
    if (pieces.Length == index)
    {
        finishedBoards++;
        solvedBoards.Add(board);
        return true;
    }
    var piece = pieces[index];
    var positions = GetValidPositions(board, piece);
    if (positions.Count == 0)
    {
        finishedBoards++;
        if (finishedBoards % 100_000 == 0)
        {
            AnsiConsole.Write(new Markup(board.ToString()));
            Console.WriteLine($"Finished boards {finishedBoards}");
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
        if (Solve(newBoard, pieces, index + 1, solvedBoards, ref finishedBoards))
        {
            return true;
        }
    }
    return false;
}

static List<PiecePosition> GetValidPositions(in Board board, Piece piece)
{
    var list = new List<PiecePosition>(320);

    var transforms = piece.IsSymmetric ? PieceTransformExtensions.NativeValues : PieceTransformExtensions.AllValues;

    foreach (var transform in transforms)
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