
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToStageTutorial : MonoBehaviour
{
    public void ReturnToStage()
    {
        SceneManager.LoadScene("Tutorial");
    }
}
