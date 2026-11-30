using UnityEngine;

public class DeathPit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Character"))
        {
            other.GetComponent<Character>().Die();
        } else if(other.CompareTag("Player"))
        {
            other.GetComponent<Player>().Die();
        }

    }
}
