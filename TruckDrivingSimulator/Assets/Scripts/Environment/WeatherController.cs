using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Cycles Sunny, Rain, and Fog weather and toggles truck headlights.
    /// </summary>
    public class WeatherController : MonoBehaviour
    {
        public ParticleSystem rain;
        public Light[] headlights;
        public string CurrentWeather { get; private set; } = "Sunny";

        void Start()
        {
            ApplyWeather();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.T)) CycleWeather();
        }

        public void CycleWeather()
        {
            CurrentWeather = CurrentWeather switch
            {
                "Sunny" => "Rain",
                "Rain" => "Foggy",
                _ => "Sunny"
            };
            ApplyWeather();
        }

        void ApplyWeather()
        {
            bool rainy = CurrentWeather == "Rain";
            bool foggy = CurrentWeather == "Foggy";
            if (rain != null)
            {
                if (rainy && !rain.isPlaying) rain.Play();
                else if (!rainy && rain.isPlaying) rain.Stop();
            }
            RenderSettings.fog = foggy || rainy;
            RenderSettings.fogDensity = foggy ? 0.045f : rainy ? 0.015f : 0f;
            RenderSettings.ambientIntensity = foggy ? 0.75f : rainy ? 0.6f : 1f;
            if (headlights != null)
                foreach (Light l in headlights) l.enabled = rainy || foggy;
        }
    }
}
