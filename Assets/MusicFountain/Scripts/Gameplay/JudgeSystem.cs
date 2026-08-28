using System;
using System.Collections.Generic;
using MusicFountain.Charts;
using MusicFountain.Config;
using MusicFountain.Input;
using UnityEngine;

namespace MusicFountain.Gameplay
{
    public sealed class JudgeSystem : MonoBehaviour
    {
        [SerializeField] private JudgementConfig config;
        [SerializeField, Tooltip("Wrong target hits consume the nearest note, preventing multi-tap guessing.")]
        private bool wrongTargetConsumesNote = true;

        private IReadOnlyList<RuntimeNote> notes = Array.Empty<RuntimeNote>();
        private bool[] judged = Array.Empty<bool>();
        private bool acceptingInput;

        public event Action<JudgementResult> OnJudged;
        public RuntimeNote NextNote { get; private set; }
        public JudgementResult? LastResult { get; private set; }

        public void Configure(JudgementConfig value) => config = value;

        public void BeginPhrase(RuntimePhrase phrase)
        {
            notes = phrase?.Notes ?? Array.Empty<RuntimeNote>();
            judged = new bool[notes.Count];
            acceptingInput = true;
            RefreshNextNote();
        }

        public void EndPhrase()
        {
            acceptingInput = false;
            NextNote = null;
        }

        public void ResetJudge()
        {
            notes = Array.Empty<RuntimeNote>();
            judged = Array.Empty<bool>();
            acceptingInput = false;
            NextNote = null;
            LastResult = null;
        }

        public void ProcessInput(InputHit hit)
        {
            if (!acceptingInput || config == null || notes.Count == 0)
                return;

            double adjustedTime = hit.SongTimestamp + config.GlobalInputOffsetSeconds;
            int closest = -1;
            double closestDistance = double.MaxValue;
            for (int i = 0; i < notes.Count; i++)
            {
                if (judged[i] || notes[i].Action != NoteActionType.Tap) continue;
                double distance = Math.Abs(adjustedTime - notes[i].Time);
                if (distance < closestDistance)
                {
                    closest = i;
                    closestDistance = distance;
                }
            }

            if (closest < 0 || closestDistance > config.GoodWindowSeconds)
                return;

            RuntimeNote note = notes[closest];
            bool correctTarget = string.Equals(note.TargetId, hit.TargetId, StringComparison.Ordinal);
            JudgementType type = !correctTarget
                ? JudgementType.WrongTarget
                : closestDistance <= config.PerfectWindowSeconds ? JudgementType.Perfect : JudgementType.Good;

            if (correctTarget || wrongTargetConsumesNote)
                judged[closest] = true;
            Publish(new JudgementResult(type, note, hit.TargetId, adjustedTime, adjustedTime - note.Time));
            RefreshNextNote();
        }

        public void Tick(double songTime)
        {
            if (!acceptingInput || config == null) return;
            for (int i = 0; i < notes.Count; i++)
            {
                if (judged[i] || notes[i].Action != NoteActionType.Tap) continue;
                if (songTime <= notes[i].Time + config.MissWindowSeconds) continue;
                judged[i] = true;
                Publish(new JudgementResult(JudgementType.Miss, notes[i], string.Empty, songTime, songTime - notes[i].Time));
            }
            RefreshNextNote();
        }

        private void Publish(JudgementResult result)
        {
            LastResult = result;
            OnJudged?.Invoke(result);
        }

        private void RefreshNextNote()
        {
            NextNote = null;
            for (int i = 0; i < notes.Count; i++)
                if (!judged[i]) { NextNote = notes[i]; break; }
        }
    }
}
