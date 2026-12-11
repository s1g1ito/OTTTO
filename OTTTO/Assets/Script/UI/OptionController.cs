
using UnityEngine;
using UnityEngine.UI;

public class OptionController : MonoBehaviour
{
    [Header("表示するパネル")]
    public GameObject operationPanel;
    public GameObject settingPanel;

    [Header("ボタン")]
    public Image operationButtonImage;
    public Image settingButtonImage;

    [Header("ボタンの色")]
    public Color selectedColor = new Color(0.3f, 0.6f, 1f);
    public Color normalColor = Color.white;

    // 操作説明
    public void ShowOperation()
    {
        operationPanel.SetActive(true);
        settingPanel.SetActive(false);

        operationButtonImage.color = selectedColor;
        settingButtonImage.color = normalColor;
    }

    // 画面設定
    public void ShowSetting()
    {
        operationPanel.SetActive(false);
        settingPanel.SetActive(true);

        operationButtonImage.color = normalColor;
        settingButtonImage.color = selectedColor;
    }
}
