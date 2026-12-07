using Unity.Mathematics;
using UnityEngine;

public class Enemy : Character
{
    [Header("Enemy Reference")]
    [SerializeField]
    private int aggroRange;
    [SerializeField]
    Transform[] patrolPath;
    [SerializeField]
    public GameObject playerCharacter;
    [SerializeField]
    public float attackDelay = 5f;
    [SerializeField]
    public float returnToSpawnDelay = 5f;
    // Home location 
    protected Vector3 SpawnLocation;
    private GameObject aggroSphere;
    // Chasing and Attacking
    protected bool chasePlayer;
    protected bool touchingPlayer;
    protected float attackTime;
    protected float turnSpeed;
    protected int attackDamage = 5;
    // Returning Home after attacking
    protected float returnToSpawnTimer;
    protected bool returnToSpawn;
    protected bool onPatrol;
    // Patrol
    protected float waitTime = 1f;
    protected int currentIndex;
    protected float waitTimer;
    private float knockbackForce = 5f;
    private GameObject aggroLight;
    

    protected override void Awake()
    {
        chasePlayer = false;
        touchingPlayer = false;
        attackTime = 0f;
        turnSpeed = 10f;
        returnToSpawnTimer = 0f;
        returnToSpawn = false;
        if (patrolPath.Length > 0)
        {
            onPatrol = true;
        } else
        {
            onPatrol = false;
        }
        currentIndex = 0;
        waitTimer = 0f;
        SpawnLocation = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        Transform aggroTransform = transform.Find("Aggro");
        if (aggroTransform != null)
        {
            aggroSphere = aggroTransform.gameObject;
            aggroSphere.transform.localScale *= aggroRange;
        }
        
        Transform pointLight = transform.Find("AggroLight");
        if (pointLight != null)
        {
            aggroLight = pointLight.gameObject;
            aggroLight.SetActive(false);
        }
        base.Awake();
    }

    public void OnAggroEnter(Collider playerCollider)
    {
        onPatrol = false;
        chasePlayer = true;
        if (aggroLight) { aggroLight.SetActive(true); }       
    }

    public void onAggroExit(Collider playerCollidere)
    {
        chasePlayer = false;
        returnToSpawnTimer = returnToSpawnDelay;
        if (aggroLight) { aggroLight.SetActive(false); }
    }

    public void onContactEnter(Collider playerCollider)
    {
        touchingPlayer = true;
        if ( playerCharacter.GetComponent<Player>())
        {
            playerCharacter.GetComponent<Player>().AdjustHealth(attackDamage);

            // Bounce the enemy back a bit
            Rigidbody rbEnemy = GetComponent<Rigidbody>();
            Vector3 direction = (playerCharacter.transform.position - transform.position).normalized;
            direction.y = 0f;

            rbEnemy.linearVelocity = Vector3.zero;
            rbEnemy.AddForce(-direction * knockbackForce, ForceMode.Impulse);

        }
    }

    public void onContactExit(Collider playerCollider)
    {
        touchingPlayer = false;
    }

    public void ReturnToSpawn()
    {
        Vector3 lookDirection = (transform.position - SpawnLocation).normalized;
        if ( lookDirection != Vector3.zero)
        {
            quaternion targetRotation = Quaternion.LookRotation(SpawnLocation, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, SpawnLocation, speed * Time.deltaTime);
        }
        if (transform.position == SpawnLocation) 
        { 
            returnToSpawn = false;
            if (patrolPath.Length > 0)
            {
                onPatrol = true;
            }
            Debug.Log("Enemy made it home");
        }
    }

    public override void Die() 
    {
        Destroy(gameObject);
    }
    public void Patrol() 
    {
        if (patrolPath.Length == 0) { return; }

        Transform target = patrolPath[currentIndex];

        // move toward the target waypoint
        Vector3 lookDirection = target.position - transform.position;
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
        //transform.position = Vector3.MoveTowards( transform.position, target.position, speed * Time.deltaTime);

        // Check if at the waypoint
        if (Vector3.Distance(transform.position, target.position) < .5f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                currentIndex = (currentIndex +1) % patrolPath.Length;
                waitTimer = 0f;
            }
        } else
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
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
}
