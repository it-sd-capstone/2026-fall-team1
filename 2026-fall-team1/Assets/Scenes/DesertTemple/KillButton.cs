using UnityEngine;

public class KillButton : Enemy
{
    [SerializeField]
    private Enemy killTarget;

    private float buttonHealth = 1f;

    public new void AdjustHealth(int damage)
    {
        //Subtract damage and ensure health doesn't go below 0 or above maxHealth
        Debug.Log("Starting Health: " + buttonHealth);
        Debug.Log(damage + " damage taken");
        buttonHealth -= damage;
        //Kill if below 0 health
        if (buttonHealth <= 0)
        {
            killTarget.Die();
        }
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (killTarget != null && other.CompareTag("Sword")) 
    //    {
    //        Debug.Log("Trigger was entered by sword!!");
    //        killTarget.Die();
    //    }
    //}

    // Update is called once per frame
    void Update()
    {
        
    }
}
