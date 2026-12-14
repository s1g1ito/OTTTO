
using UnityEngine;
using UnityEngine.UI;

public class OptionController : MonoBehaviour
{
    [Header("表示するパネル")]
    public GameObject operationPanel;
    public GameObject settingPanel;
    public GameObject gameyoiPanel;

    [Header("ボタン")]
    public Image operationButtonImage;
    public Image settingButtonImage;
    public Image gameyoiButtonImage;

    [Header("ボタンの色")]
    public Color selectedColor = new Color(0.3f, 0.6f, 1f);
    public Color normalColor = Color.white;

    // 操作説明
    public void ShowOperation()
    {
        operationPanel.SetActive(true);
        settingPanel.SetActive(false);
        gameyoiPanel.SetActive(false);

        operationButtonImage.color = selectedColor;
        settingButtonImage.color = normalColor;
        gameyoiButtonImage.color = normalColor;
    }

    // 画面設定
    public void ShowSetting()
    {
        operationPanel.SetActive(false);
        settingPanel.SetActive(true);
        gameyoiPanel.SetActive(false);

        operationButtonImage.color = normalColor;
        settingButtonImage.color = selectedColor;
        gameyoiButtonImage.color = normalColor;
    }

    // 画面酔い対策
    public void ShowGameyoi()
    {
        operationPanel.SetActive(false);
        settingPanel.SetActive(false);
        gameyoiPanel.SetActive(true);

        operationButtonImage.color = normalColor;
        settingButtonImage.color = normalColor;
        gameyoiButtonImage.color = selectedColor;
    }
}
