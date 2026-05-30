using UnityEngine;

public class Caveman : Enemy
{
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float detectionRange = 10f;

    private enum State { Patrolling, Chasing, Attacking }
    private State currentState = State.Patrolling;
    private GameObject player;

    protected override void Start()
    {
        base.Start();
        moneyReward = 111f; // Standard caveman reward
        enemyName = "Caveman";
        if (elementType == ElementType.Water)
            enemyName = "Water Caveman";
    }

    private void Update()
    {
        if (isDead) return;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");

        UpdateState();
    }

    private void UpdateState()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if (distanceToPlayer <= attackRange)
        {
            currentState = State.Attacking;
            Attack(player);
        }
        else if (distanceToPlayer <= detectionRange)
        {
            currentState = State.Chasing;
            ChasePlayer();
        }
        else
        {
            currentState = State.Patrolling;
        }
    }

    private void ChasePlayer()
    {
        Vector3 directionToPlayer = (player.transform.position - transform.position).normalized;
        transform.position += directionToPlayer * patrolSpeed * Time.deltaTime;
    }

    public override void Attack(GameObject target)
    {
        base.Attack(target);
        // Implement actual attack logic here
    }
}
