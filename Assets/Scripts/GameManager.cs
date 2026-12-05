// File: GameManager.cs
// Attach to: GameManager (empty GameObject).
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public BoardView BoardView;
    public Transform PiecesParent;
    public GameObject PiecePrefab; // simple GameObject with SpriteRenderer + ChessPieceView
    public TextMeshProUGUI TurnText;
    public TextMeshProUGUI StatusText;
    // public GameObject PromotionPanel;
    // public PromotionUI PromotionUI;

    [Header("Sprite map")]
    public Sprite WhiteKing, WhiteQueen, WhiteRook, WhiteBishop, WhiteKnight, WhitePawn;
    public Sprite BlackKing, BlackQueen, BlackRook, BlackBishop, BlackKnight, BlackPawn;

    private BoardState _state;
    private readonly ChessPieceView[,] _views = new ChessPieceView[8, 8];
    private bool _gameOver = false;

    void Start()
    {
        StartNewGame();
    }

    public void StartNewGame()
    {
        _gameOver = false;
        _state = new BoardState();
        _state.SetupInitialPosition();

        foreach (Transform child in PiecesParent) Destroy(child.gameObject);
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
            _views[f, r] = null;

        // Instantiate pieces according to board state
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
        {
            var (type, color) = _state.GetPiece(f, r);
            if (type == PieceType.None) continue;
            SpawnPiece(f, r, type, color);
        }

        // PromotionPanel.SetActive(false);
        UpdateUI();
    }

    private void SpawnPiece(int file, int rank, PieceType type, PieceColor color)
    {
        var go = Instantiate(PiecePrefab, PiecesParent);
        var view = go.GetComponent<ChessPieceView>();
        var sprite = GetSprite(type, color);
        view.Initialize(type, color, sprite);
        go.transform.position = BoardView.SquareToWorld(file, rank);
        _views[file, rank] = view;
    }

    private Sprite GetSprite(PieceType type, PieceColor color)
    {
        bool w = color == PieceColor.White;
        return type switch
        {
            PieceType.King   => w ? WhiteKing   : BlackKing,
            PieceType.Queen  => w ? WhiteQueen  : BlackQueen,
            PieceType.Rook   => w ? WhiteRook   : BlackRook,
            PieceType.Bishop => w ? WhiteBishop : BlackBishop,
            PieceType.Knight => w ? WhiteKnight : BlackKnight,
            PieceType.Pawn   => w ? WhitePawn   : BlackPawn,
            _ => null
        };
    }

    public bool TryMove(Move move)
    {
        if (_gameOver) return false;
        var legal = _state.GenerateLegalMoves();
        if (!legal.Contains(move)) return false;

        _state.ApplyMove(move, out _);
        RefreshBoardView();
        UpdateUI();
        CheckGameEnd();
        return true;
    }

    private void RefreshBoardView()
    {
        for (int f = 0; f < 8; f++)
        for (int r = 0; r < 8; r++)
        {
            var (type, color) = _state.GetPiece(f, r);
            if (type == PieceType.None)
            {
                if (_views[f, r] != null) { Destroy(_views[f, r].gameObject); _views[f, r] = null; }
                continue;
            }
            if (_views[f, r] == null)
                SpawnPiece(f, r, type, color);
            else
            {
                _views[f, r].Initialize(type, color, GetSprite(type, color));
                _views[f, r].transform.position = BoardView.SquareToWorld(f, r);
            }
        }
    }

    private void UpdateUI()
    {
        TurnText.text = $"Turn: {_state.SideToMove}";
        if (_state.IsInCheck(_state.SideToMove))
            StatusText.text = "CHECK!";
        else
            StatusText.text = "";
    }

    private void CheckGameEnd()
    {
        var legal = _state.GenerateLegalMoves();
        bool inCheck = _state.IsInCheck(_state.SideToMove);

        if (legal.Count == 0)
        {
            _gameOver = true;
            if (inCheck)
            {
                var winner = ChessConstants.Opposite(_state.SideToMove);
                StatusText.text = $"Checkmate! {winner} wins.";
            }
            else
            {
                StatusText.text = "Stalemate — draw.";
            }
            TurnText.text = "Game Over";
        }
    }

    public BoardState State => _state;
    public bool IsGameOver => _gameOver;
    public ChessPieceView GetView(int file, int rank) => _views[file, rank];

    // public void ShowPromotion(PromotionUI ui) => PromotionUI = ui;
}