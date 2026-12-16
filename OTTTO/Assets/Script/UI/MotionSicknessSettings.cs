using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MotionSicknessSettings : MonoBehaviour
{
    [Header("‹–ìŠpİ’è")]
    public Slider fovSlider;
    public TMP_Text fovValueText;

    [Header("ƒJƒƒ‰‚Ì—h‚ê")]
    public Toggle cameraShakeToggle;

    [Header("•às‚Ìã‰º—h‚ê")]
    public Toggle headBobToggle;

    [Header("‰Šú‰»ƒ{ƒ^ƒ“")]
    public Button resetButton;

    // ‰Šúİ’è
    private const float DefaultFOV = 75f;
    private const int DefaultCameraShake = 0;
    private const int DefaultHeadBob = 0;

    private void Start()
    {
        LoadSettings();

        fovSlider.onValueChanged.AddListener(ChangeFOV);

        cameraShakeToggle.onValueChanged.AddListener(
            ChangeCameraShake
        );

        headBobToggle.onValueChanged.AddListener(
            ChangeHeadBob
        );

        resetButton.onClick.AddListener(ResetSettings);
    }

    // •Û‘¶‚³‚ê‚½İ’è‚ğ“Ç‚İ‚Ş
    private void LoadSettings()
    {
        float fov = PlayerPrefs.GetFloat(
            "FOV", DefaultFOV
        );

        bool cameraShake = PlayerPrefs.GetInt(
            "CameraShake", DefaultCameraShake
        ) == 1;

        bool headBob = PlayerPrefs.GetInt(
            "HeadBob", DefaultHeadBob
        ) == 1;

        fovSlider.SetValueWithoutNotify(fov);

        cameraShakeToggle.SetIsOnWithoutNotify(
            cameraShake
        );

        headBobToggle.SetIsOnWithoutNotify(headBob);

        fovValueText.text = fovSlider.value.ToString("F0") + "‹";
    }

    // ‹–ìŠp‚Ì•ÏX
    public void ChangeFOV(float value)
    {
        fovValueText.text = value.ToString("F0") + "‹";

        PlayerPrefs.SetFloat("FOV", value);
        PlayerPrefs.Save();
    }

    // ƒJƒƒ‰‚Ì—h‚ê
    public void ChangeCameraShake(bool value)
    {
        PlayerPrefs.SetInt(
            "CameraShake", value ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    // •às‚Ìã‰º—h‚ê
    public void ChangeHeadBob(bool value)
    {
        PlayerPrefs.SetInt(
            "HeadBob", value ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    // ‰Šúİ’è‚É–ß‚·
    public void ResetSettings()
    {
        PlayerPrefs.SetFloat("FOV", DefaultFOV);

        PlayerPrefs.SetInt(
            "CameraShake", DefaultCameraShake
        );

        PlayerPrefs.SetInt(
            "HeadBob", DefaultHeadBob
        );

        PlayerPrefs.Save();

        LoadSettings();

        Debug.Log("‰æ–ÊŒ‚¢‘Îôİ’è‚ğ‰Šú‰»‚µ‚Ü‚µ‚½");
    }
}