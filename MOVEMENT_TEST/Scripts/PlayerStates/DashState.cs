using UnityEngine;

public class DashState : BaseState
{
    private Vector3 dashDirection;
    private Vector3 preDashVelocity;
    private bool dashDirectionSet = false;
    private bool inputDisabled = false;

    public override void Enter(MyCharacterController character)
    {
        Debug.Log("Entering Dash State");

        // Store pre-dash velocity to restore later
        preDashVelocity = character.velocity;

        // Set dash movement properties
        character.currentMoveSpeed = character.dashSpeed;

        // Set dash time
        character.dashTime = character.dashTimeRef;

        // Decrease available dashes
        character.nbDashAllowed -= 1;

        // Disable input during dash (like in original Godot code)
        inputDisabled = true;

        // Set dash direction based on input
        if (character.inputDirection != Vector2.zero)
        {
            // Calculate camera-relative dash direction
            Vector3 cameraForward = character.cameraHolder.forward;
            Vector3 cameraRight = character.cameraHolder.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            if (cameraForward.magnitude < 0.1f)
            {
                float yRotation = character.cameraHolder.eulerAngles.y * Mathf.Deg2Rad;
                cameraForward = new Vector3(Mathf.Sin(yRotation), 0f, Mathf.Cos(yRotation));
                cameraRight = new Vector3(Mathf.Cos(yRotation), 0f, -Mathf.Sin(yRotation));
            }
            else
            {
                cameraForward.Normalize();
                cameraRight.Normalize();
            }

            dashDirection = (cameraForward * character.inputDirection.y) + (cameraRight * character.inputDirection.x);
            dashDirection.Normalize();
        }
        else
        {
            // Default forward dash if no input
            dashDirection = character.cameraHolder.forward;
            dashDirection.y = 0f;
            dashDirection.Normalize();
        }

        dashDirectionSet = true;

        // Set character mesh to normal size (in case coming from crouch/slide state)
        character.Motor.SetCapsuleDimensions(.5f, 2f, 1f);

        Debug.Log($"Dash direction: {dashDirection}, Remaining dashes: {character.nbDashAllowed}");
    }

    public override void Exit(MyCharacterController character)
    {
        // Restore pre-dash velocity (for smooth transitions)
        character.velocity = preDashVelocity;

        // Start dash cooldown
        character.timeBeforeCanDashAgain = character.timeBeforeCanDashAgainRef;

        // Re-enable input
        inputDisabled = false;

        // Reset dash direction flag
        dashDirectionSet = false;

        Debug.Log("Exiting Dash State - Input re-enabled");
    }

    public override void Update(MyCharacterController character, float deltaTime)
    {
        // Handle dash timing
        HandleDashTimer(character, deltaTime);

        // Apply dash movement
        ApplyDashMovement(character);

        // Check if dash time is over
        if (character.dashTime <= 0)
        {
            // Transition to appropriate state based on grounding
            if (character.Motor.GroundingStatus.IsStableOnGround)
            {
                // Check if there's input to determine next state
                if (character.inputDirection != Vector2.zero)
                {
                    character.stateMachine.ChangeState(character.runstate, character);
                }
                else
                {
                    character.stateMachine.ChangeState(character.idleState, character);
                }
            }
            else
            {
                // In air - transition based on Y velocity
                if (character.velocity.y >= 0f)
                    character.stateMachine.ChangeState(character.jumpState, character);
                else
                    character.stateMachine.ChangeState(character.inAirState, character);
            }
        }
    }

    public override void HandleInput(MyCharacterController character)
    {
        // During dash, most input is disabled (like in original Godot code)
        // But they can still jump (optional feature from original code)
        if (!inputDisabled)
        {
            if (Input.GetButtonDown("Jump"))
            {
                character.jump(0f, false);
                character.jumpBuffering();
            }

            // Allow dash chaining if available
            if (Input.GetKeyDown(KeyCode.F) && character.nbDashAllowed > 0 && character.timeBeforeCanDashAgain <= 0)
            {
                // Reset dash to start a new one
                character.dashTime = character.dashTimeRef;
                character.nbDashAllowed -= 1;

                // Recalculate dash direction based on current input
                if (character.inputDirection != Vector2.zero)
                {
                    Vector3 cameraForward = character.cameraHolder.forward;
                    Vector3 cameraRight = character.cameraHolder.right;

                    cameraForward.y = 0f;
                    cameraRight.y = 0f;

                    if (cameraForward.magnitude < 0.1f)
                    {
                        float yRotation = character.cameraHolder.eulerAngles.y * Mathf.Deg2Rad;
                        cameraForward = new Vector3(Mathf.Sin(yRotation), 0f, Mathf.Cos(yRotation));
                        cameraRight = new Vector3(Mathf.Cos(yRotation), 0f, -Mathf.Sin(yRotation));
                    }
                    else
                    {
                        cameraForward.Normalize();
                        cameraRight.Normalize();
                    }

                    dashDirection = (cameraForward * character.inputDirection.y) + (cameraRight * character.inputDirection.x);
                    dashDirection.Normalize();
                }

                Debug.Log($"Dash chained! New direction: {dashDirection}, Remaining dashes: {character.nbDashAllowed}");
            }
        }
        else
        {
            // Limited input during dash - only jump allowed
            if (Input.GetButtonDown("Jump"))
            {
                character.jump(0f, false);
                character.jumpBuffering();
            }
        }
    }

    private void HandleDashTimer(MyCharacterController character, float deltaTime)
    {
        if (character.dashTime > 0)
        {
            character.dashTime -= deltaTime;
        }
    }

    private void ApplyDashMovement(MyCharacterController character)
    {
        if (dashDirectionSet)
        {
            // Apply dash velocity in the locked direction
            character.velocity.x = dashDirection.x * character.dashSpeed;
            character.velocity.z = dashDirection.z * character.dashSpeed;

            // Set Y velocity to 0 to prevent gravity affecting dash (like in original)
            if (character.Motor.GroundingStatus.IsStableOnGround)
            {
                character.velocity.y = 0f;
            }
            // In air, allow some Y velocity but reduced
            else
            {
                character.velocity.y *= 0.5f; // Reduce vertical velocity during air dash
            }
        }
    }
}