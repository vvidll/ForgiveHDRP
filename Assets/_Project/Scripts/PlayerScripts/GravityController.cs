using UnityEngine;

namespace _Project.Scripts.PlayerScripts
{
    //[RequireComponent(typeof(CharacterController))]
    public class GravityController : MonoBehaviour
    {
        //[SerializeField] protected Rigidbody rb;
        [SerializeField] protected CharacterController characterController;

        [SerializeField] Transform groundCheck;
        [SerializeField] LayerMask groundMask;
        [SerializeField] float groundDistance = 0.1f;

        protected float Gravity = -9.81f;

        public bool IsGrounded;
        protected Vector3 Velocity;

        private void Awake()
        {
            //rb = GetComponent<Rigidbody>();
            characterController = GetComponent<CharacterController>();
        }

        protected void CheckGravity()
        {
            IsGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

            if (IsGrounded && Velocity.y < 0)
                Velocity.y = -2f;

            Velocity.y += Gravity * Time.deltaTime;

            characterController.Move(Velocity * Time.deltaTime);
        }

        /*protected void MoveVelocity() 
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, Velocity.y, rb.linearVelocity.z);
        }*/

    }
}
