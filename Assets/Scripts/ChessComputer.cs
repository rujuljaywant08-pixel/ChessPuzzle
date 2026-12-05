using System;
using System.Collections.Generic;

internal static class ChessComputer
{
    private const int MateScore = 100000;

    // Choose the move with the best outcome after the opponent's strongest immediate reply.
    internal static Move ChooseMove(BoardState position, IReadOnlyList<Move> legalMoves)
    {
        var computer = position.SideToMove;
        Move best = legalMoves[0];
        int bestScore = int.MinValue;

        foreach (var move in legalMoves)
        {
            var afterMove = position.Clone();
            afterMove.ApplyMove(move, out _);
            var replies = afterMove.GenerateLegalMoves();
            if (replies.Count == 0 && afterMove.IsInCheck(afterMove.SideToMove))
                return move;

            int score = replies.Count == 0 ? 0 : int.MaxValue;
            foreach (var reply in replies)
            {
                var afterReply = afterMove.Clone();
                afterReply.ApplyMove(reply, out _);
                score = Math.Min(score, Evaluate(afterReply, computer));
                if (score <= bestScore) break;
            }

            if (score <= bestScore) continue;
            bestScore = score;
            best = move;
        }

        return best;
    }

    private static int Evaluate(BoardState position, PieceColor computer)
    {
        bool inCheck = position.IsInCheck(computer);
        if (inCheck && position.GenerateLegalMoves().Count == 0) return -MateScore;

        int score = inCheck ? -35 : 0;
        for (int file = 0; file < ChessConstants.BoardSize; file++)
        for (int rank = 0; rank < ChessConstants.BoardSize; rank++)
        {
            var piece = position.GetPiece(file, rank);
            int fromHome = piece.color == PieceColor.White ? rank : 7 - rank;
            int center = 14 - Math.Abs(2 * file - 7) - Math.Abs(2 * rank - 7);
            int value = piece.type switch
            {
                PieceType.Pawn => 100 + fromHome * 4 + center * 2,
                PieceType.Knight => 320 + center * 5,
                PieceType.Bishop => 330 + center * 2,
                PieceType.Rook => 500,
                PieceType.Queen => 900,
                _ => 0
            };
            score += piece.color == computer ? value : -value;
        }

        return score;
    }
}
