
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
        "扉が開いたね！ステージ3のギミックに移動しよう！",
        "チュートリアル完了！"
    };

    private int currentIndex = 0;

    private bool doorStepCompleted = false;

    void Start()
    {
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
        tutorialText.text = messages[currentIndex];
    }

    public void NextText()
    {
        if (currentIndex < messages.Length - 1)
        {
            currentIndex++;
            ShowText();
        }
    }
}
