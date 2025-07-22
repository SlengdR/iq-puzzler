// See https://aka.ms/new-console-template for more information

using System.Diagnostics;

var pieces = new Piece[]{
    new Piece(4, 2, [
        true, true, false, false,
        false, true, true, true,
    ]),
    new Piece(3, 3, [
        true, false, false,
        true, false, false,
        true, true, true,
    ]),
    new Piece(2, 2, [
        true, false,
        true, true,
    ]),
    new Piece(4, 2, [
        false, true, false, false,
        true, true, true, true,
    ]),
    new Piece(4, 2, [
        true, false, false, false,
        true, true, true, true,
    ]),
    new Piece(3, 2, [
        true, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, [
        true, false, false,
        true, true, true,
        false, true, false,
    ]),
    new Piece(3, 2, [
        true, false, true,
        true, true, true,
    ]),
    new Piece(3, 2, [
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, [
        false, true, false,
        true, true, true,
    ]),
    new Piece(3, 3, [
        true, false, false,
        true, true, false,
        false, true, true,
    ]),
    new Piece(3, 2, [
        true, false, false,
        true, true, true,
    ]),
};

var board = new Board(11, 5);
var sw = Stopwatch.StartNew();
for (var i = 0; i < 1000; i++)
{
    foreach (var piece in pieces)
    {
        // Console.WriteLine(piece);
        for (var y = 0; y < board.Height; y++)
        {
            for (var x = 0; x < board.Width; x++)
            {
                for (var t = 0; t < 8; t++)
                {
                    var transform = (PieceTransform)t;
                    if (board.TryAddPiece(piece, x, y, transform))
                    {
                        // Console.WriteLine(board);
                        goto outerBreak;
                    }
                }
            }
        }
    outerBreak:
        int a;
    }
}
Console.WriteLine($"{sw.ElapsedMilliseconds}ms");


// foreach (var piece in pieces)
// {
//     for (var i = 0; i < 8; i++)
//     {
//         var transform = (PieceTransform)i;
//         var board = new Board(11, 5);

//         board.TryAddPiece(piece, 4, 1, transform);

//         Console.WriteLine(board);
//     }
// }
