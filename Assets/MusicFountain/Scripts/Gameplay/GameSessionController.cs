using System;
using System.Collections.Generic;
using MusicFountain.Audio;
using MusicFountain.Charts;
using MusicFountain.Config;
using MusicFountain.Fountain;
using MusicFountain.Input;
using MusicFountain.UI;
using UnityEngine;

namespace MusicFountain.Gameplay
{
    public enum GameSessionState { Ready, Playing, Finished }

    public sealed class GameSessionController : MonoBehaviour
    {
        [Header("Level")]
        [SerializeField] private LevelDefinition level;

        [Header("Core modules")]
        [SerializeField] private SongPlaybackController playback;
        [SerializeField] private PhraseController phrases;
        [SerializeField] private JudgeSystem judge;
        [SerializeField] private ScoreSystem score;
        [SerializeField] private PointerFountainInput pointerInput;

        [Header("Presentation")]
        [SerializeField] private FountainTarget[] fountains;
        [SerializeField] private StartPanel startPanel;
        [SerializeField] private GameplayHUD gameplayHud;
        [SerializeField] private PhaseIndicator phaseIndicator;
        [SerializeField] private ResultPanel resultPanel;
        [SerializeField] private DebugHud debugHud;

        private readonly Dictionary<string, FountainTarget> targets = new(StringComparer.Ordinal);
        private RuntimeChart runtimeChart;

        public event Action OnSongStarted;
        public event Action OnSongFinished;
        public GameSessionState State { get; private set; } = GameSessionState.Ready;

        private void Awake()
        {
            BuildTargetMap();
            startPanel.BindStart(StartSession);
            resultPanel.BindReplay(StartSession);
            gameplayHud.InputOffsetSlider.onValueChanged.AddListener(SetInputOffset);
            pointerInput.OnInput += HandleInput;
            phrases.OnPhraseListenStarted += HandleListen;
            phrases.OnPhraseTransitionStarted += HandleTransition;
            phrases.OnPhraseResponseStarted += HandleResponse;
            phrases.OnPhraseCompleted += HandlePhraseCompleted;
            judge.OnJudged += HandleJudgement;
            score.OnScoreChanged += gameplayHud.ShowScore;
            ShowReady();
        }

        private void OnDestroy()
        {
            pointerInput.OnInput -= HandleInput;
            phrases.OnPhraseListenStarted -= HandleListen;
            phrases.OnPhraseTransitionStarted -= HandleTransition;
            phrases.OnPhraseResponseStarted -= HandleResponse;
            phrases.OnPhraseCompleted -= HandlePhraseCompleted;
            judge.OnJudged -= HandleJudgement;
            score.OnScoreChanged -= gameplayHud.ShowScore;
            foreach (FountainTarget target in fountains)
                if (target != null) target.OnPressed -= HandleTargetPressed;
        }

        private void Update()
        {
            if (State != GameSessionState.Playing || !playback.Clock.IsScheduled) return;
            double songTime = playback.Clock.SongTime;
            if (songTime < 0d) return;

            judge.Tick(songTime);
            phrases.Tick(songTime);
            double audioEndTime = level.Song.AudioClip != null ? level.Song.AudioClip.length : double.PositiveInfinity;
            double levelEndTime = runtimeChart != null ? runtimeChart.EndTime : audioEndTime;
            if (songTime >= Math.Min(audioEndTime, levelEndTime))
                FinishSession();
        }

        public void StartSession()
        {
            if (!TryPrepareLevel()) return;
            resultPanel.Hide();
            startPanel.Hide();
            phaseIndicator.Hide();
            score.ResetScore();
            judge.ResetJudge();
            phrases.ResetPhrases(runtimeChart);
            pointerInput.Enabled = false;
            playback.Schedule(level.Song);
            State = GameSessionState.Playing;
            OnSongStarted?.Invoke();
        }

        public void FinishSession()
        {
            if (State != GameSessionState.Playing) return;
            judge.Tick(playback.Clock.SongTime + level.Judgement.MissWindowSeconds + 0.001d);
            judge.EndPhrase();
            pointerInput.Enabled = false;
            playback.Stop();
            phaseIndicator.Hide();
            State = GameSessionState.Finished;
            resultPanel.Show(score.Current);
            OnSongFinished?.Invoke();
        }

