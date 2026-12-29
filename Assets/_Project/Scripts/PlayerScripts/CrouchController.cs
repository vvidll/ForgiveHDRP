using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.PlayerScripts
{
    [RequireComponent(typeof(CharacterController))]
    public class CrouchController : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] PlayerAnimation playerAnimation;
        [SerializeField] PlayerMovement playerMovement;
        [SerializeField] CharacterController characterController;
        [SerializeField] DrivingPlayer drivingPlayer;
        [SerializeField] float speedCrouch = 1f;

        public int countPressKeyC = 0;
        
        public bool crouchActive = false;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (!drivingPlayer.isInCar)
            {
                playerMovement.InputKeyboard();
                CheckCrouch();
            }
        }

        public void CheckCrouch()
        {
            if(countPressKeyC == 1 && crouchActive)
                Crouch();
            
            if (Keyboard.current.leftCtrlKey.wasPressedThisFrame)
            {
                switch (countPressKeyC)
                {
                    case 0:
                        countPressKeyC = 1;
                        CrouchActivate();
                        break;

                    case 1:
                        countPressKeyC = 0;
                        CrouchDeactivate();
                        break;

                }
            }
        }

        public void CrouchActivate()
        {
            animator.SetBool("isCrouching", true);
            crouchActive = true;

            Crouch();
        }

        public void CrouchDeactivate()
        {
            animator.SetBool("isCrouching", false);
            crouchActive = false;
        }
        
        public void Crouch()
        {
            playerAnimation.ChangeAnimationCrouch(playerMovement.inputKeyboard.z, playerMovement.inputKeyboard.x, crouchActive);

            characterController.Move(playerMovement.MovePlayer * speedCrouch * Time.deltaTime);

        }

    }
}
