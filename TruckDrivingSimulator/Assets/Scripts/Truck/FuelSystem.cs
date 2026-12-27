using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Tracks fuel consumption based on throttle and refills at fuel station triggers.
    /// </summary>
    public class FuelSystem : MonoBehaviour
    {
        [Header("Fuel")]
        public float maxFuel = 100f;
        public float currentFuel = 100f;
        [Tooltip("Liters per second at full throttle.")]
        public float consumptionRate = 0.35f;

        public float Efficiency => currentFuel > 0.5f ? 1f : 0f;
        public float Percent => currentFuel / Mathf.Max(1f, maxFuel);

        private TruckController truck;

        void Awake()
        {
            truck = GetComponent<TruckController>();
        }

        void Update()
        {
            if (truck != null && currentFuel > 0f)
            {
                float load = 0.15f + Mathf.Abs(truck.ThrottleInput) * 0.85f;
                currentFuel = Mathf.Max(0f, currentFuel - consumptionRate * load * Time.deltaTime);
                if (currentFuel <= 0f && truck.engineOn)
                {
                    truck.engineOn = false;
                    Debug.Log("[FuelSystem] Out of fuel. Reach a fuel station to refill.");
                }
            }

            if (Input.GetKeyDown(KeyCode.F)) Refill(100f);
        }

        public void Refill(float amount)
        {
            currentFuel = Mathf.Min(maxFuel, currentFuel + amount);
            if (truck != null && currentFuel > 0f) truck.engineOn = true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("FuelStation"))
            {
                Refill(maxFuel);
                Debug.Log("[FuelSystem] Refueled at station.");
            }
        }
    }
}
