// File: BoardState.cs
// Attach to: Nothing. Pure C# file.
using System.Collections.Generic;

public class BoardState
{
    public PieceColor SideToMove { get; private set; } = PieceColor.White;
    public int HalfMoveClock { get; private set; } = 0;
    public int FullMoveNumber { get; private set; } = 1;

    // Castling rights
    public bool WhiteKingside { get; private set; } = true;
    public bool WhiteQueenside { get; private set; } = true;
    public bool BlackKingside { get; private set; } = true;
    public bool BlackQueenside { get; private set; } = true;

    // En passant target square (the square behind the pawn that just moved two)
    public int? EnPassantFile { get; private set; }
    public int? EnPassantRank { get; private set; }

    private readonly (PieceType type, PieceColor color)[,] _board =
        new (PieceType, PieceColor)[ChessConstants.BoardSize, ChessConstants.BoardSize];

    public void SetupInitialPosition()
    {
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
            _board[f, r] = (PieceType.None, PieceColor.White);

        // Pawns
        for (int f = 0; f < 8; f++)
        {
            _board[f, ChessConstants.WhitePawnStartRank] = (PieceType.Pawn, PieceColor.White);
            _board[f, ChessConstants.BlackPawnStartRank] = (PieceType.Pawn, PieceColor.Black);
        }

        // Back ranks
        PieceType[] back = { PieceType.Rook, PieceType.Knight, PieceType.Bishop,
                             PieceType.Queen, PieceType.King, PieceType.Bishop,
                             PieceType.Knight, PieceType.Rook };

        for (int f = 0; f < 8; f++)
        {
            _board[f, ChessConstants.WhiteBackRank] = (back[f], PieceColor.White);
            _board[f, ChessConstants.BlackBackRank] = (back[f], PieceColor.Black);
        }

        SideToMove = PieceColor.White;
        WhiteKingside = WhiteQueenside = true;
        BlackKingside = BlackQueenside = true;
        EnPassantFile = null; EnPassantRank = null;
        HalfMoveClock = 0; FullMoveNumber = 1;
    }

    public (PieceType type, PieceColor color) GetPiece(int file, int rank) =>
        _board[file, rank];

    public bool IsEmpty(int file, int rank) =>
        _board[file, rank].type == PieceType.None;

    public bool IsSquareAttacked(int file, int rank, PieceColor byColor)
    {
        // Pawns
        int pawnDir = byColor == PieceColor.White ? 1 : -1;
        // White pawns attack "up" (rank+1), Black "down" (rank-1)
        int attackRank = rank - pawnDir; // square from which a pawn could attack this square
        foreach (int df in new[] { -1, 1 })
        {
            int af = file + df;
            if (ChessConstants.IsOnBoard(af, attackRank))
            {
                var p = _board[af, attackRank];
                if (p.type == PieceType.Pawn && p.color == byColor) return true;
            }
        }

        // Knights
        int[,] knightOffsets = { {1,2},{2,1},{2,-1},{1,-2},{-1,-2},{-2,-1},{-2,1},{-1,2} };
        for (int i = 0; i < knightOffsets.GetLength(0); i++)
        {
            int nf = file + knightOffsets[i,0], nr = rank + knightOffsets[i,1];
            if (ChessConstants.IsOnBoard(nf,nr))
            {
                var p = _board[nf,nr];
                if (p.type == PieceType.Knight && p.color == byColor) return true;
            }
        }

        // King
        for (int df = -1; df <= 1; df++)
        for (int dr = -1; dr <= 1; dr++)
        {
            if (df == 0 && dr == 0) continue;
            int kf = file + df, kr = rank + dr;
            if (ChessConstants.IsOnBoard(kf,kr))
            {
                var p = _board[kf,kr];
                if (p.type == PieceType.King && p.color == byColor) return true;
            }
        }

        // Sliding pieces (rook/queen orth, bishop/queen diag)
        int[,] orth = { {1,0},{-1,0},{0,1},{0,-1} };
        int[,] diag = { {1,1},{1,-1},{-1,1},{-1,-1} };

        for (int i = 0; i < 4; i++)
        {
            int df = orth[i,0], dr = orth[i,1];
            int cf = file + df, cr = rank + dr;
            while (ChessConstants.IsOnBoard(cf,cr))
            {
                var p = _board[cf,cr];
                if (p.type != PieceType.None)
                {
                    if (p.color == byColor && (p.type == PieceType.Rook || p.type == PieceType.Queen))
                        return true;
                    break;
                }
                cf += df; cr += dr;
            }
        }

        for (int i = 0; i < 4; i++)
        {
            int df = diag[i,0], dr = diag[i,1];
            int cf = file + df, cr = rank + dr;
            while (ChessConstants.IsOnBoard(cf,cr))
            {
                var p = _board[cf,cr];
                if (p.type != PieceType.None)
                {
                    if (p.color == byColor && (p.type == PieceType.Bishop || p.type == PieceType.Queen))
                        return true;
                    break;
                }
                cf += df; cr += dr;
            }
        }

        return false;
    }

