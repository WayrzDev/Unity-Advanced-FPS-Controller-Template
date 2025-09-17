using UnityEngine;

public class Jumppad : MonoBehaviour
{
    [Header("Jumppad Settings")]
    [SerializeField] private float jumpBoostValue = 15f;
    [SerializeField] private LayerMask jumppadLayer = 1 << 6; // Defina a layer do jumppad

    [Header("Visual Feedback")]
    [SerializeField] private ParticleSystem jumppadEffect;
    [SerializeField] private Animator jumppadAnimator;
    [SerializeField] private AudioClip jumppadSound;

    [Header("Cooldown")]
    [SerializeField] private float cooldownTime = 0.1f;
    private float lastUseTime;

    private AudioSource audioSource;

    private void Start()
    {
        // Configurar o gameObject na layer apropriada
        if (gameObject.layer == 0) // Se ainda estiver na Default layer
        {
            gameObject.layer = 6; // Mude para a layer que você definir para jumppads
        }

        // Get or add AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void OnJumppadHit(MyCharacterController character)
    {
        // Check cooldown to prevent spam
        if (Time.time - lastUseTime >= cooldownTime)
        {
            StartCoroutine(ActivateJumppadDelayed(character));
            lastUseTime = Time.time;
        }
    }

    private System.Collections.IEnumerator ActivateJumppadDelayed(MyCharacterController character)
    {
        // Wait for end of frame to ensure all physics have been processed
        yield return new WaitForEndOfFrame();


        // Apply jump directly to velocity and force unground
        character.velocity.y = jumpBoostValue;
        character.Motor.ForceUnground(0.2f);

        // Force state change if needed
        if (character.Motor.GroundingStatus.IsStableOnGround)
        {
            character.stateMachine.ChangeState(character.jumpState, character);
        }

        // Play visual effects
        PlayEffects();

    }

    private void ActivateJumppad(MyCharacterController character)
    {
        // Call the jump function with boost value and mark as jump boost
        character.jump(jumpBoostValue, true);

        // Play visual effects
        PlayEffects();

    }

    private void PlayEffects()
    {
        // Play sound effect
        if (jumppadSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(jumppadSound);
        }

        // Play particle effect
        if (jumppadEffect != null)
        {
            jumppadEffect.Play();
        }

        // Play animation
        if (jumppadAnimator != null)
        {
            jumppadAnimator.SetTrigger("Activate");
        }
    }
}