using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Central game state: money (PlayerPrefs), mission events, pause, restart.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        public MissionManager missions;
        public TruckDamage damage;
        public FuelSystem fuel;

        public int Money
        {
            get => PlayerPrefs.GetInt("TruckSimMoney", 0);
            private set => PlayerPrefs.SetInt("TruckSimMoney", value);
        }

        void OnEnable()
        {
            if (missions != null)
            {
                missions.OnMissionCompleted += HandleCompleted;
                missions.OnMissionFailed += HandleFailed;
            }
        }

        void OnDisable()
        {
            if (missions != null)
            {
                missions.OnMissionCompleted -= HandleCompleted;
                missions.OnMissionFailed -= HandleFailed;
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                Time.timeScale = Time.timeScale == 0f ? 1f : 0f;
        }

        void HandleCompleted(MissionData mission, int reward)
        {
            Money += reward;
            PlayerPrefs.Save();
            if (damage != null) damage.Repair(15f);
            if (fuel != null) fuel.Refill(20f);
        }

        void HandleFailed(string reason)
        {
            Debug.Log("[GameManager] " + reason);
        }

        public void StartRun()
        {
            Time.timeScale = 1f;
        }

        public string GetMissionSummary()
        {
            if (missions == null || missions.missions == null) return "No missions configured.";
            var sb = new System.Text.StringBuilder("MISSIONS\\n");
            for (int i = 0; i < missions.missions.Length; i++)
            {
                MissionData m = missions.missions[i];
                sb.AppendLine($"{i + 1}. {m.title} [{m.difficulty}] - {m.reward} TK");
            }
            return sb.ToString();
        }
    }
}
