using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Spawns traffic prefabs along a road corridor. Assign 1-3 prefabs in the Inspector.
    /// Keep counts low for WebGL performance.
    /// </summary>
    public class TrafficSpawner : MonoBehaviour
    {
        public GameObject[] trafficPrefabs;
        public Transform playerTruck;
        public float spawnAhead = 180f;
        public float spawnBehind = 80f;
        public float laneSpacing = 3.5f;
        public int lanesPerDirection = 2;
        public float spawnInterval = 4f;
        public int maxVehicles = 10;

        private float timer;

        void Update()
        {
            if (trafficPrefabs == null || trafficPrefabs.Length == 0 || playerTruck == null) return;
            timer += Time.deltaTime;
            if (timer < spawnInterval) return;
            timer = 0f;
            if (transform.childCount >= maxVehicles) return;
            SpawnOne();
        }

        void SpawnOne()
        {
            GameObject prefab = trafficPrefabs[Random.Range(0, trafficPrefabs.Length)];
            int lane = Random.Range(0, lanesPerDirection * 2);
            float side = lane < lanesPerDirection ? -1f : 1f;
            float offset = (lane % lanesPerDirection + 0.5f) * laneSpacing * side;
            Vector3 pos = playerTruck.position + playerTruck.forward * spawnAhead + playerTruck.right * offset;
            pos.y = playerTruck.position.y;
            GameObject car = Instantiate(prefab, pos, playerTruck.rotation, transform);
            if (side > 0f) car.transform.Rotate(0f, 180f, 0f);
        }
    }
}
