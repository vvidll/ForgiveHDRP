using _Project.Scripts.CameraScripts;
using _Project.Scripts.InterfaceScripts;
using _Project.Scripts.InventoryScripts;
using _Project.Scripts.PlayerScripts;
using UnityEngine;

namespace _Project.Scripts
{
    public class DisableAndEnableMovementAndCursorController : MonoCache
    {
        [SerializeField] PlayerAnimation playerAnimator;
        [SerializeField] PlayerMovement playerMovement;
        [SerializeField] CameraController cameraController;
        [SerializeField] CrouchController crouchController;
        [SerializeField] JumpController jumpController;
        [SerializeField] NotepadController notepadController;
        [SerializeField] StaminaSliderController staminaSliderController;


        [HideInInspector]
        public bool isGameMenuActive = false;
        [HideInInspector]
        public bool isDialogueWithSalerActive = false;

        public void EnableMovementAndHideCursor()
        {
            if (isGameMenuActive == false) 
            {
                Time.timeScale = 1;
                EnableScripts();
            }

            if (isDialogueWithSalerActive == false)
                EnableScripts();

            HideCursor();
        }

        public void DisableMovementAndShowCursor()
        {
            if (isGameMenuActive == true) 
            {
                DisableScripts();
                Time.timeScale = 0;
            }     

            if (isDialogueWithSalerActive == true) 
                DisableScripts();
            

            ShowCursor();
        }

        private void HideCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void ShowCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void DisableScripts() 
        {
            playerMovement.enabled = false;
            cameraController.enabled = false;
            crouchController.enabled = false;
            jumpController.enabled = false;
            notepadController.enabled = false;
            staminaSliderController.enabled = false;
            playerAnimator.CallIdleAnimation();

        }

        private void EnableScripts() 
        {
            playerMovement.enabled = true;
            cameraController.enabled = true;
            crouchController.enabled = true;
            jumpController.enabled = true;
            notepadController.enabled = true;
            staminaSliderController.enabled = true;

        }
    }
}
