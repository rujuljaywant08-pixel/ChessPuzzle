// File: Move.cs
// Attach to: Nothing. Pure C# file.
public struct Move
{
    public int FromFile, FromRank;
    public int ToFile, ToRank;

    public bool IsCastleKingside;
    public bool IsCastleQueenside;
    public bool IsEnPassant;
    public bool IsPromotion;
    public PieceType PromotionType; // set when IsPromotion

    public Move(int fromFile, int fromRank, int toFile, int toRank)
    {
        FromFile = fromFile; FromRank = fromRank;
        ToFile = toFile; ToRank = toRank;
        IsCastleKingside = false; IsCastleQueenside = false;
        IsEnPassant = false; IsPromotion = false;
        PromotionType = PieceType.Queen;
    }

    public override string ToString() =>
        $"({FromFile},{FromRank})→({ToFile},{ToRank})" +
        (IsPromotion ? $"={PromotionType}" : "") +
        (IsEnPassant ? " e.p." : "") +
        (IsCastleKingside ? " O-O" : "") +
        (IsCastleQueenside ? " O-O-O" : "");
}