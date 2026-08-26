using System;
using UnityEngine;

namespace MusicFountain.Input
{
    public readonly struct InputHit
    {
        public InputHit(string targetId, double songTimestamp, Vector2 pointerPosition)
        {
            TargetId = targetId;
            SongTimestamp = songTimestamp;
            PointerPosition = pointerPosition;
        }

        public string TargetId { get; }
        public double SongTimestamp { get; }
        public Vector2 PointerPosition { get; }
    }

    public interface IRhythmInputSource
    {
        event Action<InputHit> OnInput;
        bool Enabled { get; set; }
    }
}
