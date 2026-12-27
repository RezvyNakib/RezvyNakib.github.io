using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Real WheelCollider-based heavy truck controller.
    /// Prototype values match the guide (8000 kg, 5000 Nm motor, 8000 Nm brake, 30 deg steering).
    /// Works on both Windows and WebGL builds (uses UnityEngine.Input legacy input manager).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TruckController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        [Tooltip("Assign in order: Front Left, Front Right, Rear Left, Rear Right (and extra rear axles).")]
        public WheelCollider[] driveWheels;
        public WheelCollider[] steerWheels;
        public WheelCollider[] allWheels;

        [Header("Wheel Meshes (optional)")]
        [Tooltip("Match the order of allWheels to visually spin/steer the wheels.")]
        public Transform[] wheelVisuals;

        [Header("Physics (prototype values)")]
        public float mass = 8000f;
        public float motorTorque = 5000f;
        public float brakeTorque = 8000f;
        public float handbrakeTorque = 12000f;
        public float maxSteerAngle = 30f;
        public float maxSpeedKmh = 100f;
        public float maxReverseKmh = 25f;
        public float engineResponse = 3f;

        [Header("Engine")]
        public bool engineOn = true;

        public float SpeedKmh { get; private set; }
        public float Rpm { get; private set; }
        public int Gear { get; private set; }
        public bool IsReversing { get; private set; }
        public float ThrottleInput { get; private set; }

        private Rigidbody rb;
        private FuelSystem fuel;
        private TruckDamage damage;
        private float currentMotor;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.mass = mass;
            // Lower center of mass prevents a tall truck from tipping on turns.
            rb.centerOfMass = new Vector3(0f, -0.8f, 0f);
            fuel = GetComponent<FuelSystem>();
            damage = GetComponent<TruckDamage>();
        }

        void Update()
        {
            ReadInput();
            UpdateWheelVisuals();
            UpdateDashboardValues();
        }

        void FixedUpdate()
        {
            ApplyDrive();
        }

        void ReadInput()
        {
            if (Input.GetKeyDown(KeyCode.E)) engineOn = !engineOn;
            if (Input.GetKeyDown(KeyCode.R)) ResetTruck();

            // W / Up = accelerate, S / Down = brake then reverse
            float vertical = Input.GetAxis("Vertical");
            float horizontal = Input.GetAxis("Horizontal");

            if (!engineOn)
            {
                ThrottleInput = 0f;
                foreach (WheelCollider wheel in steerWheels) wheel.steerAngle = 0f;
                return;
            }

            ThrottleInput = vertical;
            float steerInput = horizontal;

            foreach (WheelCollider wheel in steerWheels)
                wheel.steerAngle = steerInput * maxSteerAngle;

            // Handbrake: space
            bool handbrake = Input.GetKey(KeyCode.Space);
            foreach (WheelCollider wheel in allWheels)
                wheel.brakeTorque = handbrake ? handbrakeTorque : 0f;

        }

        void ApplyDrive()
        {
            float speedKmh = rb.velocity.magnitude * 3.6f;
            float powerFactor = (fuel == null) ? 1f : fuel.Efficiency;
            powerFactor *= (damage == null) ? 1f : damage.PowerFactor;

            float targetMotor = 0f;
            float brake = 0f;

            if (engineOn && powerFactor > 0f)
            {
                if (ThrottleInput > 0.05f && speedKmh < maxSpeedKmh)
                {
                    targetMotor = motorTorque * ThrottleInput * powerFactor;
                    IsReversing = false;
                }
                else if (ThrottleInput < -0.05f)
                {
                    if (speedKmh > 3f)
                    {
                        // Brake while moving forward
                        brake = brakeTorque * Mathf.Abs(ThrottleInput);
                    }
                    else if (speedKmh < maxReverseKmh)
                    {
                        targetMotor = -motorTorque * 0.55f * Mathf.Abs(ThrottleInput) * powerFactor;
                        IsReversing = true;
                    }
                }
            }

            // Engine braking when coasting
            if (Mathf.Abs(ThrottleInput) < 0.05f && !Input.GetKey(KeyCode.Space))
                brake = Mathf.Max(brake, 250f);

            currentMotor = Mathf.Lerp(currentMotor, targetMotor, Time.fixedDeltaTime * engineResponse);

            foreach (WheelCollider wheel in driveWheels)
            {
                wheel.motorTorque = currentMotor / Mathf.Max(1, driveWheels.Length);
                if (!Input.GetKey(KeyCode.Space))
                    wheel.brakeTorque = brake / Mathf.Max(1, driveWheels.Length);
            }
        }

        void UpdateWheelVisuals()
        {
            if (wheelVisuals == null || allWheels == null) return;
            int count = Mathf.Min(wheelVisuals.Length, allWheels.Length);
            for (int i = 0; i < count; i++)
            {
                allWheels[i].GetWorldPose(out Vector3 pos, out Quaternion rot);
                wheelVisuals[i].position = pos;
                wheelVisuals[i].rotation = rot;
            }
        }

        void UpdateDashboardValues()
        {
            SpeedKmh = rb.velocity.magnitude * 3.6f;
            Gear = IsReversing ? -1 : Mathf.Clamp(Mathf.CeilToInt(SpeedKmh / 16f), 0, 6);
            Rpm = engineOn ? Mathf.Lerp(700f, 2600f, Mathf.Clamp01(SpeedKmh / maxSpeedKmh) + Mathf.Abs(ThrottleInput) * 0.25f) : 0f;
        }

        public void ResetTruck()
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            currentMotor = 0f;
            engineOn = true;
        }

        public void TeleportTo(Transform point)
        {
            if (point == null) return;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = point.position;
            transform.rotation = point.rotation;
        }
    }
}
