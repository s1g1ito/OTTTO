
using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public TextMeshProUGUI tutorialText;

    private string[] messages =
    {
        "WASDキーで移動してみよう！",
        "指定されたエリアに進んでみよう！",
        "Tabキーを押してみよう！",
        "チュートリアル完了！"
    };

    private int currentIndex = 0;

    void Start()
    {
        ShowText();
    }

    void ShowText()
    {
        tutorialText.text = messages[currentIndex];
    }

    // 他のスクリプトから呼び出す
    public void NextText()
    {
        if (currentIndex < messages.Length - 1)
        {
            currentIndex++;
            ShowText();
        }
    }
}
