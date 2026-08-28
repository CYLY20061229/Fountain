using System;
using MusicFountain.Config;
using UnityEngine;

namespace MusicFountain.Gameplay
{
    public readonly struct ScoreSnapshot
    {
        public ScoreSnapshot(int score, int combo, int maxCombo, int perfect, int good, int wrong, int miss)
        {
            Score = score; Combo = combo; MaxCombo = maxCombo; Perfect = perfect; Good = good; Wrong = wrong; Miss = miss;
        }
        public int Score { get; }
        public int Combo { get; }
        public int MaxCombo { get; }
        public int Perfect { get; }
        public int Good { get; }
        public int Wrong { get; }
        public int Miss { get; }
        public int Total => Perfect + Good + Wrong + Miss;
        public float Accuracy => Total == 0 ? 0f : (Perfect + Good * 0.6f) / Total * 100f;
    }

    public sealed class ScoreSystem : MonoBehaviour
    {
        [SerializeField] private JudgementConfig config;
        public event Action<ScoreSnapshot> OnScoreChanged;
        public ScoreSnapshot Current { get; private set; }

        public void Configure(JudgementConfig value) => config = value;

        public void ResetScore()
        {
            Current = new ScoreSnapshot();
            OnScoreChanged?.Invoke(Current);
        }

        public void Apply(JudgementResult result)
        {
            ScoreSnapshot old = Current;
            int score = old.Score, combo = old.Combo, perfect = old.Perfect, good = old.Good, wrong = old.Wrong, miss = old.Miss;
            switch (result.Type)
            {
                case JudgementType.Perfect: score += config.PerfectScore; combo++; perfect++; break;
                case JudgementType.Good: score += config.GoodScore; combo++; good++; break;
                case JudgementType.WrongTarget: combo = 0; wrong++; break;
                case JudgementType.Miss: combo = 0; miss++; break;
            }
            Current = new ScoreSnapshot(score, combo, Math.Max(old.MaxCombo, combo), perfect, good, wrong, miss);
            OnScoreChanged?.Invoke(Current);
        }
    }
}
