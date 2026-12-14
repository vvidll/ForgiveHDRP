using System;
using System.Collections;
using _Project.Scripts.AudioScripts;
using _Project.Scripts.InterfaceScripts;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.PlayerScripts
{
    public class JumpController : GravityController
    {
        [SerializeField] StaminaSliderController staminaSliderController;
        [SerializeField] AudioMoveManager audioManager;
        [SerializeField] DrivingPlayer drivingPlayer;
        
        [SerializeField] Animator animator;
        [SerializeField] float jumpForce = 6f;

        int _isJumping = 0; // 1 - run without jump, 2 - run with jump

        private void Update()
        {
            if (drivingPlayer.isInCar == false) 
            {
                CheckJumping();
            }

        }

        public void CheckJumping()
        {

            if (Input.GetKeyDown(KeyCode.Space) && IsGrounded)
            {
                _isJumping = 1; // 1 - run without jump
                animator.SetBool("isJumping", true);

                audioManager.PlayAudioForGrassStartJump();

                Jump();

            }

            CheckGravity();
        }

        public void Jump()
        {
            try 
            {
                Velocity.y = jumpForce;

                Velocity.y -= Gravity * Time.deltaTime;

                characterController.Move(Velocity * Time.deltaTime);

                staminaSliderController.DecreasedStaminaFromJump();
                StopAnimateJumping().Forget();
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        async UniTaskVoid StopAnimateJumping()
        {
            try 
            { 
                await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());

                if (_isJumping == 1) 
                {
                    animator.SetBool("isJumping", false);

                    await UniTask.Delay(500, cancellationToken: this.GetCancellationTokenOnDestroy());
                    audioManager.PlayAudioForGrassEndJump();
                }



            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }
    }
}