        private bool TryPrepareLevel()
        {
            if (level == null || level.Song == null || level.ChartJson == null || level.Judgement == null || level.Visuals == null)
            {
                Debug.LogError("LevelDefinition is missing Song, Chart, Judgement, or Visuals.", this);
                return false;
            }
            if (level.Song.AudioClip == null)
            {
                Debug.LogError("Assign a test AudioClip to the SongDefinition before pressing START.", level.Song);
                return false;
            }
            try { runtimeChart = ChartLoader.Load(level.ChartJson, level.Song); }
            catch (Exception exception) { Debug.LogException(exception, level.ChartJson); return false; }

            judge.Configure(level.Judgement);
            score.Configure(level.Judgement);
            debugHud.Configure(level.Song);
            gameplayHud.ShowInputOffset(level.Judgement.GlobalInputOffsetMs);
            foreach (FountainTarget target in fountains)
                if (target != null && target.Visual != null) target.Visual.Configure(level.Visuals);
            ValidateChartTargets();
            return true;
        }

        private void ShowReady()
        {
            State = GameSessionState.Ready;
            pointerInput.Enabled = false;
            startPanel.Show();
            resultPanel.Hide();
            phaseIndicator.Hide();
            score.ResetScore();
            if (level != null && level.Judgement != null)
                gameplayHud.ShowInputOffset(level.Judgement.GlobalInputOffsetMs);
        }

        private void HandleInput(InputHit hit) => judge.ProcessInput(hit);
        private void HandleListen(RuntimePhrase phrase) { pointerInput.Enabled = false; phaseIndicator.ShowListen(); }
        private void HandleTransition(RuntimePhrase phrase) { pointerInput.Enabled = false; phaseIndicator.ShowTransition(); }
        private void HandleResponse(RuntimePhrase phrase) { judge.BeginPhrase(phrase); pointerInput.Enabled = true; phaseIndicator.ShowResponse(); }

        private void HandlePhraseCompleted(RuntimePhrase phrase)
        {
            judge.Tick(phrase.ResponseEndTime + level.Judgement.MissWindowSeconds + 0.001d);
            judge.EndPhrase();
            pointerInput.Enabled = false;
            phaseIndicator.Hide();
        }

        private void HandleJudgement(JudgementResult result)
        {
            score.Apply(result);
            string visualTarget = result.Type == JudgementType.Miss ? result.Note.TargetId : result.ActualTargetId;
            if (!targets.TryGetValue(visualTarget, out FountainTarget target) || target.Visual == null) return;
            switch (result.Type)
            {
                case JudgementType.Perfect: target.Visual.PlayPerfect(); break;
                case JudgementType.Good: target.Visual.PlayGood(); break;
                case JudgementType.WrongTarget: target.Visual.PlayWrong(); break;
                case JudgementType.Miss: target.Visual.PlayMiss(); break;
            }
        }

        private void SetInputOffset(float value)
        {
            if (level == null || level.Judgement == null) return;
            level.Judgement.SetGlobalInputOffsetMs(value);
            gameplayHud.ShowInputOffset(level.Judgement.GlobalInputOffsetMs);
        }

        private void BuildTargetMap()
        {
            targets.Clear();
            foreach (FountainTarget target in fountains)
            {
                if (target == null || string.IsNullOrWhiteSpace(target.TargetId)) continue;
                if (!targets.TryAdd(target.TargetId, target))
                    Debug.LogError($"Duplicate FountainTarget id '{target.TargetId}'.", target);
                target.OnPressed += HandleTargetPressed;
            }
        }

        private void HandleTargetPressed(FountainTarget target)
        {
            if (State == GameSessionState.Playing && pointerInput.Enabled)
                target.Visual?.PlayActive();
        }

        private void ValidateChartTargets()
        {
            foreach (RuntimePhrase phrase in runtimeChart.Phrases)
                foreach (RuntimeNote note in phrase.Notes)
                    if (!targets.ContainsKey(note.TargetId))
                        Debug.LogError($"Chart target '{note.TargetId}' has no FountainTarget in the scene.", this);
        }
    }
}
