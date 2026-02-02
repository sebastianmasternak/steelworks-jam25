using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class TrappingEnemy : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform enemyT;
    public Rigidbody trapRB;
    bool falling = false;
    public NPCBlocker npcBlocker;
    bool enemyInside = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(trapRB.useGravity == true)
        {
            falling = true;
        }
        else falling = false;

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy") && falling)
        {
            Debug.Log("Trap");
            agent.isStopped = true;
            enemyT.position = GetComponent<Transform>().position;
            npcBlocker.blocked = true;
            enemyInside = true;
        }
    }
}
