using _Project.Scripts.InterfaceScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.PlayerScripts
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] InputAction moveAction;

        [SerializeField] CrouchController crouchController;
        [SerializeField] StaminaSliderController staminaSliderController;
        //[SerializeField] TerrainLayersController terrainLayersController;
        [SerializeField] DrivingPlayer drivingPlayer;
        [SerializeField] PlayerAnimation playerAnimation;

        [SerializeField] CharacterController characterController;

        public float walkSpeed = 3f, runSpeed = 6f, runAdrenalineSpeed = 8f;
        public float currentSpeed = 0;

        [HideInInspector]
        public Vector3 MovePlayer;

        [HideInInspector]
        public Vector3 inputKeyboard;

        [HideInInspector]
        public bool IsKeyPressLeftShift = false;

        [HideInInspector]
        public bool isHasKeyboardInput = false; 

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            moveAction = InputSystem.actions.FindAction("Move");
            moveAction.Enable();
        }

        private void Update()
        {
            if (!drivingPlayer.isInCar 
                && crouchController.countPressKeyC == 0 
                && !crouchController.crouchActive) 
            {
                InputKeyboard();
                CheckMovementWalkAndRun();

                Movement();
            }

        }

        public void CheckMovementWalkAndRun()
        {
            if (crouchController.countPressKeyC == 0 && !crouchController.crouchActive)
                Walk();
                
            IsKeyPressLeftShift = false;

            if (Keyboard.current.wKey.isPressed)
            {
                if (Keyboard.current.leftShiftKey.isPressed
                    && IsKeyPressLeftShift
                    && !crouchController.crouchActive
                    && staminaSliderController.endStamina
                    && !staminaSliderController.isHasAdrenaline)
                {
                    IsKeyPressLeftShift = false;
                    Walk();
                }

                else if (Keyboard.current.leftShiftKey.isPressed
                    && !IsKeyPressLeftShift
                    && !crouchController.crouchActive
                    && !staminaSliderController.endStamina
                    && !staminaSliderController.isHasAdrenaline)
                {
                    IsKeyPressLeftShift = true;
                    Run();
                }

                else if (Keyboard.current.leftShiftKey.isPressed
                    && staminaSliderController.isHasAdrenaline)
                {
                    RunAdrenaline();
                }

            }

            if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)                                              
            {
                IsKeyPressLeftShift = false;
                Walk();
            }
        }

        public void InputKeyboard()
        {
            Vector2 moveInput = moveAction.ReadValue<Vector2>();

            isHasKeyboardInput = true;
            inputKeyboard = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

            MovePlayer = transform.TransformDirection(inputKeyboard.x, 0f, inputKeyboard.z);
        }

        private void Walk()
        {
            currentSpeed = walkSpeed;

            playerAnimation.ChangeAnimationWalk(inputKeyboard.z, inputKeyboard.x);

            staminaSliderController.IncreasedStaminaWalk();
        }

        private void Run()
        {
            currentSpeed = runSpeed;

            playerAnimation.ChangeAnimationRun(inputKeyboard.z);

            staminaSliderController.DecreasedStamina();

        }

        private void RunAdrenaline() 
        {
            currentSpeed = runAdrenalineSpeed;

            playerAnimation.ChangeAnimationAdrenaline();

        }

        /// <summary>
        /// Rigidbody Movement need call in FixedUpdate()
        /// </summary>
        private void Movement() 
        {
            characterController.Move(MovePlayer * currentSpeed * Time.deltaTime);
        }

    }

}
