
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    [Title("Game UI Reference")]
    [SerializeField]
    private GameUIController gameUIController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameSessionData.keysCollected >= 3)
            {
                gameUIController.CompleteLevel();

                SceneManager.LoadScene("FeedbackScene");
            }
        }
    }
}
