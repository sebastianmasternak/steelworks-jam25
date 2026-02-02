using UnityEngine;

public class FreezingTrapScript : MonoBehaviour
{
    [SerializeField] private float slowAmount = 0.6f;
    [SerializeField] private float slowDuration = 2.0f;
   
    private bool hasTriggered = false; // for working only one time
   
    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true; 
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
         
            if (player != null) 
            {
                player.ApplySlow(slowAmount, slowDuration);
                hasTriggered = true;
                
                Destroy(gameObject);
            }
        }
    }
}