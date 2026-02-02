using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float basicSpeed = 5f;
    public float basicSprintSpeed = 5f;
    // Key used to sprint
    public KeyCode sprintKey = KeyCode.LeftShift;
    // Jumping & gravity
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;
    //speed
    float currentSpeed;
    private float speedMultiplier = 1f;
    // vertical velocity used for jumping & gravity
    float verticalVelocity;
    //coroutines
    private Coroutine activeSlowCoroutine;
    void Start()
    {
        // ensure controller reference
        if (controller == null) controller = GetComponent<CharacterController>();

        currentSpeed = basicSpeed;
        verticalVelocity = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // prevent diagonal movement from being faster than straight movement
        if (move.magnitude > 1f) move.Normalize();

        // basic sprint: hold sprintKey (LeftShift by default) while moving forward (z > 0)
        bool wantsToSprint = Input.GetKey(sprintKey) && z > 0f && move.sqrMagnitude > 0f;
        currentSpeed = wantsToSprint ? basicSprintSpeed : basicSpeed;

        // horizontal movement (without vertical component)
        Vector3 horizontalVelocity = move * currentSpeed;

        // grounded handling: small negative velocity to keep the controller grounded
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // jump input
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            // v = sqrt(2 * height * -gravity)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        // combine horizontal and vertical, then move
        Vector3 finalVelocity = horizontalVelocity;
        finalVelocity.y = verticalVelocity;

        controller.Move(finalVelocity * (speedMultiplier * Time.deltaTime));
    }
    
    public void ApplySlow(float newMultiplier, float duration)
    {
        if (activeSlowCoroutine != null)
        {
            StopCoroutine(activeSlowCoroutine);
        }
        
        activeSlowCoroutine = StartCoroutine(SlowDownRoutine(newMultiplier, duration));
    }
    
    private IEnumerator SlowDownRoutine(float multiplier, float duration)
    {
        SetSpeedMultiplier(multiplier);
        yield return new WaitForSeconds(duration);
        SetSpeedMultiplier(1.0f);
        activeSlowCoroutine = null;
    }

    public void SetSpeedMultiplier(float newMultiplier)
    {
        speedMultiplier = newMultiplier;
    }
}