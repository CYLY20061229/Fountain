using MusicFountain.Config;
using UnityEngine;

namespace MusicFountain.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SongPlaybackController : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private double scheduleLeadSeconds = 0.15d;
        private AudioSource source;

        public DspSongClock Clock { get; } = new();
        public bool IsPlaying => Clock.IsScheduled && source != null && Clock.SongTime >= 0d;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
        }

        public void Schedule(SongDefinition song)
        {
            Stop();
            if (song == null || song.AudioClip == null)
            {
                Debug.LogError("Music Fountain needs an AudioClip assigned in SongDefinition.", this);
                return;
            }

            source.clip = song.AudioClip;
            double start = AudioSettings.dspTime + scheduleLeadSeconds;
            Clock.Schedule(start);
            source.PlayScheduled(start);
        }

        public void Stop()
        {
            if (source == null) source = GetComponent<AudioSource>();
            source.Stop();
            Clock.Reset();
        }
    }
}
