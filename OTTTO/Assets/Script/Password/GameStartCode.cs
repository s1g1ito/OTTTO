
using UnityEngine;

public class GameStartCode : MonoBehaviour
{
    private void Awake()
    {
        // チュートリアルの進行状況をリセット
        PlayerPrefs.SetInt("TutorialProgress", 0);
        PlayerPrefs.Save();

        // 暗証番号を生成
        CodeGenerator.Generate();
    }
}
