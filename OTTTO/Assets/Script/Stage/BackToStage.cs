using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToStage : MonoBehaviour
{
    [Header("ˆÚ“®æƒV[ƒ“")]
    public string sceneName = "Stage";

    public void ReturnToStage()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("yBackToStagezˆÚ“®æƒV[ƒ“–¼‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "yBackToStagez" +
                sceneName +
                " ‚ªBuild Profiles‚É‚ ‚è‚Ü‚¹‚ñ"
            );

            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}