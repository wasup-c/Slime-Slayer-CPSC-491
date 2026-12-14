using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerNPCInteraction : MonoBehaviour
{
    [Header("NPC References")]
    [SerializeField]
    private NPCDialogue[] npcs;

    [Header("Interaction UI")]
    [SerializeField]
    private GameObject interactionPrompt;

    [Header("Dialogue UI")]
    [SerializeField]
    private GameObject dialoguePanel;

    [SerializeField]
    private TMP_Text npcNameText;

    [SerializeField]
    private TMP_Text dialogueText;

    private NPCDialogue activeNPC;
    private int currentLineIndex;

    public bool IsConversationActive
    {
        get;
        private set;
    }

    private void Awake()
    {
        if (interactionPrompt == null)
        {
            Debug.LogWarning(
                "NPC interaction prompt is missing.",
                this
            );

            enabled = false;
            return;
        }

        interactionPrompt.SetActive(false);
    }
    private void Update()
    {
        if (IsConversationActive &&
            (activeNPC == null ||
            !activeNPC.isActiveAndEnabled))
        {
            EndDialogue();
            return;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CancelDialogue();
            }
            else if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Interact();
            }
        }

        if (!IsConversationActive)
        {
            RefreshPrompt();
        }
    }

    private void RefreshPrompt()
    {
        interactionPrompt.SetActive(
            !IsConversationActive &&
            FindNearbyNPC() != null
        );
    }

    private NPCDialogue FindNearbyNPC()
    {
        NPCDialogue closestNPC = null;
        float closestDistance = float.MaxValue;

        if (npcs == null)
            return null;

        foreach (NPCDialogue npc in npcs)
        {
            if (npc == null ||
                !npc.isActiveAndEnabled ||
                npc.DialogueUI == null ||
                !npc.HasDialogue ||
                !npc.IsInRange(transform))
            {
                continue;
            }

            float distance = Vector3.Distance(
                transform.position,
                npc.transform.position
            );

            if (distance < closestDistance)
            {
                closestNPC = npc;
                closestDistance = distance;
            }
        }

        return closestNPC;
    }

    public void Interact()
    {
        if (!isActiveAndEnabled)
            return;

        if (IsConversationActive)
        {
            AdvanceDialogue();
            return;
        }

        NPCDialogue nearbyNPC = FindNearbyNPC();

        if (nearbyNPC != null)
        {
            StartDialogue(nearbyNPC);
        }
    }

    private void StartDialogue(NPCDialogue npc)
    {
        if (IsConversationActive ||
            npc == null ||
            !npc.isActiveAndEnabled ||
            !npc.HasDialogue ||
            !npc.IsInRange(transform) ||
            npc.DialogueUI == null)
        {
            Debug.Log(
                $"NPC dialogue started. Active = {IsConversationActive}"
            );
            return;
        }

        activeNPC = npc;
        currentLineIndex = 0;
        IsConversationActive = true;

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        activeNPC.SetTalking(true);

        DisplayCurrentLine();
    }

    private void DisplayCurrentLine()
    {
        activeNPC.DialogueUI.ShowDialogue(
            activeNPC.NPCName,
            activeNPC.DialogueLines[currentLineIndex]
        );
    }

    private void AdvanceDialogue()
    {
        if (activeNPC == null)
        {
            EndDialogue();
            return;
        }

        currentLineIndex++;

        if (currentLineIndex >=
            activeNPC.DialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        DisplayCurrentLine();
    }

    public void CancelDialogue()
    {
        Debug.Log(
            $"Cancel dialogue requested. Active = {IsConversationActive}"
        );
        if (IsConversationActive)
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        if (activeNPC != null)
        {
            activeNPC.SetTalking(false);

            if (activeNPC.DialogueUI != null)
            {
                activeNPC.DialogueUI.HideDialogue();
            }
        }

        IsConversationActive = false;
        Debug.Log(
            $"NPC dialogue ended. Active = {IsConversationActive}"
        );
        activeNPC = null;
        currentLineIndex = 0;

        if (interactionPrompt != null &&
            isActiveAndEnabled)
        {
            RefreshPrompt();
        }
    }

    private void OnDisable()
    {
        EndDialogue();

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }
    public void OnInteract(
        UnityEngine.InputSystem.InputAction.CallbackContext context
    )
    {
        if (context.performed)
        {
            Interact();
        }
    }

    public void OnCancel(
        UnityEngine.InputSystem.InputAction.CallbackContext context
    )
    {
        if (context.performed)
        {
            CancelDialogue();
        }
    }
}