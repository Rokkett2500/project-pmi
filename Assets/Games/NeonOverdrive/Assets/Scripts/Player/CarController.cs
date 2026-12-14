
using UnityEngine;

namespace NeonOverdrive.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float acceleration = 12f;
        [SerializeField] private float maxSpeed = 20f;

        [Header("Steering Settings")]
        [SerializeField] private float turnSpeed = 100f;

        private Rigidbody rb;

        private float moveInput;
        private float steerInput;
        
        public float MoveInput => moveInput;
        public float SteerInput => steerInput;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            // Membaca input pemain
            moveInput = Input.GetAxisRaw("Vertical");
            steerInput = Input.GetAxisRaw("Horizontal");
        }

        private void FixedUpdate()
        {
            HandleMovement();
            HandleSteering();
            LimitSpeed();
        }

        private void HandleMovement()
        {
            Vector3 movement =
                transform.forward * moveInput * acceleration;

            rb.AddForce(movement, ForceMode.Acceleration);
        }

        private void HandleSteering()
        {
            float currentSpeed = Vector3.Dot(
                rb.velocity,
                transform.forward
            );

            float speedFactor = Mathf.Clamp01(
                Mathf.Abs(currentSpeed) / 2f
            );

            float direction = currentSpeed >= 0 ? 1f : -1f;

            float rotationAmount =
                steerInput *
                turnSpeed *
                speedFactor *
                direction *
                Time.fixedDeltaTime;

            Quaternion rotation = Quaternion.Euler(
                0f,
                rotationAmount,
                0f
            );

            rb.MoveRotation(rb.rotation * rotation);
        }

        private void LimitSpeed()
        {
            Vector3 horizontalVelocity = new Vector3(
                rb.velocity.x,
                0f,
                rb.velocity.z
            );

            if (horizontalVelocity.magnitude > maxSpeed)
            {
                horizontalVelocity =
                    horizontalVelocity.normalized * maxSpeed;

                rb.velocity = new Vector3(
                    horizontalVelocity.x,
                    rb.velocity.y,
                    horizontalVelocity.z
                );
            }
        }
    }
}
