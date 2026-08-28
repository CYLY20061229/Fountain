using UnityEngine;

namespace MusicFountain.Config
{
    [CreateAssetMenu(menuName = "Music Fountain/Judgement Config", fileName = "JudgementConfig")]
    public sealed class JudgementConfig : ScriptableObject
    {
        [Header("Timing (milliseconds)")]
        [SerializeField, Min(1f)] private float perfectWindowMs = 80f;
        [SerializeField, Min(1f)] private float goodWindowMs = 160f;
        [SerializeField, Min(1f)] private float missWindowMs = 160f;
        [SerializeField, Range(-300f, 300f)] private float globalInputOffsetMs;

        [Header("Scoring")]
        [SerializeField, Min(0)] private int perfectScore = 100;
        [SerializeField, Min(0)] private int goodScore = 60;

        public double PerfectWindowSeconds => perfectWindowMs / 1000d;
        public double GoodWindowSeconds => goodWindowMs / 1000d;
        public double MissWindowSeconds => Mathf.Max(goodWindowMs, missWindowMs) / 1000d;
        public double GlobalInputOffsetSeconds => globalInputOffsetMs / 1000d;
        public float GlobalInputOffsetMs => globalInputOffsetMs;
        public int PerfectScore => perfectScore;
        public int GoodScore => goodScore;

        public void SetGlobalInputOffsetMs(float value) => globalInputOffsetMs = Mathf.Clamp(value, -300f, 300f);

        private void OnValidate()
        {
            goodWindowMs = Mathf.Max(perfectWindowMs, goodWindowMs);
            missWindowMs = Mathf.Max(goodWindowMs, missWindowMs);
        }
    }
}
