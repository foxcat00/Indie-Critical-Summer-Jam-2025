using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimator = GetComponentInChildren<Animator>();
        currentHealth = startingHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if(!isDead)
        {
            if (attackTimer > 0)
            {
                attackTimer -= 1;
            }
            enemyAnimator.SetFloat("MoveSpeed", agent.velocity.magnitude);
            if (playerTransform != null)
            {
                agent.SetDestination(playerTransform.position);
                if (Vector3.Distance(transform.position, playerTransform.position) <= 3 && attackTimer <= 0)
                {
                    Attack();
                }
            }
        }
        
    }

    public Animator enemyAnimator;
    public float currentSpeed;
    public NavMeshAgent agent;
    public SphereCollider noticeTrigger;
    public Transform playerTransform;
    public float attackSpeed;
    public float attackTimer;
    public float attackDamage;
    public float startingHealth;
    public float currentHealth;
    bool isDead = false;

    private void OnTriggerEnter(Collider other)
    {
        if(!isDead)
        {
            if (other.gameObject.tag == "Player")
            {
                playerTransform = other.gameObject.transform;
                //agent.SetDestination(playerTransform.position);
            }
        }
        
    }

    void Attack()
    {
        enemyAnimator.SetTrigger("Attack");
        attackTimer = attackSpeed;
        playerTransform.gameObject.GetComponent<PlayerStatistics>().TakeDamage(attackDamage);
    }
    public void TakeDamage(float damage)
    {
        if(!isDead)
        {
            currentHealth -= damage;
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
    }

    void Die()
    {
        isDead = true;
        enemyAnimator.SetBool("Dead", true);
    }
}
