// File: PromotionUI.cs
// Attach to: PromotionPanel (UI Panel).
using UnityEngine;
using TMPro;

public class PromotionUI : MonoBehaviour
{
    public GameManager GameManager;
    public TextMeshProUGUI PromptText;

    private Move _pendingMove;

    public void Show(Move move)
    {
        _pendingMove = move;
        gameObject.SetActive(true);
        PromptText.text = "Promote pawn to:";
    }

    public void SelectQueen() => Complete(PieceType.Queen);
    public void SelectRook() => Complete(PieceType.Rook);
    public void SelectBishop() => Complete(PieceType.Bishop);
    public void SelectKnight() => Complete(PieceType.Knight);

    private void Complete(PieceType type)
    {
        _pendingMove.PromotionType = type;
        GameManager.TryMove(_pendingMove);
        gameObject.SetActive(false);
    }

    public void Cancel() => gameObject.SetActive(false);
}