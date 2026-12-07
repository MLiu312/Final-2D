using UnityEngine;

public class SongPlayer : MonoBehaviour
{
    private static SongPlayer instance;

    private void Awake()
    {
        // If an instance already exists, destroy this duplicate
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Set this as the active instance and keep it alive across scenes
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}