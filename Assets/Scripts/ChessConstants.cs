// File: ChessConstants.cs
// Attach to: Nothing. Pure C# file.
public enum PieceColor { White, Black }
public enum PieceType { None, Pawn, Knight, Bishop, Rook, Queen, King }

public static class ChessConstants
{
    public const int BoardSize = 8;
    public const int WhitePawnStartRank = 1;
    public const int BlackPawnStartRank = 6;
    public const int WhiteBackRank = 0;
    public const int BlackBackRank = 7;

    public static bool IsOnBoard(int file, int rank) =>
        file >= 0 && file < BoardSize && rank >= 0 && rank < BoardSize;

    public static PieceColor Opposite(PieceColor c) =>
        c == PieceColor.White ? PieceColor.Black : PieceColor.White;
}