
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 5f;

	[Header("Dodge")]
	[SerializeField] private float dodgeSpeed = 12f;
	[SerializeField] private float dodgeDuration = 0.2f;
	[SerializeField] private float dodgeCooldown = 0.5f;
	[SerializeField, Min(0)] private int dodgeStaminaCost = 20;

	[Header("Stamina Regeneration")]
	[SerializeField, Min(0f)]
	private float staminaRegenRate = 10f;

	[SerializeField, Min(0f)]
	private float staminaRegenDelay = 1f;

	[Header("NPC Interaction")]
	[SerializeField]
	private PlayerNPCInteraction npcInteraction;

	private bool IsInConversation =>
		npcInteraction != null &&
		npcInteraction.IsConversationActive;

	private Rigidbody2D rb;
	private Vector2 moveInput;
	private Animator animator;
	private PlayerHealth playerHealth;

	private bool isDodging;
	private float dodgeCooldownRemaining;

	private float staminaRegenDelayRemaining;
	private float staminaRegenAccumulator;
	
	private PlayerData Data
	{
		get
		{
			if (PlayerDataManager.Instance == null)
			{
				Debug.LogError("PlayerMovement needs a PlayerDataManager in the scene.");
				return null;
			}
			
			return PlayerDataManager.Instance.Data;
		}
	}
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		animator = GetComponent<Animator>();
		playerHealth = GetComponent<PlayerHealth>();

		if (npcInteraction == null)
		{
			npcInteraction = GetComponent<PlayerNPCInteraction>();
		}
		Debug.Log(
    		$"PlayerMovement: NPC interaction assigned = {npcInteraction != null}"
		);
	}

	void Update()
	{
		if (dodgeCooldownRemaining > 0f)
			dodgeCooldownRemaining -= Time.deltaTime;

		// Restore stamina regeneration.
		RegenerateStamina();

		// Prevent movement during NPC dialogue.
		if (IsInConversation)
		{
			rb.linearVelocity = Vector2.zero;
			animator.SetBool("isWalking", false);
			return;
		}

		if (isDodging)
			return;

		animator.SetBool(
			"isWalking",
			moveInput.sqrMagnitude > 0.0001f
		);

		rb.linearVelocity = moveInput * moveSpeed;
	}
    
    public void Move(InputAction.CallbackContext context)
	{
		if (context.performed &&
			playerHealth != null &&
			playerHealth.IsDead)
		{
			Debug.Log("Cannot move when dead.");
		}

		if (context.canceled)
		{
			animator.SetFloat("LastInputX", moveInput.x);
			animator.SetFloat("LastInputY", moveInput.y);
		}

		moveInput = context.ReadValue<Vector2>();

		animator.SetBool(
			"isWalking",
			!IsInConversation &&
			moveInput.sqrMagnitude > 0.0001f
		);

		animator.SetFloat("InputX", moveInput.x);
		animator.SetFloat("InputY", moveInput.y);
	}
    
    public void Dodge(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        TryDodge();
    }

    public bool TryDodge()
	{
		// Prevent dodging during NPC dialogue.
		if (IsInConversation)
		{
			Debug.Log("Dodge blocked: NPC conversation active.");
			return false;
		}

		if (isDodging || dodgeCooldownRemaining > 0f)
			return false;

		if (playerHealth != null && playerHealth.IsDead)
		{
			Debug.Log("Cannot dodge when dead.");
			return false;
		}

		PlayerData data = Data;
		int staminaCost = Mathf.Max(0, dodgeStaminaCost);

		if (data == null ||
			data.currentStamina < staminaCost)
			return false;

		// Deduct stamina for a valid dodge.
		data.currentStamina -= staminaCost;

		// Restart stamina recovery delay.
		staminaRegenDelayRemaining =
			Mathf.Max(0f, staminaRegenDelay);

		staminaRegenAccumulator = 0f;

		Vector2 direction =
			moveInput.sqrMagnitude > 0.0001f
				? moveInput.normalized
				: Vector2.right;

		StartCoroutine(DodgeRoutine(direction));

		return true;
	}

    // SCRUM-158: Restore stamina after the recovery delay.
    private void RegenerateStamina()
    {
        if (playerHealth != null && playerHealth.IsDead)
            return;

        float recoveryTime = Time.deltaTime;

        if (staminaRegenDelayRemaining > 0f)
        {
            recoveryTime = Mathf.Max(
                0f,
                recoveryTime - staminaRegenDelayRemaining
            );

            staminaRegenDelayRemaining = Mathf.Max(
                0f,
                staminaRegenDelayRemaining - Time.deltaTime
            );
        }

        if (isDodging || recoveryTime <= 0f)
            return;

        PlayerData data = PlayerDataManager.Instance != null
            ? PlayerDataManager.Instance.Data
            : null;

        if (data == null)
            return;

        if (data.currentStamina >= data.maxStamina)
        {
            staminaRegenAccumulator = 0f;
            return;
        }

        staminaRegenAccumulator +=
            Mathf.Max(0f, staminaRegenRate) * recoveryTime;

        int staminaToRestore =
            Mathf.FloorToInt(staminaRegenAccumulator);

        if (staminaToRestore <= 0)
            return;

        data.currentStamina = Mathf.Min(
            data.currentStamina + staminaToRestore,
            data.maxStamina
        );

        staminaRegenAccumulator -= staminaToRestore;

        if (data.currentStamina >= data.maxStamina)
            staminaRegenAccumulator = 0f;
    }

    private IEnumerator DodgeRoutine(Vector2 direction)
    {
        isDodging = true;
        dodgeCooldownRemaining = dodgeCooldown;

        if (playerHealth != null)
            playerHealth.SetDodgeInvincible(dodgeDuration);
        else
            Debug.LogError(
                "PlayerMovement: no PlayerHealth found - dodge can't grant invincibility."
            );

        //animator.SetTrigger("Dodge");

        rb.linearVelocity = direction * dodgeSpeed;

        yield return new WaitForSeconds(dodgeDuration);

        rb.linearVelocity = Vector2.zero;
        isDodging = false;
    }
}
