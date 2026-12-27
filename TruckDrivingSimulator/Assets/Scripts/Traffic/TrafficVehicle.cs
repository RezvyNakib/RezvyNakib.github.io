using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Simple AI traffic vehicle moving forward along its local +Z axis.
    /// Attach to a car/bus/truck prefab. Loops back when it passes maxDistance.
    /// </summary>
    public class TrafficVehicle : MonoBehaviour
    {
        public float speed = 12f;
        public float maxDistance = 400f;
        public bool loop = true;

        private Vector3 startPos;

        void Start()
        {
            startPos = transform.position;
        }

        void Update()
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
            if (loop && Vector3.Distance(startPos, transform.position) > maxDistance)
                transform.position = startPos;
        }
    }
}
