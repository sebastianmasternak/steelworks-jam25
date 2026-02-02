using UnityEngine;

public class DeathManage : MonoBehaviour
{
    public DeathController deathController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            deathController.activated = true;
        }

    }
}
