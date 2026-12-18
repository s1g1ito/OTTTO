using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorialcode : MonoBehaviour
{
    public void StartTutorial()
    {
        // 保存データをリセット
        PlayerPrefs.SetInt("TutorialProgress", 0);
        PlayerPrefs.Save();

        Debug.Log("チュートリアルをリセットしました");

        // Tutorialシーンへ移動
        SceneManager.LoadScene("Tutorial");
    }
}
