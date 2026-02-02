using TMPro;
using UnityEngine;

public class LaunchTrap : MonoBehaviour
{
  /*  public Transform trap;
    public float fallingSpeed = 5f;
    public float dropDistance = 10f;
    bool trapActivated = false;

    [Tooltip("Distance used to check whether the trap is touching the ground.")]
    public float groundCheckDistance = 0.1f;

    [Tooltip("Layers considered as ground. Leave default (Everything) to check all layers.")]
    public LayerMask groundLayers = ~0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
            if (trapActivated && trap.position.y > 0 && !IsTouchingGround())
        {
            trap.position = new Vector3(trap.position.x, trap.position.y - fallingSpeed * Time.deltaTime, trap.position.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Support detection by tag OR by presence of a CharacterController component on the entering object.
        if (other.CompareTag("Player"))
        {
            trapActivated = true;
            Debug.Log("Trap activated");
        }

    }

    // Returns true when there is ground within groundCheckDistance below the trap position.
    private bool IsTouchingGround()
    {
        if (trap == null) return false;

        // Raycast down from the trap position. If it hits within groundCheckDistance, consider it touching the ground.
        return Physics.Raycast(trap.position, Vector3.down, groundCheckDistance, groundLayers);
    } */

    public Rigidbody trapRigidbody;
    bool trapActivated = false;


    private void Update()
    {
        if (trapActivated)
        {
            // Enable gravity on the trap's Rigidbody to make it fall.
            trapRigidbody.useGravity = true;
        }
        if(trapRigidbody.position.y <= 1.5f)
        {
            trapRigidbody.useGravity = false;
            trapRigidbody.isKinematic = true;
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        // Support detection by tag OR by presence of a CharacterController component on the entering object.
        if (other.CompareTag("Player"))
        {
            trapActivated = true;
            Debug.Log("Trap activated");
        }

    }
}
