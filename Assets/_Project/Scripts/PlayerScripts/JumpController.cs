using System;
using System.Collections;
using _Project.Scripts.AudioScripts;
using _Project.Scripts.InterfaceScripts;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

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
            if (!drivingPlayer.isInCar) 
            {
                CheckJumping();
            }

        }

        /*private void FixedUpdate()
        {
            MoveVelocity();

            if (_isJumping == 1) 
            {
                Velocity.y = jumpForce;
                MoveVelocity();
            }

        }*/

        private void CheckJumping()
        {

            if (Keyboard.current.spaceKey.wasPressedThisFrame && IsGrounded && _isJumping == 0)
            {
                Jump().Forget();
            }

            CheckGravity();
        }

        private async UniTaskVoid Jump()
        {
            try 
            {
                _isJumping = 1; // 1 - run without jump
                animator.SetBool("isJumping", true);

                await UniTask.Delay(400, cancellationToken: this.GetCancellationTokenOnDestroy());

                audioManager.PlayAudioForGrassStartJump();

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

        private async UniTaskVoid StopAnimateJumping()
        {
            try 
            { 
                await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());

                if (_isJumping == 1 && IsGrounded) 
                {
                    animator.SetBool("isJumping", false);

                    await UniTask.Delay(100, cancellationToken: this.GetCancellationTokenOnDestroy());
                    audioManager.PlayAudioForGrassEndJump();

                    _isJumping = 0;
                }



            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }
    }
}