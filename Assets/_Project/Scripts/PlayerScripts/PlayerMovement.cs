using _Project.Scripts.InterfaceScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Project.Scripts.PlayerScripts
{
    //[RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] InputAction moveAction;

        [SerializeField] CrouchController crouchController;
        [SerializeField] StaminaSliderController staminaSliderController;
        //[SerializeField] TerrainLayersController terrainLayersController;
        [SerializeField] DrivingPlayer drivingPlayer;
        [SerializeField] PlayerAnimation playerAnimation;

        //[SerializeField] Rigidbody rb;
        [SerializeField] CharacterController characterController;
        //[SerializeField] float speedWalk = 2f;
        //[SerializeField] float speedRun = 5f;

        public float walkSpeed = 2f, runSpeed = 5f, runAdrenalineSpeed = 7f;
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
            //rb = GetComponent<Rigidbody>();
            characterController = GetComponent<CharacterController>();
        }

        private void Start()
        {
            moveAction = InputSystem.actions.FindAction("Move");
            moveAction.Enable();
        }

        private void Update()
        {
            if (!drivingPlayer.isInCar) 
            {
                InputKeyboard();
                CheckMovementWalkAndRun();

                Movement();
            }

        }

        /*private void FixedUpdate()
        {
            Movement();
        }*/

        public void CheckMovementWalkAndRun()
        {
            if (crouchController.countPressKeyC == 0 && crouchController.crouchActive == false) // dont touch this
                Walk();
                
            IsKeyPressLeftShift = false;

            if (Keyboard.current.wKey.isPressed) // here all working!!!
            {
                if (Keyboard.current.leftShiftKey.isPressed
                    && IsKeyPressLeftShift == true
                    && crouchController.crouchActive == false
                    && staminaSliderController.endStamina == true
                    && staminaSliderController.isHasAdrenaline == false)
                {
                    IsKeyPressLeftShift = false;
                    Walk();
                }

                else if (Keyboard.current.leftShiftKey.isPressed
                    && IsKeyPressLeftShift == false
                    && crouchController.crouchActive == false
                    && staminaSliderController.endStamina == false
                    && staminaSliderController.isHasAdrenaline == false)
                {
                    IsKeyPressLeftShift = true;
                    Run();
                }

                else if (Keyboard.current.leftShiftKey.isPressed
                    && staminaSliderController.isHasAdrenaline == true)
                {
                    RunAdrenaline();
                }

            }

            if (Keyboard.current.leftShiftKey.wasReleasedThisFrame) // is working!!!                                                
            {
                IsKeyPressLeftShift = false; // Stop running
                Walk();
            }
        }

        private void InputKeyboard()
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
            //rb.linearVelocity = new Vector3(MovePlayer.x, 0f, MovePlayer.z) * currentSpeed;

            characterController.Move(MovePlayer * currentSpeed * Time.deltaTime);
        }

    }

}
