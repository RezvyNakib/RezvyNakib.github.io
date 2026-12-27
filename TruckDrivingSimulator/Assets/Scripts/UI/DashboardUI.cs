using UnityEngine;
using UnityEngine.UI;

namespace TruckSim
{
    /// <summary>
    /// Assign UnityEngine.UI.Text components in the Inspector. No TextMeshPro dependency.
    /// </summary>
    public class DashboardUI : MonoBehaviour
    {
        public TruckController truck;
        public FuelSystem fuel;
        public TruckDamage damage;
        public MissionManager missions;
        public GameManager game;

        public Text speedText;
        public Text gearText;
        public Text rpmText;
        public Text fuelText;
        public Text healthText;
        public Text moneyText;
        public Text missionText;

        void Update()
        {
            if (truck == null) return;
            if (speedText) speedText.text = truck.SpeedKmh.ToString("F0") + " km/h";
            if (gearText) gearText.text = truck.Gear < 0 ? "R" : truck.Gear == 0 ? "N" : truck.Gear.ToString();
            if (rpmText) rpmText.text = truck.Rpm.ToString("F0") + " RPM";
            if (fuelText && fuel) fuelText.text = (fuel.Percent * 100f).ToString("F0") + "%";
            if (healthText && damage) healthText.text = (damage.HealthPercent * 100f).ToString("F0") + "%";
            if (moneyText && game) moneyText.text = game.Money + " TK";
            if (missionText && missions) missionText.text = missions.Status;
        }
    }
}
