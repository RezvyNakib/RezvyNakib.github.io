using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Third-person chase and first-person cabin camera. Toggle with C.
    /// No Cinemachine dependency so it works out of the box on Windows and WebGL.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("References")]
        public Transform truck;
        public Camera gameCamera;

        [Header("Third Person")]
        public Vector3 followOffset = new Vector3(0f, 5f, -11f);
        public Vector3 lookOffset = new Vector3(0f, 1.5f, 4f);
        public float followSmooth = 6f;

        [Header("First Person (cabin)")]
        public Transform cabinSeat;
        public Vector3 cabinLocalOffset = new Vector3(-0.35f, 1.6f, 0.4f);

        public bool FirstPerson { get; private set; }

        void Start()
        {
            if (gameCamera == null) gameCamera = Camera.main;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.C)) FirstPerson = !FirstPerson;
        }

        void LateUpdate()
        {
            if (truck == null || gameCamera == null) return;

            if (FirstPerson && cabinSeat != null)
            {
                gameCamera.position = cabinSeat.TransformPoint(cabinLocalOffset);
                gameCamera.rotation = Quaternion.LookRotation(truck.forward, Vector3.up);
            }
            else
            {
                Vector3 desired = truck.TransformPoint(followOffset);
                gameCamera.position = Vector3.Lerp(gameCamera.position, desired, Time.deltaTime * followSmooth);
                Vector3 target = truck.TransformPoint(lookOffset);
                gameCamera.LookAt(target);
            }
        }
    }
}
