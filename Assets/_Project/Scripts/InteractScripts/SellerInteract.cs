using _Project.Scripts.InventoryScripts;
using DialogueEditor;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.InteractScripts
{
    // скрипт отвечающий за взаимодействие с продавцом
    public class SellerInteract : MonoBehaviour, IInteractable
    {
        [Header("Dialogue")]

        [SerializeField] NPCConversation npcConversation;
        [SerializeField] CheckCompleteTasksNotepad checkCompleteTasksNotepad;

        [SerializeField] TMP_Text tmpTextTalkWithSaler;

        [SerializeField] DisableAndEnableMovementAndCursorController disableAndEnableMovementAndCursorController;

        [HideInInspector]
        public int dialogueCountStart = 0;

        public void Interact()
        {
            if (dialogueCountStart == 0)
            {
                ConversationManager.Instance.StartConversation(npcConversation);

                dialogueCountStart = 1;
            }

            else if (dialogueCountStart == 2)
            {
                ConversationManager.Instance.StartConversationFromNode(npcConversation, 13);
            }

            disableAndEnableMovementAndCursorController.isDialogueWithSalerActive = true;
        }

        public void Description() => tmpTextTalkWithSaler.text = "Talk with seller";
        


    }
}

