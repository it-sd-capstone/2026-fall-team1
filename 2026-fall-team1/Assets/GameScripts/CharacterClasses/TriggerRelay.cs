using UnityEngine;
using UnityEngine.Events;

public class TriggerRelay : MonoBehaviour
{
    public string targetTag = "Player";

    public UnityEvent<Collider> onEnter;
    public UnityEvent<Collider> onExit;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(targetTag))
        {
            onEnter?.Invoke(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            onExit?.Invoke(other);
        }
    }
}
