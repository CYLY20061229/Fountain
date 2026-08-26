using System;
using MusicFountain.Charts;
using UnityEngine;

namespace MusicFountain.Gameplay
{
    public enum PhraseState { None, Listen, Transition, Response, Completed }

    public sealed class PhraseController : MonoBehaviour
    {
        private RuntimeChart chart;
        private int phraseIndex = -1;

        public event Action<RuntimePhrase> OnPhraseListenStarted;
        public event Action<RuntimePhrase> OnPhraseTransitionStarted;
        public event Action<RuntimePhrase> OnPhraseResponseStarted;
        public event Action<RuntimePhrase> OnPhraseCompleted;

        public PhraseState State { get; private set; }
        public RuntimePhrase CurrentPhrase => chart != null && phraseIndex >= 0 && phraseIndex < chart.Phrases.Count ? chart.Phrases[phraseIndex] : null;

        public void ResetPhrases(RuntimeChart runtimeChart)
        {
            chart = runtimeChart;
            phraseIndex = -1;
            State = PhraseState.None;
        }

        public void Tick(double songTime)
        {
            if (chart == null || chart.Phrases.Count == 0) return;
            RuntimePhrase current = CurrentPhrase;
            if (current == null)
            {
                if (songTime >= chart.Phrases[0].CallStartTime) StartPhrase(0);
                return;
            }

            switch (State)
            {
                case PhraseState.Listen when songTime >= current.CallEndTime:
                    State = PhraseState.Transition;
                    OnPhraseTransitionStarted?.Invoke(current);
                    break;
                case PhraseState.Transition when songTime >= current.ResponseStartTime:
                    State = PhraseState.Response;
                    OnPhraseResponseStarted?.Invoke(current);
                    break;
                case PhraseState.Response when songTime >= current.ResponseEndTime:
                    State = PhraseState.Completed;
                    OnPhraseCompleted?.Invoke(current);
                    if (phraseIndex + 1 < chart.Phrases.Count && songTime >= chart.Phrases[phraseIndex + 1].CallStartTime)
                        StartPhrase(phraseIndex + 1);
                    break;
                case PhraseState.Completed when phraseIndex + 1 < chart.Phrases.Count && songTime >= chart.Phrases[phraseIndex + 1].CallStartTime:
                    StartPhrase(phraseIndex + 1);
                    break;
            }
        }

        private void StartPhrase(int index)
        {
            phraseIndex = index;
            State = PhraseState.Listen;
            OnPhraseListenStarted?.Invoke(CurrentPhrase);
        }
    }
}
