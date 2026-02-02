using UnityEngine;
using UnityEngine.AI;

public class SmartFleeAI : MonoBehaviour
{
    public Transform player;
    public float fleeDistance = 10f;      // Jak daleko ma uciekać
    public float moveRadius = 15f;        // Promień, w którym szuka punktu ucieczki
    public float triggerDistance = 8f;    // Odległość, przy której zaczyna uciekać
    public float repathDelay = 1.5f;      // Co ile sekund szuka nowego punktu
    public float randomTurnAngle = 120f;  // Jak mocno może skręcać (im więcej, tym bardziej chaotyczny)

    private NavMeshAgent agent;
    private float repathTimer = 0f;
    private bool isRunning = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Zaczyna uciekać, gdy gracz jest blisko
        if (distanceToPlayer <= triggerDistance)
            isRunning = true;

        // Przestaje uciekać, gdy gracz odejdzie daleko
        else if (distanceToPlayer > triggerDistance * 1.5f)
        {
            isRunning = false;
            agent.ResetPath();
        }

        if (isRunning)
        {
            repathTimer += Time.deltaTime;

            if (repathTimer >= repathDelay)
            {
                repathTimer = 0f;
                FleeWithRandomPath();
            }
        }
    }

    void FleeWithRandomPath()
    {
        // Kierunek przeciwny od gracza
        Vector3 directionAway = (transform.position - player.position).normalized;

        // Losowy kąt odchylenia (żeby nie była to linia prosta)
        float randomAngle = Random.Range(-randomTurnAngle / 2f, randomTurnAngle / 2f);
        directionAway = Quaternion.Euler(0, randomAngle, 0) * directionAway;

        // Cel ucieczki
        Vector3 targetPos = transform.position + directionAway * fleeDistance;

        // Drobny losowy offset
        Vector3 offset = Random.insideUnitSphere * 2f;
        offset.y = 0;
        targetPos += offset;

        // Znajdź punkt na NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetPos, out hit, moveRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            Destroy(gameObject);
        }
    }
}
