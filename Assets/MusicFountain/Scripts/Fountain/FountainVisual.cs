using System.Collections;
using MusicFountain.Config;
using UnityEngine;

namespace MusicFountain.Fountain
{
    public enum FountainVisualState { Idle, Active, Perfect, Good, Wrong, Miss }

    public sealed class FountainVisual : MonoBehaviour
    {
        [SerializeField] private FountainVisualConfig config;
        [SerializeField] private Transform waterColumn;
        [SerializeField] private Renderer waterRenderer;
        [SerializeField] private ParticleSystem splash;
        [SerializeField] private Transform ripple;

        private Coroutine animationRoutine;
        private MaterialPropertyBlock propertyBlock;
        private Vector3 baseScale;

        public FountainVisualState State { get; private set; } = FountainVisualState.Idle;

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
            if (waterColumn != null) baseScale = waterColumn.localScale;
            SetIdleImmediate();
        }

        public void Configure(FountainVisualConfig value) { config = value; SetIdleImmediate(); }
        public void PlayActive() => Play(FountainVisualState.Active, 0.65f, config.GoodColor, false);
        public void PlayPerfect() => Play(FountainVisualState.Perfect, config.PerfectScaleMultiplier, config.PerfectColor, true);
        public void PlayGood() => Play(FountainVisualState.Good, config.GoodScaleMultiplier, config.GoodColor, true);
        public void PlayWrong() => Play(FountainVisualState.Wrong, 0.55f, config.WrongColor, false);
        public void PlayMiss() => Play(FountainVisualState.Miss, 0.35f, config.MissColor, false);

        public void SetIdleImmediate()
        {
            State = FountainVisualState.Idle;
            if (config == null || waterColumn == null) return;
            SetHeight(config.IdleHeight);
            SetColor(config.IdleColor);
            if (ripple != null) ripple.localScale = Vector3.one;
        }

        private void Play(FountainVisualState state, float multiplier, Color color, bool emitSplash)
        {
            if (config == null || waterColumn == null) return;
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = StartCoroutine(Animate(state, multiplier, color, emitSplash));
        }

        private IEnumerator Animate(FountainVisualState state, float multiplier, Color color, bool emitSplash)
        {
            State = state;
            SetColor(color);
            if (emitSplash && splash != null) splash.Emit(config.SplashAmount);
            float start = waterColumn.localScale.y;
            float peak = config.HitHeight * multiplier;
            float elapsed = 0f;
            while (elapsed < config.RiseDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                SetHeight(Mathf.Lerp(start, peak, config.AnimationCurve.Evaluate(elapsed / config.RiseDuration)));
                AnimateRipple(elapsed / config.RiseDuration);
                yield return null;
            }
            elapsed = 0f;
            while (elapsed < config.FallDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                SetHeight(Mathf.Lerp(peak, config.IdleHeight, config.AnimationCurve.Evaluate(elapsed / config.FallDuration)));
                yield return null;
            }
            SetIdleImmediate();
            animationRoutine = null;
        }

        private void AnimateRipple(float t)
        {
            if (ripple == null) return;
            float size = Mathf.Lerp(1f, config.RippleSize, t);
            ripple.localScale = new Vector3(size, 1f, size);
        }

        private void SetHeight(float height)
        {
            Vector3 scale = baseScale;
            scale.y = height;
            waterColumn.localScale = scale;
            Vector3 local = waterColumn.localPosition;
            local.y = height * 0.5f;
            waterColumn.localPosition = local;
        }

        private void SetColor(Color color)
        {
            if (waterRenderer == null) return;
            waterRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor("_BaseColor", color);
            propertyBlock.SetColor("_Color", color);
            waterRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
