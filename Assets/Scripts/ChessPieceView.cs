// File: ChessPieceView.cs
// Attach to: Each piece prefab (or the piece GameObject instantiated by GameManager).
using UnityEngine;

public class ChessPieceView : MonoBehaviour
{
    public PieceType Type { get; private set; }
    public PieceColor Color { get; private set; }

    public void Initialize(PieceType type, PieceColor color, Sprite sprite)
    {
        Type = type;
        Color = color;
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 10; // pieces above board
    }
}