

using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public TextMeshProUGUI tutorialText;

    private string[] messages =
    {
        "WASDのキーを押して移動しよう",
        "マウスを動かして視点を操作しよう",
        "Tabキーを押してマップを開こう",
        "Mキーを押してルートを表示しよう",
        "チュートリアル完了！"
    };

    private int currentIndex = 0;

    void Start()
    {
        ShowText();
    }

    void Update()
    {
        // Enterキーで次の文章へ
        if (Input.GetKeyDown(KeyCode.Return))
        {
            NextText();
        }
    }

    void ShowText()
    {
        tutorialText.text = messages[currentIndex];
    }

    void NextText()
    {
        if (currentIndex < messages.Length - 1)
        {
            currentIndex++;
            ShowText();
        }
    }
}
