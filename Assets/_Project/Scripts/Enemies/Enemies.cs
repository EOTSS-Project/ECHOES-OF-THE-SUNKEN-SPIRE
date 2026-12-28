using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float sightRange = 8f;
    [SerializeField] private float loseRange = 12f;
    [SerializeField] private float patrolSpeed = 1.1f; // calm on patrol, the wave speed is for chasing

    private NavMeshAgent agent;
    private Transform player;
    private PlayerCarry carry;
    private bool chasing;
    private int nextPoint;
    private float chaseSpeed;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        chaseSpeed = agent.speed;
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            carry = player.GetComponent<PlayerCarry>();
        }

        GoToNextPoint();
    }

    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;

        chaseSpeed = speed;
    }

    void Update()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        bool wantsCrystal = carry == null || carry.IsCarrying();

        if (player != null)
        {
            float distance = Vector3.Distance(
                transform.position, player.position);

            if (!chasing && wantsCrystal && distance < sightRange)
                chasing = true;

            if (chasing && (!wantsCrystal || distance > loseRange))
            {
                chasing = false;
                GoToNextPoint();
            }

            agent.speed = chasing ? chaseSpeed : patrolSpeed;

            if (chasing)
            {
                agent.SetDestination(player.position);
                return;
            }
        }

        if (Arrived())
            GoToNextPoint();
    }

    void GoToNextPoint()
    {
        // In order, so the enemy walks the whole edge back and forth
        int i = nextPoint % patrolPoints.Length;
        nextPoint = i + 1;

        if (patrolPoints[i] != null)
            agent.SetDestination(patrolPoints[i].position);
    }

    bool Arrived()
    {
        return !agent.pathPending &&
               agent.remainingDistance < 0.15f;
    }
}