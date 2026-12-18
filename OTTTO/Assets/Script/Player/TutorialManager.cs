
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
        "ステージ1のギミックへ行って暗証番号を入力して先へ進もう！",
        "暗証番号を入力して、正しい番号なら次のステージへ進めるよ！",
        "次はEキーで箱を持って感圧板に置いて扉を開けてみよう！",
        "扉が開いたね。次はパズルピースを集めパズルを完成させてみよう！",
        "チュートリアル完了！"
    };

    private int currentIndex = 0;
    private bool doorStepCompleted = false;

    private const string TutorialKey = "TutorialProgress";

    void Start()
    {
        // 保存した進行状況を読み込む
        LoadProgress();

        // 表示するテキストを更新
        ShowText();

        Debug.Log("現在のチュートリアル番号：" + currentIndex);
    }

    void Update()
    {
        // ドアギミックの段階だけドアの開閉を確認
        if (currentIndex == 2 && !doorStepCompleted)
        {
            if (targetDoor != null && targetDoor.IsOpen)
            {
                doorStepCompleted = true;
                NextText();
            }
        }
    }

    // 進行状況を読み込む
    void LoadProgress()
    {
        currentIndex = PlayerPrefs.GetInt(TutorialKey, 0);

        currentIndex = Mathf.Clamp(
            currentIndex, 0, messages.Length - 1);

        doorStepCompleted = currentIndex >= 3;
    }

    // 進行状況を保存する
    void SaveProgress()
    {
        PlayerPrefs.SetInt(TutorialKey, currentIndex);
        PlayerPrefs.Save();
    }

    // テキスト表示
    void ShowText()
    {
        if (tutorialText != null)
        {
            tutorialText.text = messages[currentIndex];
        }
        else
        {
            Debug.LogError("Tutorial Textが設定されていません");
        }
    }

    // 次のテキストへ
    public void NextText()
    {
        if (currentIndex < messages.Length - 1)
        {
            currentIndex++;

            SaveProgress();
            ShowText();
        }
    }

    // チュートリアルを最初からやり直す
    public void ResetTutorial()
    {
        currentIndex = 0;
        doorStepCompleted = false;

        SaveProgress();
        ShowText();
    }
}
