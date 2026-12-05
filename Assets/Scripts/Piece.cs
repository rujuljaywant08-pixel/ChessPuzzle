// public enum PieceType { King, Queen, Rook, Bishop, Knight, Pawn }
// public enum PieceColor { White, Black }

// public class Piece
// {
//     public PieceType type;
//     public PieceColor color;
//     public bool hasMoved;   // needed for castling

//     public Piece(PieceType type, PieceColor color)
//     {
//         this.type = type;
//         this.color = color;
//         hasMoved = false;
//     }

//     public Piece Clone()
//     {
//         return (Piece)MemberwiseClone();
//     }
// }

// // One move. x = file (0 = a ... 7 = h), y = rank (0 = rank 1 ... 7 = rank 8)
// public struct Move
// {
//     public int fromX, fromY, toX, toY;
//     public bool isEnPassant;
//     public bool isCastling;
//     public bool isPromotion;
//     public PieceType promoteTo;

//     public Move(int fromX, int fromY, int toX, int toY)
//     {
//         this.fromX = fromX;
//         this.fromY = fromY;
//         this.toX = toX;
//         this.toY = toY;
//         isEnPassant = false;
//         isCastling = false;
//         isPromotion = false;
//         promoteTo = PieceType.Queen;
//     }
// }
