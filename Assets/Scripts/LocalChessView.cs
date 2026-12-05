using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class LocalChessView : MonoBehaviour
{
    // Square arrays are in rank order, from a1 to h8.
    [SerializeField] private Button[] squares;
    [SerializeField] private Image[] pieceImages;
    [SerializeField] private Button restartButton;
    [SerializeField] private Text turn;
    [SerializeField] private Text status;
    [SerializeField] private GameObject promotion;
    [SerializeField] private Button[] promotionButtons;
    [SerializeField] private Image[] promotionIcons;
    [SerializeField] private Sprite[] whitePieces;
    [SerializeField] private Sprite[] blackPieces;
    [SerializeField] private RectTransform safeArea;
    [SerializeField] private RectTransform layout;

    private static readonly PieceType[] PromotionTypes =
        { PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight };
    private static readonly Color Selected = new Color32(255, 198, 79, 120);
    private static readonly Color Destination = new Color32(50, 173, 140, 110);
    private readonly Image[] occupied = new Image[64];
    private Rect previousSafeArea;
    private Vector2Int previousScreen;

    public void Initialize(Action<int, int> onSquare, Action<PieceType> onPromote, Action onRestart)
    {
        for (int i = 0; i < squares.Length; i++)
        {
            int file = i % 8;
            int rank = i / 8;
            squares[i].onClick.AddListener(() => onSquare(file, rank));
        }
        for (int i = 0; i < promotionButtons.Length; i++)
        {
            PieceType type = PromotionTypes[i];
            promotionButtons[i].onClick.AddListener(() => onPromote(type));
        }
        restartButton.onClick.AddListener(() => onRestart());
        UpdateLayout();
    }

    public void ResetPieces(BoardState state)
    {
        for (int i = 0; i < squares.Length; i++)
        {
            var piece = state.GetPiece(i % 8, i / 8);
            var image = pieceImages[i];
            occupied[i] = piece.type == PieceType.None ? null : image;
            if (image == null) continue;
            image.transform.SetParent(squares[i].transform, false);
            image.enabled = occupied[i] != null;
            image.sprite = SpriteFor(piece.type, piece.color);
        }
    }

    public void MovePieces(Move move, PieceColor color)
    {
        int from = move.FromRank * 8 + move.FromFile;
        int to = move.ToRank * 8 + move.ToFile;
        int captured = move.IsEnPassant ? move.FromRank * 8 + move.ToFile : to;
        if (occupied[captured] != null)
        {
            occupied[captured].enabled = false;
            occupied[captured] = null;
        }

        MoveImage(from, to);
        if (move.IsPromotion) occupied[to].sprite = SpriteFor(move.PromotionType, color);
        int home = move.FromRank * 8;
        if (move.IsCastleKingside) MoveImage(home + 7, home + 5);
        if (move.IsCastleQueenside) MoveImage(home, home + 3);
    }

    private void MoveImage(int from, int to)
    {
        Image piece = occupied[from];
        piece.transform.SetParent(squares[to].transform, false);
        occupied[to] = piece;
        occupied[from] = null;
    }

    private Sprite SpriteFor(PieceType type, PieceColor color) =>
        (color == PieceColor.White ? whitePieces : blackPieces)[(int)type];

    public void Highlight(int file, int rank, bool selected, bool destination)
    {
        squares[rank * 8 + file].targetGraphic.color =
            selected ? Selected : destination ? Destination : Color.clear;
    }

    public void ShowStatus(string currentTurn, string message)
    {
        turn.text = currentTurn;
        status.text = message;
    }

    public void ShowPromotion(bool visible, PieceColor color)
    {
        if (visible)
        {
            for (int i = 0; i < PromotionTypes.Length; i++)
                promotionIcons[i].sprite = SpriteFor(PromotionTypes[i], color);
        }
        promotion.SetActive(visible);
    }

    private void LateUpdate()
    {
        if (layout != null) UpdateLayout();
    }

    private void UpdateLayout()
    {
        var screen = new Vector2Int(Screen.width, Screen.height);
        Rect area = Screen.safeArea;
        if (screen.x <= 0 || screen.y <= 0 || area.width <= 0 || area.height <= 0) return;
        if (screen == previousScreen && area == previousSafeArea) return;

        previousScreen = screen;
        previousSafeArea = area;
        Stretch(safeArea, new Vector2(area.xMin / screen.x, area.yMin / screen.y),
            new Vector2(area.xMax / screen.x, area.yMax / screen.y));
        float scale = Mathf.Min(area.width / 744f, area.height / 964f);
        layout.localScale = Vector3.one * scale;
    }

    private static void Stretch(RectTransform element, Vector2 min, Vector2 max)
    {
        element.anchorMin = min;
        element.anchorMax = max;
        element.offsetMin = element.offsetMax = Vector2.zero;
    }
}

