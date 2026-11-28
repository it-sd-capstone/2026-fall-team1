using System.Collections;
using UnityEditor.VersionControl;
using UnityEngine;

public class Duck : Enemy
{

    [SerializeField]
    private int flyHeight;
    [SerializeField]
    private GameObject ground;
    [SerializeField]
    private float attackRange = 2.5f;
    [SerializeField]
    private float attackSize = 1f;
    [SerializeField]
    private LayerMask playerLayer;
    private bool attacking;
    private Collider[] hitPlayer;
    private bool playerHit;
    private Transform attackPoint;
    private int attackDamage = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Awake()
    {
        attacking = false;
        base.Awake();
        hitPlayer = null;
        playerHit = false;
        attackPoint = transform.Find("AttackPoint");
        if (attackPoint != null)
        { Debug.Log("Duck AttackPoint found"); }
    }

    // Update is called once per frame
    void Update()
    {
        if (!attacking)
        {
            if (chasePlayer && !touchingPlayer)
            {
                Chase();
            }
            else if (returnToSpawnTimer > 0)
            {
                ReturnToSpawnTimerUpdate();
            } else if (returnToSpawn)
            {
                ReturnToSpawn();
            }
        } else
        {
            AttackTimerUpdate();

        }
    }

    public void Chase()
    {
        Vector3 playerLocation = playerCharacter.transform.position;
        Vector3 lookDirection = (playerLocation - transform.position);
        if (Vector3.Distance(transform.position, playerLocation) < attackRange)
        {
            Debug.Log("attack called");
            Attack();
        }
        else if (lookDirection != Vector3.zero)
        {
            
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed*Time.deltaTime);
            playerLocation = new Vector3(playerLocation.x, (playerLocation.y + flyHeight), playerLocation.z);
            transform.position = Vector3.MoveTowards(transform.position, playerLocation, speed * Time.deltaTime);
            
        }
    }

    public void Attack()
    {
        attacking=true;
        attackTime = attackDelay;
        float launchForce = 10f;
        Debug.Log("Attack Started");

        // Play attack animation

        // Perform attack movement

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        Vector3 targetDirection = (playerCharacter.transform.position - transform.position).normalized;
        Vector3 launchVector = (targetDirection * launchForce);
        rb.AddForce(launchVector, ForceMode.Impulse);

    }

    public void AttackTimerUpdate()
    {
        attackTime -= Time.deltaTime;
        if (attackTime <= attackDelay/2)
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
        }
        if (attackTime <= 0)
        {
            attacking = false;
            playerHit = false;
            hitPlayer = null;
            Debug.Log("Attack Finished");
        } 
    }

    public void CheckForHitPlayer(Collider other)
    {
        if (!playerHit && other.GetComponent<Player>())
        {
            playerHit = true;
            other.GetComponent<Player>().AdjustHealth(attackDamage);
        }
    }


    public void ReturnToSpawnTimerUpdate()
    {
        returnToSpawnTimer -= Time.deltaTime;
        if (returnToSpawnTimer <= 0)
        {
            returnToSpawn = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackSize);
    }

    public void swim() { }
    public void fly() { }
}
