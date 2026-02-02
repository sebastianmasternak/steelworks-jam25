using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyChaser : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private GameObject freezeTrap;
    [SerializeField] private float spawnTrapInterval = 6f;
    [SerializeField] private float groundY = 0.1f;
    private NavMeshAgent agent;
    public static event Action OnPlayerCaught; //legacy but cannot delete without GM deleting

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (freezeTrap == null)
        {
            Debug.LogError("Error: (freezeTrap) prefab not set in Inspector on the: " + gameObject.name);
            
            enabled = false; //stop for not bugging 
            return;
        }
        StartCoroutine(SpawnTrap());
    }

    private IEnumerator SpawnTrap()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnTrapInterval);
            
            Vector3 spawnPos = transform.position;
            spawnPos.y = groundY;

            Instantiate(freezeTrap, spawnPos, Quaternion.identity);
        }
    }
    

    private void Update()
    {
        agent.SetDestination(target.position);    
    }
    
}
