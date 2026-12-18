
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PasswordChecker : MonoBehaviour
{
    [Header("暗証番号入力")]
    public TMP_InputField inputField;

    [Header("結果表示")]
    public TMP_Text resultText;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (resultText != null)
        {
            resultText.text = "暗証番号を入力して、正しい番号なら先へ進もう！";
        }
    }

    public void CheckPassword()
    {
        if (inputField == null)
        {
            Debug.LogError("InputFieldが未設定です");
            return;
        }

        // 暗証番号が不正解
        if (inputField.text != CodeGenerator.GeneratedCode)
        {
            Debug.Log("暗証番号が違います");

            if (resultText != null)
            {
                resultText.text = "暗証番号が違います";
            }

            return;
        }

        Debug.Log("暗証番号が正解しました！");

        // Stage1から来た場合
        if (CodeSceneTrigger.AdvanceToStage2)
        {
            string nextScene = CodeSceneTrigger.NextSceneName;

            if (!Application.CanStreamedLevelBeLoaded(nextScene))
            {
                Debug.LogError(nextScene + "がBuild Profilesにありません");
                return;
            }

            // チュートリアルをドアの説明へ進める
            PlayerPrefs.SetInt("TutorialProgress", 2);
            PlayerPrefs.Save();

            SceneManager.LoadScene(nextScene);
        }
        else
        {
            string returnScene = CodeSceneTrigger.ReturnSceneName;

            if (!Application.CanStreamedLevelBeLoaded(returnScene))
            {
                Debug.LogError(returnScene + "がBuild Profilesにありません");
                return;
            }

            PlayerPrefs.SetInt("DoorUnlocked", 1);
            PlayerPrefs.Save();

            SceneManager.LoadScene(returnScene);
        }
    }
}
