using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyChaser2 : MonoBehaviour
{
    [SerializeField] private Transform target;
    private NavMeshAgent agent;
    public static event Action OnPlayerCaught;
    public float timer = 5f;
    private float actualTime = 0f;
    public float lowSpeed = 4f;
    public float highSpeed = 8f;
    public float actualSpeed;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = highSpeed;
        actualSpeed = agent.speed;
    }
    

    private void Update()
    {
        actualSpeed = agent.speed;
        agent.SetDestination(target.position);

        actualTime += Time.deltaTime;
        if (actualTime >= timer)
        {
            actualTime = 0f;
            if(agent.speed == highSpeed)
                agent.speed = lowSpeed;
            else if(agent.speed == lowSpeed)
                agent.speed = highSpeed;
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //Debug.Log(other.gameObject.name);  
            OnPlayerCaught?.Invoke();
        }
        
    }
}
