using UnityEngine;
using TMPro;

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
        if (interactionPrompt == null ||
            dialoguePanel == null ||
            npcNameText == null ||
            dialogueText == null)
        {
            Debug.LogError(
                "NPC interaction UI references are missing.",
                this
            );

            enabled = false;
            return;
        }

        dialoguePanel.SetActive(false);
        interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (IsConversationActive)
        {
            if (activeNPC == null ||
                !activeNPC.isActiveAndEnabled)
            {
                EndDialogue();
            }

            return;
        }

        RefreshPrompt();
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
            !npc.IsInRange(transform))
        {
            return;
        }

        activeNPC = npc;
        currentLineIndex = 0;
        IsConversationActive = true;

        interactionPrompt.SetActive(false);
        dialoguePanel.SetActive(true);

        npcNameText.text = npc.NPCName;

        DisplayCurrentLine();
    }

    private void DisplayCurrentLine()
    {
        dialogueText.text =
            activeNPC.DialogueLines[currentLineIndex];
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
        if (IsConversationActive)
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        IsConversationActive = false;
        activeNPC = null;
        currentLineIndex = 0;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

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