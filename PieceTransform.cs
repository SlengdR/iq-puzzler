using System.Runtime.CompilerServices;

public enum PieceTransform
{
    Native0,
    Native90,
    Native180,
    Native270,

    Mirror0,
    Mirror90,
    Mirror180,
    Mirror270,
}

public static class PieceTransformExtensions
{
    public static readonly PieceTransform[] AllValues = Enum.GetValues<PieceTransform>();
    public static readonly PieceTransform[] NativeValues =
    [
        PieceTransform.Native0,
        PieceTransform.Native90,
        PieceTransform.Native180,
        PieceTransform.Native270,
    ];
    public static readonly PieceTransform[] RotationalSymmetryValues =
    [
        PieceTransform.Native0,
        PieceTransform.Native90,
        PieceTransform.Mirror0,
        PieceTransform.Mirror90,
    ];

    public static (int Width, int Height) GetExtents(this PieceTransform transform, Piece piece)
    {
        switch (transform)
        {
            case PieceTransform.Native0:
            case PieceTransform.Native180:
            case PieceTransform.Mirror0:
            case PieceTransform.Mirror180:
                return (piece.Width, piece.Height);

            case PieceTransform.Native90:
            case PieceTransform.Native270:
            case PieceTransform.Mirror90:
            case PieceTransform.Mirror270:
                return (piece.Height, piece.Width);

            default:
                throw new ArgumentException($"{nameof(PieceTransform)} '{transform}' was invalid.");
        }
    }

    public static (int X, int Y) GetLocalPosition(this PieceTransform transform, Piece piece, int orientedX, int orientedY)
    {
        var extents = transform.GetExtents(piece);

        int invertedX = extents.Width - 1 - orientedX;
        int invertedY = extents.Height - 1 - orientedY;
        switch (transform)
        {
            case PieceTransform.Native0:
                return (orientedX, orientedY);

            case PieceTransform.Native90:
                return (orientedY, invertedX);

            case PieceTransform.Native180:
                return (invertedX, invertedY);

            case PieceTransform.Native270:
                return (invertedY, orientedX);

            case PieceTransform.Mirror0:
                return (invertedX, orientedY);

            case PieceTransform.Mirror90:
                return (invertedY, invertedX);

            case PieceTransform.Mirror180:
                return (orientedX, invertedY);

            case PieceTransform.Mirror270:
                return (orientedY, orientedX);

            default:
                throw new ArgumentException($"{nameof(PieceTransform)} '{transform}' was invalid.");
        }
    }
}