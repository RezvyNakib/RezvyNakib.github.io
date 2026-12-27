using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Ready-made missions from the guide. Call MissionCatalog.ApplyDefaults(missionManager)
    /// from the Inspector context menu on MissionManager if you don't want to type them manually.
    /// </summary>
    public static class MissionCatalog
    {
        public static MissionData[] Defaults()
        {
            return new[]
            {
                new MissionData
                {
                    title = "Mission 01: Cargo Delivery",
                    description = "Deliver food products without damaging the cargo.",
                    difficulty = "Easy",
                    startLocation = "Dhaka",
                    destination = "Gazipur",
                    cargo = "Food products",
                    reward = 5000,
                    deliveryRadius = 12f,
                    maxDamagePercent = 90f
                },
                new MissionData
                {
                    title = "Mission 02: Mountain Driving",
                    description = "Drive through a mountain road and avoid collisions.",
                    difficulty = "Medium",
                    startLocation = "Dhaka",
                    destination = "Mymensingh",
                    cargo = "Construction materials",
                    reward = 8500,
                    deliveryRadius = 12f,
                    maxDamagePercent = 75f
                },
                new MissionData
                {
                    title = "Mission 03: Night Delivery",
                    description = "Drive at night, use headlights, manage fuel and speed.",
                    difficulty = "Hard",
                    startLocation = "Chattogram",
                    destination = "Cumilla",
                    cargo = "Industrial goods",
                    reward = 12000,
                    deliveryRadius = 10f,
                    maxDamagePercent = 60f,
                    nightDelivery = true
                }
            };
        }

        public static void ApplyDefaults(MissionManager manager)
        {
            if (manager == null) return;
            manager.missions = Defaults();
            Debug.Log("[MissionCatalog] Loaded 3 default missions.");
        }
    }
}
