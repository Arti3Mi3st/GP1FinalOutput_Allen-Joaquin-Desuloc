using UnityEngine;

public class KeyManager : MonoBehaviour
{
    public GameObject Door;

    void Start()
    {
        GameSessionData.BeginLevel();

        Door.SetActive(false);
    }

    void Update()
    {
        if (GameSessionData.keysCollected >= 3)
        {
            Door.SetActive(true);
        }
    }
}
