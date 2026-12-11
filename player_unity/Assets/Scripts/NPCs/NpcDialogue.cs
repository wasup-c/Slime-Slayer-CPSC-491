
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField]
    private DialogueUI dialogueUI;

    [Header("NPC Information")]
    [SerializeField]
    private string npcName = "Village Elder";

    // Preserve the original dialogue field.
    [TextArea(2, 5)]
    [SerializeField]
    private string dialogue =
        "Hello adventurer! Can you help our village?";

    [SerializeField, TextArea(2, 5)]
    private string[] dialogueLines;

    [Header("Interaction")]
    [SerializeField]
    private float interactionRange = 2f;

    private NPCPatrol patrol;

    public string NPCName => npcName;

    public DialogueUI DialogueUI => dialogueUI;

    public string[] DialogueLines
    {
        get
        {
            if (dialogueLines != null &&
                dialogueLines.Length > 0)
            {
                return dialogueLines;
            }

            if (!string.IsNullOrWhiteSpace(dialogue))
                return new string[] { dialogue };

            return System.Array.Empty<string>();
        }
    }

    public bool HasDialogue =>
        DialogueLines.Length > 0;

    private void Awake()
    {
        patrol = GetComponent<NPCPatrol>();
    }

    public bool IsInRange(Transform player)
    {
        if (player == null)
            return false;

        return Vector2.Distance(
            transform.position,
            player.position
        ) <= interactionRange;
    }

    public void SetTalking(bool talking)
    {
        if (patrol != null)
            patrol.SetTalking(talking);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}
