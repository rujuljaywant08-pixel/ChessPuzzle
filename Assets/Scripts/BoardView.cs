// File: BoardView.cs
// Attach to: The Board GameObject (with the board SpriteRenderer).
using UnityEngine;

public class BoardView : MonoBehaviour
{
    [Header("Board bounds (auto-calculated if zero)")]
    public float BoardLeft = 0f;
    public float BoardBottom = 0f;
    public float SquareSize = 1f;

    private SpriteRenderer _sr;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        if (_sr != null && _sr.sprite != null && SquareSize <= 0f)
        {
            var bounds = _sr.bounds;
            SquareSize = bounds.size.x / 8f;
            BoardLeft = bounds.min.x;
            BoardBottom = bounds.min.y;
        }
    }

    public Vector3 SquareToWorld(int file, int rank)
    {
        return new Vector3(
            BoardLeft + (file + 0.5f) * SquareSize,
            BoardBottom + (rank + 0.5f) * SquareSize,
            0f);
    }

    public Vector2Int WorldToSquare(Vector3 worldPos)
    {
        int file = Mathf.FloorToInt((worldPos.x - BoardLeft) / SquareSize);
        int rank = Mathf.FloorToInt((worldPos.y - BoardBottom) / SquareSize);
        return new Vector2Int(file, rank);
    }

    public bool IsValidSquare(int file, int rank) =>
        file >= 0 && file < 8 && rank >= 0 && rank < 8;
}