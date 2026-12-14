using _Project.Scripts;
using _Project.Scripts.DialogueSystem.DialogueWithSalerScripts;
using DialogueEditor;
using UnityEngine;

namespace _ProjectScripts.DialogueSystem.DialogueWithSalerScripts
{
    // скрипт отвечающий за радиус выхода из круга, где игрок прекратит разговаривать с продавцом
    public class RangeInteraction : MonoBehaviour
    {
        //[SerializeField] GameObject sellerObject;

        [SerializeField] DialogueWithSeller dialogue;
        [SerializeField] DisableAndEnableMovementAndCursorController disableAndEnableMovementAndCursorController;

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                //dialogue.StopDialogue();

                ConversationManager.Instance.EndConversation();

                disableAndEnableMovementAndCursorController.isDialogueWithSalerActive = false;

                //ChangeLayerDefaultToInteraction();
            }
        }

        /*void ChangeLayerDefaultToInteraction()
        {
            if (sellerObject.layer == LayerMask.NameToLayer("Default"))
                sellerObject.layer = LayerMask.NameToLayer("Interaction");
        }*/
    }
}
