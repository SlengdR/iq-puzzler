// See https://aka.ms/new-console-template for more information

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

var sw = Stopwatch.StartNew();
// for (var c = 0; c < 1000; c++)
{
    for (var i = 0; i < pieces.Length; i++)
    {
        var board = new Board(11, 5);
        for (var j = 0; j < pieces.Length; j++)
        {
            var pieceIndex = (i + j) % pieces.Length;
            var piece = pieces[pieceIndex];
            // Console.WriteLine(piece);
            for (var y = 0; y < board.Height; y++)
            {
                for (var x = 0; x < board.Width; x++)
                {
                    for (var t = 0; t < 8; t++)
                    {
                        var transform = (PieceTransform)t;
                        if (board.TryAddPiece(piece, x, y, transform, pieceIndex))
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
        Console.WriteLine(board);
    }
}
Console.WriteLine($"{sw.Elapsed.TotalMilliseconds}ms");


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
