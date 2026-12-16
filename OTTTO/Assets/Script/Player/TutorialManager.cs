
using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    [Header("UI Settings")]
    public TextMeshProUGUI tutorialText;

    [Header("ギミック設定")]
    public DoorMove targetDoor;

    private string[] messages =
    {
        "Eキーで箱を持って感圧板に置いて扉を開けてみよう！",
        "扉が開いたね！次は暗証番号を入力して先へ進もう！",
        "暗証番号を入力して、正しい番号なら次のステージへ進めるよ！",
        "チュートリアル完了！"
    };

    private int currentIndex = 0;
    private bool doorStepCompleted = false;

    private const string TutorialKey = "TutorialProgress";

    void Start()
    {
        // 保存されている進行状況を読み込む
        currentIndex = PlayerPrefs.GetInt(TutorialKey, 0);

        // 範囲外の数値を防止
        currentIndex = Mathf.Clamp(currentIndex, 0, messages.Length - 1);

        if (currentIndex >= 1)
        {
            doorStepCompleted = true;
        }

        ShowText();
    }

    void Update()
    {
        if (currentIndex == 0 && !doorStepCompleted)
        {
            if (targetDoor != null && targetDoor.IsOpen)
            {
                doorStepCompleted = true;
                NextText();
            }
        }
    }

    void ShowText()
    {
        if (tutorialText != null)
        {
            tutorialText.text = messages[currentIndex];
        }
    }

    public void NextText()
    {
        if (currentIndex < messages.Length - 1)
        {
            currentIndex++;

            // 進行状況を保存
            PlayerPrefs.SetInt(TutorialKey, currentIndex);
            PlayerPrefs.Save();

            ShowText();
        }
    }

    // チュートリアルを最初からやり直す場合に使用
    public void ResetTutorial()
    {
        currentIndex = 0;
        doorStepCompleted = false;

        PlayerPrefs.SetInt(TutorialKey, 0);
        PlayerPrefs.Save();

        ShowText();
    }
}
