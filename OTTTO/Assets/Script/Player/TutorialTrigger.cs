
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public TutorialManager tutorialManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialManager.NextText();

            // ˆê“x‚¾‚¯”½‰ž‚³‚¹‚é
            gameObject.SetActive(false);
        }
    }
}

