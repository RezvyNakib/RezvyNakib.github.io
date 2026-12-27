using System;

namespace TruckSim
{
    [Serializable]
    public class MissionData
    {
        public string title;
        public string description;
        public string difficulty;
        public string startLocation;
        public string destination;
        public string cargo;
        public int reward;
        public float deliveryRadius = 12f;
        public float maxDamagePercent = 90f;
        public bool nightDelivery;
    }
}
