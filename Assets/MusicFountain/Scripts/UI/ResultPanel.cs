using MusicFountain.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MusicFountain.UI
{
    public sealed class ResultPanel : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text summary;
        [SerializeField] private Button replayButton;

        public void BindReplay(UnityAction action)
        {
            replayButton.onClick.RemoveAllListeners();
            replayButton.onClick.AddListener(action);
        }

        public void Hide() => root.SetActive(false);

        public void Show(ScoreSnapshot score)
        {
            root.SetActive(true);
            summary.text = $"PERFORMANCE COMPLETE\n\nSCORE  {score.Score:000000}\nACCURACY  {score.Accuracy:0.0}%\n\nPERFECT  {score.Perfect}\nGOOD  {score.Good}\nWRONG  {score.Wrong}\nMISS  {score.Miss}\n\nMAX COMBO  {score.MaxCombo}";
        }
    }
}