    public bool IsInCheck(PieceColor color)
    {
        // Find king
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
        {
            var p = _board[f,r];
            if (p.type == PieceType.King && p.color == color)
                return IsSquareAttacked(f, r, ChessConstants.Opposite(color));
        }
        return false;
    }

    public List<Move> GenerateLegalMoves()
    {
        var pseudo = MoveGenerator.GeneratePseudoLegalMoves(this);
        var legal = new List<Move>();
        foreach (var move in pseudo)
        {
            var snapshot = Clone();
            snapshot.ApplyMove(move, out _);
            if (!snapshot.IsInCheck(SideToMove))
                legal.Add(move);
        }
        return legal;
    }

    public void ApplyMove(Move move, out PieceType capturedType)
    {
        capturedType = PieceType.None;
        var moving = _board[move.FromFile, move.FromRank];

        // En passant capture removes pawn behind destination
        if (move.IsEnPassant)
        {
            int capRank = move.FromRank;
            capturedType = PieceType.Pawn;
            _board[move.ToFile, capRank] = (PieceType.None, PieceColor.White);
        }
        else if (!IsEmpty(move.ToFile, move.ToRank))
        {
            capturedType = _board[move.ToFile, move.ToRank].type;
        }

        // Move piece
        _board[move.ToFile, move.ToRank] = moving;
        _board[move.FromFile, move.FromRank] = (PieceType.None, PieceColor.White);

        // Promotion
        if (move.IsPromotion)
            _board[move.ToFile, move.ToRank] = (move.PromotionType, moving.color);

        // Castling rook move
        if (move.IsCastleKingside)
            _board[5, move.FromRank] = _board[7, move.FromRank];
        if (move.IsCastleQueenside)
            _board[3, move.FromRank] = _board[0, move.FromRank];
        if (move.IsCastleKingside) _board[7, move.FromRank] = (PieceType.None, PieceColor.White);
        if (move.IsCastleQueenside) _board[0, move.FromRank] = (PieceType.None, PieceColor.White);

        // Update castling rights
        if (moving.type == PieceType.King)
        {
            if (moving.color == PieceColor.White) { WhiteKingside = WhiteQueenside = false; }
            else { BlackKingside = BlackQueenside = false; }
        }
        if (moving.type == PieceType.Rook && move.FromRank == (moving.color == PieceColor.White ? 0 : 7))
        {
            if (moving.color == PieceColor.White && move.FromFile == 0) WhiteQueenside = false;
            if (moving.color == PieceColor.White && move.FromFile == 7) WhiteKingside = false;
            if (moving.color == PieceColor.Black && move.FromFile == 0) BlackQueenside = false;
            if (moving.color == PieceColor.Black && move.FromFile == 7) BlackKingside = false;
        }
        // Rook captured on its original square
        if (!move.IsEnPassant && capturedType == PieceType.Rook)
        {
            if (move.ToFile == 0 && move.ToRank == 0) WhiteQueenside = false;
            if (move.ToFile == 7 && move.ToRank == 0) WhiteKingside = false;
            if (move.ToFile == 0 && move.ToRank == 7) BlackQueenside = false;
            if (move.ToFile == 7 && move.ToRank == 7) BlackKingside = false;
        }

        // En passant target
        EnPassantFile = null; EnPassantRank = null;
        if (moving.type == PieceType.Pawn && System.Math.Abs(move.ToRank - move.FromRank) == 2)
        {
            EnPassantFile = move.FromFile;
            EnPassantRank = (move.FromRank + move.ToRank) / 2;
        }

        // Half-move clock
        if (moving.type == PieceType.Pawn || capturedType != PieceType.None)
            HalfMoveClock = 0;
        else
            HalfMoveClock++;

        if (SideToMove == PieceColor.Black) FullMoveNumber++;
        SideToMove = ChessConstants.Opposite(SideToMove);
    }

    public BoardState Clone()
    {
        var clone = new BoardState();
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
            clone._board[f, r] = _board[f, r];

        clone.SideToMove = SideToMove;
        clone.HalfMoveClock = HalfMoveClock;
        clone.FullMoveNumber = FullMoveNumber;
        clone.WhiteKingside = WhiteKingside;
        clone.WhiteQueenside = WhiteQueenside;
        clone.BlackKingside = BlackKingside;
        clone.BlackQueenside = BlackQueenside;
        clone.EnPassantFile = EnPassantFile;
        clone.EnPassantRank = EnPassantRank;
        return clone;
    }
}
