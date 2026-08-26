using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MusicFountain.UI
{
    public sealed class StartPanel : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button startButton;

        public void BindStart(UnityAction action)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(action);
        }
        public void Show() => root.SetActive(true);
        public void Hide() => root.SetActive(false);
    }
}
