using UnityEngine;

namespace TruckSim
{
    /// <summary>
    /// Engine audio loop with RPM-based pitch, plus horn on H.
    /// Assign an engine loop AudioClip and a horn AudioClip in the Inspector.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public TruckController truck;
        public AudioClip engineLoop;
        public AudioClip hornClip;
        public float idlePitch = 0.6f;
        public float maxPitch = 2.2f;

        private AudioSource engineSource;

        void Start()
        {
            engineSource = GetComponent<AudioSource>();
            engineSource.clip = engineLoop;
            engineSource.loop = true;
            engineSource.playOnAwake = false;
            if (engineLoop) engineSource.Play();
        }

        void Update()
        {
            if (truck == null) return;
            bool active = truck.engineOn && engineLoop != null;
            if (active && !engineSource.isPlaying) engineSource.Play();
            if (!active && engineSource.isPlaying) engineSource.Pause();
            engineSource.pitch = Mathf.Lerp(idlePitch, maxPitch, Mathf.Clamp01(truck.Rpm / 2600f));
            if (Input.GetKeyDown(KeyCode.H) && hornClip != null)
                AudioSource.PlayClipAtPoint(hornClip, transform.position);
        }
    }
}
