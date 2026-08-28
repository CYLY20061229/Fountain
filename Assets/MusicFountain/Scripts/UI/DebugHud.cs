using MusicFountain.Audio;
using MusicFountain.Config;
using MusicFountain.Gameplay;
using TMPro;
using UnityEngine;

namespace MusicFountain.UI
{
    public sealed class DebugHud : MonoBehaviour
    {
        [SerializeField] private bool visible;
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text text;
        [SerializeField] private SongPlaybackController playback;
        [SerializeField] private PhraseController phrases;
        [SerializeField] private JudgeSystem judge;
        private SongDefinition song;

        public void Configure(SongDefinition value) => song = value;
        public void SetVisible(bool value) { visible = value; if (root != null) root.SetActive(value); }

        private void Awake() => SetVisible(visible);

        private void Update()
        {
            if (!visible || text == null || playback == null) return;
            double songTime = playback.Clock.SongTime;
            string phraseId = phrases.CurrentPhrase?.Id ?? "-";
            string next = judge.NextNote == null ? "-" : $"{judge.NextNote.Time:F3} ({judge.NextNote.TargetId})";
            string last = "-";
            if (judge.LastResult is { } result)
                last = $"{result.Type} | input {result.InputTime:F3} | error {result.TimingError * 1000d:+0.0;-0.0;0} ms | {result.ActualTargetId}";
            text.text = $"DSP {playback.Clock.DspTime:F3}\nSONG {songTime:F3}\nBEAT {(song == null ? 0d : song.SongSecondsToBeat(songTime)):F2}\nPHRASE {phraseId}\nSTATE {phrases.State}\nNEXT {next}\nLAST {last}";
        }
    }
}
