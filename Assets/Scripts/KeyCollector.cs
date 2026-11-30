using UnityEngine;

public class KeyCollector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameSessionData.keysCollected >= 3)
                return;

            GameSessionData.keysCollected++;

            Destroy(gameObject);
        }
    }
}
