using _Project.Scripts.AudioScripts;
using _Project.Scripts.CameraScripts;
using _Project.Scripts.InterfaceScripts;
using _Project.Scripts.PlayerScripts;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Avatar playerAvatar;

    [SerializeField] StaminaSliderController staminaSliderController;
    [SerializeField] CameraController cameraController;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] AudioMoveManager audioManager;
    [SerializeField] DrivingPlayer drivingPlayer;

    [SerializeField] CinemachineCamera cinemachineCamera;

    public bool isReturnToBaseRotationCamera = false;

    float smoothTime = 0.15f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void ChangeAnimationWalk(float verticalDirection, float horizontalDirection)
    {
        if(verticalDirection == 0 && horizontalDirection == 0)
            CallIdleAnimation();

        if(drivingPlayer.isInCar == false)
            audioManager.PlayAudioForGrassWalk();

        if (verticalDirection != 0)
        {
            if (verticalDirection > 0)
                animator.SetFloat("y", verticalDirection = 1f, smoothTime, Time.deltaTime);

            else
                animator.SetFloat("y", verticalDirection = -1f, smoothTime, Time.deltaTime);
        }

        else 
        {
            animator.SetFloat("y", 0f, smoothTime, Time.deltaTime);
        }
           

        if (horizontalDirection != 0)
        {
            if (horizontalDirection > 0)
                animator.SetFloat("x", horizontalDirection = 1f, smoothTime, Time.deltaTime);

            else
                animator.SetFloat("x", horizontalDirection = -1f, smoothTime, Time.deltaTime);
        }

        else 
        {
            animator.SetFloat("x", 0f, smoothTime, Time.deltaTime);
        }

    }

    public void ChangeAnimationRun(float verticalDirection)
    {
        if (verticalDirection > 0 && Keyboard.current.leftShiftKey.isPressed && staminaSliderController.endStamina == false)
        {
            animator.SetFloat("y", 1.5f, smoothTime, Time.deltaTime);

            if (drivingPlayer.isInCar == false)
            {
                audioManager.PlayAudioForGrassRun();
                audioManager.StopAudioForGrassWalk();
            }
        }
    }

    public void ChangeAnimationAdrenaline() 
    {
        // реализовать анимацию бега под адреналином y = 2f
        if (staminaSliderController.isHasAdrenaline == true)
            animator.SetFloat("y", 2f, smoothTime, Time.deltaTime);
    }

    public void ChangeAnimationCrouch(float verticalDirection, float horizontalDirection, bool crouchActive)
    {
        if (verticalDirection != 0 || horizontalDirection != 0 && Keyboard.current.leftCtrlKey.wasPressedThisFrame) // activate crouch, when player walking
            animator.SetFloat("xCrouch", 0f, smoothTime, Time.deltaTime);

        if (verticalDirection == 0 || horizontalDirection == 0 && crouchActive == true) // activate crouch "idle" animation, when player stay
                                                                                        // on the place, but button LeftControl is press
        {
            animator.SetFloat("xCrouch", 0f, smoothTime, Time.deltaTime);
            audioManager.StopAudioForGrassWalk();
        }

        if (verticalDirection != 0 || horizontalDirection != 0 && crouchActive == true) // activate crouch walk
        {
            animator.SetFloat("xCrouch", 1f, smoothTime, Time.deltaTime);
        }
    }
    public void ChangeTurnAnimation()
    {
        if (drivingPlayer.isInCar == false)
            audioManager.PlayAudioForGrassWalk();

        if (cameraController.mouseX != 0 && 
            playerMovement.inputKeyboard.x == 0 && 
            playerMovement.inputKeyboard.z == 0)
        {
            animator.SetBool("isTurn", true);

            if (cameraController.mouseX > 0)
            {
                animator.SetFloat("xTurn", 1f, smoothTime, Time.deltaTime);
            }

            else
            {
                animator.SetFloat("xTurn", -1f, smoothTime, Time.deltaTime);
            }
        }

        else
        {

            animator.SetBool("isTurn", false);
        }
    }

    public void CallIdleAnimation() 
    {
        animator.SetFloat("y", 0f);
        animator.SetFloat("x", 0f);

        staminaSliderController.IncreasedStaminaIdle();

        if (drivingPlayer.isInCar == false)
            audioManager.StopAudioForGrassWalk();

        playerMovement.isHasKeyboardInput = false;
    }

    public void DisableAvatarPlayer() => animator.avatar = null;

    public void EnableAvatarPlayer() 
    {
        animator.SetBool("isCloseGates", false);
        animator.avatar = playerAvatar;
    }
}


