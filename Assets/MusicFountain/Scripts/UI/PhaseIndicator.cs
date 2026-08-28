using TMPro;
using UnityEngine;

namespace MusicFountain.UI
{
    public sealed class PhaseIndicator : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        public void ShowListen() => Show("LISTEN", new Color(0.65f, 0.85f, 1f));
        public void ShowTransition() => Show("REMEMBER", new Color(0.75f, 0.75f, 0.85f));
        public void ShowResponse() => Show("ECHO", new Color(0.45f, 1f, 0.85f));
        public void Hide() { if (label != null) label.text = string.Empty; }

        private void Show(string value, Color color)
        {
            if (label == null) return;
            label.text = value;
            label.color = color;
        }
    }
}
