using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Handles cargo delivery missions. Place an empty GameObject at the delivery point
    /// and assign it to destinationPoint (or set its transform in the Inspector).
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        [Header("Mission Setup")]
        public MissionData[] missions;
        public Transform destinationPoint;
        public TruckController truck;
        public TruckDamage damage;
        public FuelSystem fuel;

        public int CurrentIndex { get; private set; }
        public MissionData Current => missions != null && missions.Length > 0 ? missions[Mathf.Clamp(CurrentIndex, 0, missions.Length - 1)] : null;
        public bool CargoLoaded { get; private set; }
        public string Status { get; private set; } = "No mission";

        public event System.Action<MissionData> OnMissionStarted;
        public event System.Action<MissionData, int> OnMissionCompleted;
        public event System.Action<string> OnMissionFailed;

        void Start()
        {
            if (missions != null && missions.Length > 0) StartMission(0);
        }

        public void StartMission(int index)
        {
            if (missions == null || missions.Length == 0) return;
            CurrentIndex = Mathf.Clamp(index, 0, missions.Length - 1);
            CargoLoaded = true;
            Status = "Deliver " + Current.cargo + " to " + Current.destination;
            OnMissionStarted?.Invoke(Current);
        }

        public void NextMission()
        {
            if (missions == null || missions.Length == 0) return;
            StartMission((CurrentIndex + 1) % missions.Length);
        }

        void Update()
        {
            MissionData m = Current;
            if (m == null || !CargoLoaded || destinationPoint == null) return;

            float dist = Vector3.Distance(truck.transform.position, destinationPoint.position);
            if (dist > m.deliveryRadius) return;

            if (truck.SpeedKmh > 8f)
            {
                Status = "Slow down to unload (" + truck.SpeedKmh.ToString("F0") + " km/h)";
                return;
            }

            if (damage != null && damage.HealthPercent * 100f < 100f - m.maxDamagePercent)
            {
                CargoLoaded = false;
                Status = "Cargo damaged — mission failed";
                OnMissionFailed?.Invoke("Cargo damaged during transport.");
                return;
            }

            CargoLoaded = false;
            Status = "Delivered! +" + m.reward + " TK";
            OnMissionCompleted?.Invoke(m, m.reward);
            Debug.Log("[MissionManager] Delivered: " + m.title + " Reward: " + m.reward);
        }

        [ContextMenu("Load Default Missions")]
        public void LoadDefaultMissions()
        {
            missions = MissionCatalog.Defaults();
            Debug.Log("[MissionManager] Loaded 3 default missions.");
        }

        public void PositionDestination(Vector3 worldPos)
        {
            if (destinationPoint == null)
            {
                GameObject go = new GameObject("DeliveryPoint");
                destinationPoint = go.transform;
            }
            destinationPoint.position = worldPos;
        }
    }
}
