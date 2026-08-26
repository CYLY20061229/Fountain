using System;
using UnityEngine;

namespace MusicFountain.Audio
{
    public sealed class DspSongClock
    {
        private double scheduledDspTime;

        public bool IsScheduled { get; private set; }
        public double ScheduledDspTime => scheduledDspTime;
        public double DspTime => AudioSettings.dspTime;
        public double SongTime => IsScheduled ? AudioSettings.dspTime - scheduledDspTime : 0d;

        public void Schedule(double dspStartTime)
        {
            if (dspStartTime < AudioSettings.dspTime)
                throw new ArgumentOutOfRangeException(nameof(dspStartTime), "DSP start cannot be in the past.");
            scheduledDspTime = dspStartTime;
            IsScheduled = true;
        }

        public void Reset()
        {
            scheduledDspTime = 0d;
            IsScheduled = false;
        }
    }
}
