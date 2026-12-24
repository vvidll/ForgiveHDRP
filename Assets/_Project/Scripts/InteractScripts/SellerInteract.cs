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
        //[SerializeField] TypingText typingText;

        [SerializeField] TMP_Text tmpTextTalkWithSaler;

        [SerializeField] DisableAndEnableMovementAndCursorController disableAndEnableMovementAndCursorController;

        private int nodeId = 13;

        private void Awake()
        {
            //if (PlayerPrefs.HasKey(CommonDialogueWithSeller.CurrentDialogueIndexKey))
              //  DialogueWithSeller.currentDialogueIndex = CommonDialogueWithSeller.LoadCurrentDialogue(DialogueWithSeller.currentDialogueIndex);
        }

        public void Interact()
        {
            // Dialogue system
            //dialogue.StartDialogue();

            ConversationManager.Instance.StartConversation(npcConversation);

            disableAndEnableMovementAndCursorController.isDialogueWithSalerActive = true;

            //Debug.Log("Interact with seller");
        }

        public void Description() 
        {
            tmpTextTalkWithSaler.text = "Talk with seller";
            //return tmpTextTalkWithSaler.text;
        }


    }
}

