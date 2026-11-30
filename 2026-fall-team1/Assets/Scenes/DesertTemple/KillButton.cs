using UnityEngine;

public class KillButton : Enemy
{
    [SerializeField]
    private Enemy killTarget;

    private float buttonHealth = 1f;

    public void AdjustHealth(int damage)
    {
        //Subtract damage and ensure health doesn't go below 0 or above maxHealth
        Debug.Log("Starting Health: " + buttonHealth);
        Debug.Log(damage + " damage taken");
        buttonHealth -= damage;
        //Kill if below 0 health
        if (buttonHealth <= 0)
        {
            killTarget.GetComponent<Enemy>().Die();
        }
        gameObject.SetActive(false);

    }

}
