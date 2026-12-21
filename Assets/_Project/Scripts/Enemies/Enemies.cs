using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float sightRange = 8f;
    [SerializeField] private float loseRange = 12f;

    private NavMeshAgent agent;
    private Transform player;
    private PlayerCarry carry;
    private bool chasing;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            carry = player.GetComponent<PlayerCarry>();
        }

        GoToRandomPoint();
    }

    public void Setup(Transform[] points, float speed)
    {
        patrolPoints = points;

        if (agent != null)
            agent.speed = speed;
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
                GoToRandomPoint();
            }

            if (chasing)
            {
                agent.SetDestination(player.position);
                return;
            }
        }

        if (Arrived())
            GoToRandomPoint();
    }

    void GoToRandomPoint()
    {
        int i = Random.Range(0, patrolPoints.Length);

        if (patrolPoints[i] != null)
            agent.SetDestination(patrolPoints[i].position);
    }

    bool Arrived()
    {
        return !agent.pathPending &&
               agent.remainingDistance < 0.5f;
    }
}