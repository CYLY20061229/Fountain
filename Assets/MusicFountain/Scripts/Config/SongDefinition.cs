using System;
using UnityEngine;

namespace MusicFountain.Config
{
    [CreateAssetMenu(menuName = "Music Fountain/Song Definition", fileName = "SongDefinition")]
    public sealed class SongDefinition : ScriptableObject
    {
        [Serializable]
        public struct TempoChange
        {
            [Min(0f)] public double beat;
            [Min(1f)] public double bpm;
        }

        [SerializeField] private AudioClip audioClip;
        [SerializeField, Min(1f)] private double bpm = 120d;
        [SerializeField, Tooltip("Seconds from the AudioClip start to chart beat zero.")]
        private double songOffsetSeconds;
        [SerializeField] private string songName = "Untitled";
        [SerializeField] private string artist = "Unknown";
        [SerializeField, Tooltip("Optional tempo changes after beat zero. Beat 0 uses BPM above.")]
        private TempoChange[] tempoChanges = Array.Empty<TempoChange>();

        public AudioClip AudioClip => audioClip;
        public double Bpm => Math.Max(1d, bpm);
        public double SongOffsetSeconds => songOffsetSeconds;
        public string SongName => songName;
        public string Artist => artist;

        public double BeatToSeconds(double beat)
        {
            if (beat <= 0d)
                return beat * 60d / Bpm;

            double seconds = 0d;
            double previousBeat = 0d;
            double currentBpm = Bpm;
            TempoChange[] changes = GetSortedTempoChanges();

            foreach (TempoChange change in changes)
            {
                if (change.beat <= 0d)
                {
                    currentBpm = Math.Max(1d, change.bpm);
                    continue;
                }

                if (change.beat >= beat)
                    break;

                seconds += (change.beat - previousBeat) * 60d / currentBpm;
                previousBeat = change.beat;
                currentBpm = Math.Max(1d, change.bpm);
            }

            return seconds + (beat - previousBeat) * 60d / currentBpm;
        }

        public double SecondsToBeat(double seconds)
        {
            if (seconds <= 0d)
                return seconds * Bpm / 60d;

            double elapsed = 0d;
            double previousBeat = 0d;
            double currentBpm = Bpm;
            TempoChange[] changes = GetSortedTempoChanges();

            foreach (TempoChange change in changes)
            {
                if (change.beat <= 0d)
                {
                    currentBpm = Math.Max(1d, change.bpm);
                    continue;
                }

                double segmentSeconds = (change.beat - previousBeat) * 60d / currentBpm;
                if (elapsed + segmentSeconds >= seconds)
                    return previousBeat + (seconds - elapsed) * currentBpm / 60d;

                elapsed += segmentSeconds;
                previousBeat = change.beat;
                currentBpm = Math.Max(1d, change.bpm);
            }

            return previousBeat + (seconds - elapsed) * currentBpm / 60d;
        }

        public double BeatToSongSeconds(double beat) => songOffsetSeconds + BeatToSeconds(beat);
        public double SongSecondsToBeat(double songSeconds) => SecondsToBeat(songSeconds - songOffsetSeconds);

        private TempoChange[] GetSortedTempoChanges()
        {
            TempoChange[] copy = tempoChanges == null ? Array.Empty<TempoChange>() : (TempoChange[])tempoChanges.Clone();
            Array.Sort(copy, (a, b) => a.beat.CompareTo(b.beat));
            return copy;
        }
    }
}
