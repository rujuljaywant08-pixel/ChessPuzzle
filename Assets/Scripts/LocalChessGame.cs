using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LocalChessView))]
public sealed class LocalChessGame : MonoBehaviour
{
    [SerializeField] private bool computerPlaysBlack = true;

    private LocalChessView view;
    private BoardState state;
    private List<Move> legalMoves;
    private Vector2Int? selected;
    private Vector2Int? promotionTarget;
    private float computerMoveTime;

    private bool IsComputerTurn => computerPlaysBlack && state.SideToMove == PieceColor.Black;

    private void Start()
    {
        view = GetComponent<LocalChessView>();
        view.Initialize(SelectSquare, Promote, Restart);
        Restart();
    }

    private void Update()
    {
        if (state == null || !IsComputerTurn || legalMoves.Count == 0 ||
            Time.unscaledTime < computerMoveTime) return;

        Play(ChessComputer.ChooseMove(state, legalMoves));
    }

    private void Restart()
    {
        state = new BoardState();
        state.SetupInitialPosition();
        view.ResetPieces(state);
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        selected = null;
        promotionTarget = null;
        legalMoves = state.GenerateLegalMoves();
        computerMoveTime = Time.unscaledTime + .35f;
        Draw();
    }

    private void SelectSquare(int file, int rank)
    {
        if (legalMoves.Count == 0 || promotionTarget.HasValue || IsComputerTurn) return;

        var target = new Vector2Int(file, rank);
        foreach (var move in legalMoves)
        {
            if (!IsDestination(move, target)) continue;
            if (move.IsPromotion)
            {
                promotionTarget = target;
                view.ShowPromotion(true, state.SideToMove);
            }
            else
            {
                Play(move);
            }
            return;
        }

        var piece = state.GetPiece(file, rank);
        selected = selected != target && piece.type != PieceType.None && piece.color == state.SideToMove
            ? target : null;
        Draw();
    }

    private void Promote(PieceType type)
    {
        if (!promotionTarget.HasValue) return;

        foreach (var move in legalMoves)
        {
            if (!IsDestination(move, promotionTarget.Value) || !move.IsPromotion ||
                move.PromotionType != type) continue;
            Play(move);
            return;
        }
    }

    private bool IsDestination(Move move, Vector2Int target) =>
        selected.HasValue && move.FromFile == selected.Value.x && move.FromRank == selected.Value.y &&
        move.ToFile == target.x && move.ToRank == target.y;

    private void Play(Move move)
    {
        view.MovePieces(move, state.SideToMove);
        state.ApplyMove(move, out _);
        UpdatePosition();
    }

    private void Draw()
    {
        var side = state.SideToMove;
        bool check = state.IsInCheck(side);
        string status = check ? "Check" : "";
        string turn = IsComputerTurn ? "Black is thinking…" : side + " to move";
        if (legalMoves.Count == 0)
        {
            turn = check ? ChessConstants.Opposite(side) + " wins" : "Draw";
            status = check ? "Checkmate" : "Stalemate";
        }

        view.ShowStatus(turn, status);
        view.ShowPromotion(false, side);
        for (int file = 0; file < 8; file++)
        for (int rank = 0; rank < 8; rank++)
        {
            var square = new Vector2Int(file, rank);

            bool destination = legalMoves.Exists(move => IsDestination(move, square));
            view.Highlight(file, rank, selected == square, destination);
        }
    }
}

