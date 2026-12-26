using System.Collections.Generic;
using _Project.Scripts;
using _Project.Scripts.CheckpointsScripts;
using _Project.Scripts.InteractScripts;
using _Project.Scripts.InventoryScripts;
using _Project.Scripts.MissionsScripts;
using DialogueEditor;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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
    [SerializeField] SellerInteract sellerInteract;

    [Header("SETTINGS")]
    [SerializeField] float fastSpeedScroll = .0001f;
    [SerializeField] float normalSpeedScroll = 1.0f;

    [HideInInspector]
    public bool hasBoughtItemsInShop = false;

    private bool isStoppingDialogue = false;

    private void Update()
    {
        StartChangeLayerDefaultToInteraction();

        EndAfterDialogueChangeLayerDefaultToInteraction();

        if (ConversationManager.Instance.IsConversationActive)
        {
            InDialogueChangeLayerInteractionToDefault();

            disableAndEnableMovementAndCursorController.DisableMovementAndShowCursor();
            ChangeSpeedScroll();

            CheckCompleteMission();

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
        if (Keyboard.current.tabKey.isPressed)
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

    private void CheckCompleteMission() 
    {
        if (checkCompleteTasksNotepad.completeMissionItemsForSurvival)
        {
            sellerInteract.dialogueCountStart = 3;
            //isStoppingDialogue = false;
        }

        else
            sellerInteract.dialogueCountStart = 2;

    }

    private void StartChangeLayerDefaultToInteraction()
    {
        if (sellerObject.layer == LayerMask.NameToLayer("Default") && 
            checkCompleteTasksNotepad.completeMissionItemsForSurvival)
        {
            sellerObject.layer = LayerMask.NameToLayer("Interaction");
        }
    }

    private void InDialogueChangeLayerInteractionToDefault()
    {
        if (sellerObject.gameObject.layer == LayerMask.NameToLayer("Interaction"))
            sellerObject.gameObject.layer = LayerMask.NameToLayer("Default");
    }

    private void EndAfterDialogueChangeLayerDefaultToInteraction() 
    {
        if (sellerInteract.dialogueCountStart == 3
            && checkCompleteTasksNotepad.completeMissionItemsForSurvival
            && sellerObject.gameObject.layer == LayerMask.NameToLayer("Interaction"))
                sellerObject.gameObject.layer = LayerMask.NameToLayer("Default");
    }

    /// <summary>
    /// Disable "End" Button
    /// </summary>
    /// <returns></returns>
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
