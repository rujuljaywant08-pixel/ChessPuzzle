// File: InputController.cs
// Attach to: InputController (empty GameObject).
using System.Collections.Generic;
using UnityEngine;

public class InputController : MonoBehaviour
{
    public GameManager GameManager;
    public BoardView BoardView;
    public Camera MainCamera;
    public LayerMask PieceLayer; // set to the layer of piece prefabs

    private Vector2Int? _selectedSquare;
    private List<Move> _legalMoves;

    void Update()
    {
        if (GameManager.IsGameOver) return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
            HandleTouch(Input.mousePosition);
#else
        if (Input.touchCount > 0)
        {
            var touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
                HandleTouch(touch.position);
        }
#endif
    }

    private void HandleTouch(Vector2 screenPos)
    {
        Vector3 world = MainCamera.ScreenToWorldPoint(screenPos);
        world.z = 0f;
        Vector2Int square = BoardView.WorldToSquare(world);

        if (!BoardView.IsValidSquare(square.x, square.y)) return;

        // If a piece is already selected and the tapped square is a legal destination
        if (_selectedSquare.HasValue)
        {
            var move = _legalMoves.Find(m => m.ToFile == square.x && m.ToRank == square.y);
            if (move.FromFile != 0 || move.FromRank != 0 || move.ToFile != 0 || move.ToRank != 0)
            {
                // Handle promotion selection
                if (move.IsPromotion)
                {
                    // For simplicity, auto-promote to Queen.
                    // Replace with a UI panel to choose Rook/Bishop/Knight.
                    move.PromotionType = PieceType.Queen;
                }
                if (GameManager.TryMove(move))
                {
                    _selectedSquare = null;
                    _legalMoves = null;
                    return;
                }
            }
        }

        // Otherwise, try selecting a piece
        TrySelectPiece(square);
    }

    private void TrySelectPiece(Vector2Int square)
    {
        var view = GameManager.GetView(square.x, square.y);
        if (view == null || view.Color != GameManager.State.SideToMove)
        {
            _selectedSquare = null;
            _legalMoves = null;
            return;
        }

        _selectedSquare = square;
        _legalMoves = new List<Move>();
        foreach (var m in GameManager.State.GenerateLegalMoves())
            if (m.FromFile == square.x && m.FromRank == square.y)
                _legalMoves.Add(m);

        // Optional: highlight legal squares here
    }
}