using UnityEngine;

public class Knight : Enemy
{

    //private bool shield;
    //[SerializeField]
    //private int shieldHealth;

    [SerializeField]
    public float attackRange = 5f;
    Animator animator;
    bool attacking;
    bool checkMoving;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Awake()
    {
        animator = GetComponent<Animator>();
        attacking = false;
        checkMoving = false;

        base.Awake();
    }

    // Update is called once per frame
    void Update()
    {
        if (!attacking)
        {
            
            if (chasePlayer)
            {
                Chase();
            }
            else if (returnToSpawnTimer > 0)
            {
                ReturnToSpawnTimerUpdate();
            }
            else if (returnToSpawn)
            {
                ReturnToSpawn();
            }
            else if (onPatrol)
            {
                Patrol();
            }
        }
        else
        {
            AttackTimerUpdate();

        }
        CheckIfMoving();
        animator.SetBool("isMoving", checkMoving);

    }

    public void Chase()
    {
        Vector3 playerLocation = playerCharacter.transform.position;
        Vector3 lookDirection = (playerLocation - transform.position);
        if (Vector3.Distance(transform.position, playerLocation) < attackRange)
        {
            Attack();
        }
        else if (lookDirection != Vector3.zero)
        {

            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            playerLocation = new Vector3(playerLocation.x, playerLocation.y, playerLocation.z);
            transform.position = Vector3.MoveTowards(transform.position, playerLocation, speed * Time.deltaTime);

        }
    }

    public void CheckIfMoving()
    {
        if ((chasePlayer && !attacking) || onPatrol || returnToSpawn)
        {
            checkMoving = true;
        } else
        {
            checkMoving = false;
        }
    }

    public void Attack() 
    {
        animator.SetTrigger("isAttacking");
        attackTime = attackDelay;
        attacking = true;
    }

    public void AttackTimerUpdate()
    {
        attackTime -= Time.deltaTime;
        if (attackTime <= 0)
        {
            attacking = false;
        }
    }

    public void block() { }
}
