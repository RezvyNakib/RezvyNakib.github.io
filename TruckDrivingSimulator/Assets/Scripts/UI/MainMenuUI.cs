using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace TruckSim
{
    /// <summary>
    /// Main menu: Play, Garage (color customization), Missions, Weather, Exit.
    /// Application.Quit is ignored on WebGL automatically.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        public GameObject menuPanel;
        public Text infoText;
        public MeshRenderer truckBodyRenderer;
        public WeatherController weather;
        public GameManager game;

        private string[] colors = { "Cab Red", "Cargo Blue", "Forest Green", "Sunset Orange", "Steel Grey" };
        private int colorIndex;

        public void PlayGame()
        {
            if (menuPanel) menuPanel.SetActive(false);
            Time.timeScale = 1f;
            if (game) game.StartRun();
        }

        public void NextTruckColor()
        {
            if (truckBodyRenderer == null) return;
            colorIndex = (colorIndex + 1) % 5;
            Color c = colorIndex switch
            {
                0 => new Color(0.75f, 0.15f, 0.12f),
                1 => new Color(0.12f, 0.35f, 0.75f),
                2 => new Color(0.15f, 0.5f, 0.25f),
                3 => new Color(0.9f, 0.45f, 0.1f),
                _ => new Color(0.45f, 0.48f, 0.52f)
            };
            truckBodyRenderer.material.color = c;
            if (infoText) infoText.text = "Garage: " + colors[colorIndex];
        }

        public void ShowMissions()
        {
            if (infoText && game) infoText.text = game.GetMissionSummary();
        }

        public void CycleWeather()
        {
            if (weather) weather.CycleWeather();
            if (infoText && weather) infoText.text = "Weather: " + weather.CurrentWeather;
        }

        public void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ExitGame()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (infoText) infoText.text = "WebGL: close this tab to exit.";
#else
            Application.Quit();
#endif
        }
    }
}
