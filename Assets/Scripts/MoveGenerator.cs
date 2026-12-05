// File: MoveGenerator.cs
// Attach to: Nothing. Pure C# file.
using System.Collections.Generic;

public static class MoveGenerator
{
    public static List<Move> GeneratePseudoLegalMoves(BoardState state)
    {
        var moves = new List<Move>();
        var color = state.SideToMove;

        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
        {
            var (type, pieceColor) = state.GetPiece(f, r);
            if (type == PieceType.None || pieceColor != color) continue;

            switch (type)
            {
                case PieceType.Pawn:    GeneratePawnMoves(state, f, r, color, moves); break;
                case PieceType.Knight:  GenerateKnightMoves(state, f, r, color, moves); break;
                case PieceType.Bishop:  GenerateSlidingMoves(state, f, r, color, moves, true, false); break;
                case PieceType.Rook:    GenerateSlidingMoves(state, f, r, color, moves, false, true); break;
                case PieceType.Queen:   GenerateSlidingMoves(state, f, r, color, moves, true, true); break;
                case PieceType.King:    GenerateKingMoves(state, f, r, color, moves); break;
            }
        }
        return moves;
    }

    private static void AddIfEmptyOrEnemy(BoardState s, List<Move> moves, int ff, int fr, int tf, int tr, PieceColor color)
    {
        if (!ChessConstants.IsOnBoard(tf, tr)) return;
        var (t, c) = s.GetPiece(tf, tr);
        if (t == PieceType.None || (t != PieceType.King && c != color))
            moves.Add(new Move(ff, fr, tf, tr));
    }

    private static void GeneratePawnMoves(BoardState s, int f, int r, PieceColor color, List<Move> moves)
    {
        int dir = color == PieceColor.White ? 1 : -1;
        int startRank = color == PieceColor.White ? 1 : 6;
        int promotionRank = color == PieceColor.White ? 7 : 0;

        // One forward
        int nr = r + dir;
        if (ChessConstants.IsOnBoard(f, nr) && s.IsEmpty(f, nr))
        {
            if (nr == promotionRank)
                AddPromotionMoves(moves, f, r, f, nr);
            else
                moves.Add(new Move(f, r, f, nr));

            // Two forward from start
            if (r == startRank)
            {
                int nr2 = r + 2 * dir;
                if (s.IsEmpty(f, nr2))
                    moves.Add(new Move(f, r, f, nr2));
            }
        }

        // Captures
        foreach (int df in new[] { -1, 1 })
        {
            int cf = f + df, cr = r + dir;
            if (!ChessConstants.IsOnBoard(cf, cr)) continue;

            var (t, c) = s.GetPiece(cf, cr);
            if (t != PieceType.None && t != PieceType.King && c != color)
            {
                if (cr == promotionRank)
                    AddPromotionMoves(moves, f, r, cf, cr);
                else
                    moves.Add(new Move(f, r, cf, cr));
            }
            // En passant
            else if (t == PieceType.None && s.EnPassantFile == cf && s.EnPassantRank == cr &&
                s.GetPiece(cf, r) == (PieceType.Pawn, ChessConstants.Opposite(color)))
            {
                var ep = new Move(f, r, cf, cr) { IsEnPassant = true };
                moves.Add(ep);
            }
        }
    }

    private static void AddPromotionMoves(List<Move> moves, int ff, int fr, int tf, int tr)
    {
        foreach (var pt in new[] { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight })
            moves.Add(new Move(ff, fr, tf, tr) { IsPromotion = true, PromotionType = pt });
    }

    private static void GenerateKnightMoves(BoardState s, int f, int r, PieceColor color, List<Move> moves)
    {
        int[,] offsets = { {1,2},{2,1},{2,-1},{1,-2},{-1,-2},{-2,-1},{-2,1},{-1,2} };
        for (int i = 0; i < 8; i++)
            AddIfEmptyOrEnemy(s, moves, f, r, f + offsets[i,0], r + offsets[i,1], color);
    }

    private static void GenerateSlidingMoves(BoardState s, int f, int r, PieceColor color,
        List<Move> moves, bool diagonals, bool orthogonals)
    {
        if (orthogonals)
        {
            int[,] dirs = { {1,0},{-1,0},{0,1},{0,-1} };
            for (int i = 0; i < 4; i++)
                Slide(s, moves, f, r, color, dirs[i,0], dirs[i,1]);
        }
        if (diagonals)
        {
            int[,] dirs = { {1,1},{1,-1},{-1,1},{-1,-1} };
            for (int i = 0; i < 4; i++)
                Slide(s, moves, f, r, color, dirs[i,0], dirs[i,1]);
        }
    }

    private static void Slide(BoardState s, List<Move> moves, int f, int r, PieceColor color, int df, int dr)
    {
        int cf = f + df, cr = r + dr;
        while (ChessConstants.IsOnBoard(cf, cr))
        {
            var (t, c) = s.GetPiece(cf, cr);
            if (t == PieceType.None)
            {
                moves.Add(new Move(f, r, cf, cr));
            }
            else
            {
                if (t != PieceType.King && c != color) moves.Add(new Move(f, r, cf, cr));
                break;
            }
            cf += df; cr += dr;
        }
    }

    private static void GenerateKingMoves(BoardState s, int f, int r, PieceColor color, List<Move> moves)
    {
        for (int df = -1; df <= 1; df++)
        for (int dr = -1; dr <= 1; dr++)
        {
            if (df == 0 && dr == 0) continue;
            AddIfEmptyOrEnemy(s, moves, f, r, f + df, r + dr, color);
        }

        // Castling
        bool kingside = color == PieceColor.White ? s.WhiteKingside : s.BlackKingside;
        bool queenside = color == PieceColor.White ? s.WhiteQueenside : s.BlackQueenside;
        int homeRank = color == PieceColor.White ? 0 : 7;

        if (f != 4 || r != homeRank) return;

        if (kingside && s.GetPiece(7, homeRank) == (PieceType.Rook, color) && s.IsEmpty(5, homeRank) && s.IsEmpty(6, homeRank) &&
            !s.IsSquareAttacked(4, homeRank, ChessConstants.Opposite(color)) &&
            !s.IsSquareAttacked(5, homeRank, ChessConstants.Opposite(color)) &&
            !s.IsSquareAttacked(6, homeRank, ChessConstants.Opposite(color)))
        {
            moves.Add(new Move(4, homeRank, 6, homeRank) { IsCastleKingside = true });
        }

        if (queenside && s.GetPiece(0, homeRank) == (PieceType.Rook, color) && s.IsEmpty(3, homeRank) && s.IsEmpty(2, homeRank) && s.IsEmpty(1, homeRank) &&
            !s.IsSquareAttacked(4, homeRank, ChessConstants.Opposite(color)) &&
            !s.IsSquareAttacked(3, homeRank, ChessConstants.Opposite(color)) &&
            !s.IsSquareAttacked(2, homeRank, ChessConstants.Opposite(color)))
        {
            moves.Add(new Move(4, homeRank, 2, homeRank) { IsCastleQueenside = true });
        }
    }
}
