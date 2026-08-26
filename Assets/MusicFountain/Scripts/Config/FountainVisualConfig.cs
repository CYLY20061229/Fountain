using UnityEngine;

namespace MusicFountain.Config
{
    [CreateAssetMenu(menuName = "Music Fountain/Fountain Visual Config", fileName = "FountainVisualConfig")]
    public sealed class FountainVisualConfig : ScriptableObject
    {
        [Header("Water column")]
        [SerializeField, Min(0.01f)] private float idleHeight = 0.18f;
        [SerializeField, Min(0.01f)] private float hitHeight = 2.4f;
        [SerializeField, Min(0.01f)] private float riseDuration = 0.09f;
        [SerializeField, Min(0.01f)] private float fallDuration = 0.28f;
        [SerializeField, Min(0.1f)] private float perfectScaleMultiplier = 1.2f;
        [SerializeField, Min(0.1f)] private float goodScaleMultiplier = 0.9f;
        [SerializeField] private AnimationCurve animationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Effects")]
        [SerializeField, Min(0)] private int splashAmount = 18;
        [SerializeField, Min(0.01f)] private float rippleSize = 1.5f;
        [SerializeField] private Color idleColor = new(0.15f, 0.55f, 0.9f, 0.75f);
        [SerializeField] private Color perfectColor = new(0.35f, 1f, 0.85f, 1f);
        [SerializeField] private Color goodColor = new(0.35f, 0.75f, 1f, 1f);
        [SerializeField] private Color wrongColor = new(1f, 0.25f, 0.3f, 1f);
        [SerializeField] private Color missColor = new(0.45f, 0.45f, 0.55f, 1f);

        public float IdleHeight => idleHeight;
        public float HitHeight => hitHeight;
        public float RiseDuration => riseDuration;
        public float FallDuration => fallDuration;
        public float PerfectScaleMultiplier => perfectScaleMultiplier;
        public float GoodScaleMultiplier => goodScaleMultiplier;
        public AnimationCurve AnimationCurve => animationCurve;
        public int SplashAmount => splashAmount;
        public float RippleSize => rippleSize;
        public Color IdleColor => idleColor;
        public Color PerfectColor => perfectColor;
        public Color GoodColor => goodColor;
        public Color WrongColor => wrongColor;
        public Color MissColor => missColor;
    }
}
