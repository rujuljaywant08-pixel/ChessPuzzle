// File: UIManager.cs
// Attach to: Canvas (UI GameObject).
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameManager GameManager;
    public Button RestartButton;
    public TextMeshProUGUI TurnText;
    public TextMeshProUGUI StatusText;

    void Start()
    {
        RestartButton.onClick.AddListener(() => GameManager.StartNewGame());
        GameManager.TurnText = TurnText;
        GameManager.StatusText = StatusText;
    }
}