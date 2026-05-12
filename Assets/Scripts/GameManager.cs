using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Text messageText;
    bool ended;

    void Awake()
    {
        Instance = this;
        ended = false;
        if (messageText != null) messageText.text = string.Empty;
        Time.timeScale = 1f;
    }

    public void Win()
    {
        if (ended) return;
        ended = true;
        ShowMessage("ЛИСИЦЯ В НІРЦІ — ВТЕЧА ВДАЛАСЯ!", new Color(0.2f, 0.85f, 0.2f));
        Time.timeScale = 0f;
    }

    public void Lose()
    {
        if (ended) return;
        ended = true;
        ShowMessage("ПОЛЮВАННЯ ЗАВЕРШЕНО — ПСИ НАЗДОГНАЛИ ЛИСИЦЮ", new Color(0.95f, 0.25f, 0.25f));
        Time.timeScale = 0f;
    }

    void ShowMessage(string text, Color color)
    {
        if (messageText == null) return;
        messageText.color = color;
        messageText.text = text;
    }
}
