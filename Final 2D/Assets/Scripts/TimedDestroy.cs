using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime;
    private float _current;

    void OnEnable()
    {
        _current = _lifetime;
    }
    void Update()
    {
        _current -= Time.deltaTime;
        if (_current < 0)
        {
            gameObject.SetActive(false);
        }
    }
}
