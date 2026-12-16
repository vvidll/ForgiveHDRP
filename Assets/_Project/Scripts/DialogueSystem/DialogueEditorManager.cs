using System.Collections.Generic;
using _Project.Scripts;
using _Project.Scripts.CheckpointsScripts;
using _Project.Scripts.InventoryScripts;
using _Project.Scripts.MissionsScripts;
using DialogueEditor;
using TMPro;
using UnityEngine;

public class DialogueEditorManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TMP_Text skipDialogueText;

    [Header("REFERENCES")]
    [SerializeField] CheckCompleteTasksNotepad checkCompleteTasksNotepad;
    [SerializeField] CheckpointManager checkpointManager;

    [SerializeField] DisableAndEnableMovementAndCursorController disableAndEnableMovementAndCursorController;
    [SerializeField] ShowMissionsManager showMissionsManager;
    [SerializeField] GameObject sellerObject;

    [Header("SETTINGS")]
    [SerializeField] float fastSpeedScroll = .0001f;
    [SerializeField] float normalSpeedScroll = 1.0f;

    [HideInInspector]
    public bool hasBoughtItemsInShop = false;

    bool isStoppingDialogue = false;

    private void Update()
    {
        ChangeLayerDefaultToInteraction();

        // если нажать на пробел и одновременно выбрать вариант ответа, то диалогове окно пропадет
        if (ConversationManager.Instance.IsConversationActive)
        {
            disableAndEnableMovementAndCursorController.DisableMovementAndShowCursor();
            ChangeSpeedScroll();

            if (!isStoppingDialogue && HasEndButton())
            {
                isStoppingDialogue = true;
                StopDialogue();
                return;
            }
        }

        else
        {
            skipDialogueText.gameObject.SetActive(false);
        }


    }

    public void ShowMissionSitCarEvent()
    {
        showMissionsManager.ShowMissionSitInCar();

        hasBoughtItemsInShop = true;
        checkpointManager.checkpointsArray[2].SetActive(true); // sit in the car

        if (!isStoppingDialogue && HasEndButton())
        {
            isStoppingDialogue = true;
            StopDialogue();
            return;
        }
    }

    private void ChangeSpeedScroll() 
    {
        if (Input.GetKey(KeyCode.Tab))
        {
            ConversationManager.Instance.ScrollSpeed = fastSpeedScroll;
            skipDialogueText.gameObject.SetActive(false);
        }

        else
        {
            ConversationManager.Instance.ScrollSpeed = normalSpeedScroll;
            skipDialogueText.gameObject.SetActive(true);
        }
    }

    private void StopDialogue() 
    {
        ConversationManager.Instance.EndConversation();

        disableAndEnableMovementAndCursorController.isDialogueWithSalerActive = false;

        disableAndEnableMovementAndCursorController.EnableMovementAndHideCursor();

        skipDialogueText.gameObject.SetActive(false);

    }

    private void ChangeLayerDefaultToInteraction()
    {
        if (sellerObject.layer == LayerMask.NameToLayer("Default") && checkCompleteTasksNotepad.completeMissionItemsForSurvival)
        {
            sellerObject.layer = LayerMask.NameToLayer("Interaction");
        }
    }

    private bool HasEndButton() 
    {
        var buttons = FindObjectsByType<UIConversationButton>();

        foreach (var button in buttons) 
        {
            if(button.ButtonType == UIConversationButton.eButtonType.End)
                return true;

        }

        return false;
    }
}
