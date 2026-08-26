using MusicFountain.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MusicFountain.UI
{
    public sealed class GameplayHUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text comboText;
        [SerializeField] private Slider inputOffsetSlider;
        [SerializeField] private TMP_Text inputOffsetText;

        public Slider InputOffsetSlider => inputOffsetSlider;

        public void ShowScore(ScoreSnapshot score)
        {
            if (scoreText != null) scoreText.text = $"SCORE  {score.Score:000000}";
            if (comboText != null) comboText.text = score.Combo > 0 ? $"COMBO  {score.Combo}" : string.Empty;
        }

        public void ShowInputOffset(float milliseconds)
        {
            if (inputOffsetText != null) inputOffsetText.text = $"INPUT OFFSET  {milliseconds:+0;-0;0} ms";
            if (inputOffsetSlider != null) inputOffsetSlider.SetValueWithoutNotify(milliseconds);
        }
    }
}
