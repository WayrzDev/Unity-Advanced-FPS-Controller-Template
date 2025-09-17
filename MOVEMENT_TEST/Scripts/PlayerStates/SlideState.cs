using UnityEngine;

public class SlideState : BaseState
{
    public override void Enter(MyCharacterController character)
    {
        Debug.Log("Entering Slide State");

        // Set slide movement properties
        character.currentMoveSpeed = character.slideSpeed;
        character.currentMoveAcceleration = character.CrouchAcceleration; // Use crouch acceleration for slide
        character.currentMoveDeceleration = character.CrouchDeceleration; // Use crouch deceleration for slide

        // Set capsule to crouch size
        character.Motor.SetCapsuleDimensions(.5f, 1.01f, 0.5f);
        character.isSliding = true;

        // Check if starting on ground and going downhill/flat
        bool canSlideOnGround = character.Motor.GroundingStatus.IsStableOnGround &&
                               character.lastFramePosition.y >= character.transform.position.y;

        // Add slide speed boost when starting on ground
        if (canSlideOnGround)
        {
            character.desiredMoveSpeed += character.slideSpeedAddon;
            character.startSlideInAir = false;
        }
        else if (!character.Motor.GroundingStatus.IsStableOnGround)
        {
            character.startSlideInAir = true;
            // Para slide no ar, também dar um boost de velocidade
            character.desiredMoveSpeed += character.slideSpeedAddon * 0.7f; // Boost menor no ar
        }

        // Set slide direction based on input or forward direction
        if (character.inputDirection != Vector2.zero)
        {
            character.slideVector = character.inputDirection;
        }
        else
        {
            character.slideVector = new Vector2(0, -1); // Default forward direction
        }

        character.slideTime = character.slideTimeRef;
    }

    public override void Exit(MyCharacterController character)
    {
        character.Motor.SetCapsuleDimensions(.5f, 2f, 1f);
        character.isSliding = false;
    }

    public override void Update(MyCharacterController character, float deltaTime)
    {
        // Handle slide timing and slope detection
        HandleSlidePhysics(character, deltaTime);

        // Check transition conditions
        if (character.slideTime <= 0)
        {
            character.timeBeforeCanSlideAgain = character.timeBeforeCanSlideAgainRef;

            // PRIMEIRO: Verificar se está no chão ou no ar
            if (character.Motor.GroundingStatus.IsStableOnGround)
            {
                // No chão - verificar se o teto está bloqueado
                if (character.IsCeilingBlocked())
                {
                    character.stateMachine.ChangeState(character.crouchState, character);
                }
                else
                {
                    character.stateMachine.ChangeState(character.runstate, character);
                }
            }
            else
            {
                // No ar - ir para o estado apropriado baseado na velocidade Y
                if (character.velocity.y >= 0f)
                    character.stateMachine.ChangeState(character.jumpState, character);
                else
                    character.stateMachine.ChangeState(character.inAirState, character);
            }
        }
        // REMOVIDO: A verificação que forçava saída do slide quando não estava no chão
        // Agora o slide pode continuar no ar até o tempo acabar
    }

    public override void HandleInput(MyCharacterController character)
    {
        // Toggle slide (cancel slide if pressed again)
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            character.slideTime = -1f;
            character.timeBeforeCanSlideAgain = character.timeBeforeCanSlideAgainRef;
        }

        // Can jump while sliding
        if (Input.GetButtonDown("Jump"))
        {
            character.jump(0f, false);
            character.jumpBuffering();
        }

        // Can switch to run while sliding (cancels slide)
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            character.slideTime = -1f;
        }
    }

    private void HandleSlidePhysics(MyCharacterController character, float deltaTime)
    {
        // If character slides on an uphill, cancel slide (only if started on ground)
        // Adding a small buffer (0.1f) to account for floating point precision
        Debug.Log($"SlopeAngle: {character.slopeAngle:F1}° | MaxSlopeAngle: {character.maxSlopeAngle:F1}° | SlideTime: {character.slideTime:F2} | StartSlideInAir: {character.startSlideInAir}");

        if (!character.startSlideInAir &&
            character.Motor.GroundingStatus.IsStableOnGround &&
            character.lastFramePosition.y + 0.1f < character.transform.position.y)
        {
            character.slideTime = -1f;
            Debug.Log("Slide cancelled - going uphill");
        }

        // Handle slide timing based on slope (only if on ground)
        if (!character.startSlideInAir &&
            character.Motor.GroundingStatus.IsStableOnGround &&
            character.slopeAngle < character.maxSlopeAngle)
        {
            if (character.slideTime > 0)
            {
                character.slideTime -= deltaTime;
            }
        }
        // Se slide começou no ar, sempre reduz o tempo
        else if (character.startSlideInAir)
        {
            if (character.slideTime > 0)
            {
                character.slideTime -= deltaTime;
            }
        }

        // Handle transition from air slide to ground slide
        if (character.Motor.GroundingStatus.IsStableOnGround && character.startSlideInAir)
        {
            character.startSlideInAir = false;
            Debug.Log("Air slide transitioned to ground slide");
        }
    }
}