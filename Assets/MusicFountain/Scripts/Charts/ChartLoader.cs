using System;
using System.Collections.Generic;
using MusicFountain.Config;
using UnityEngine;

namespace MusicFountain.Charts
{
    public static class ChartLoader
    {
        public static RuntimeChart Load(TextAsset json, SongDefinition song)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));
            if (song == null) throw new ArgumentNullException(nameof(song));

            ChartData source = JsonUtility.FromJson<ChartData>(json.text);
            if (source == null || source.phrases == null)
                throw new FormatException("Chart JSON has no phrases array.");

            var phrases = new List<RuntimePhrase>(source.phrases.Length);
            int noteIndex = 0;
            foreach (ChartPhraseData phrase in source.phrases)
            {
                ValidatePhrase(phrase);
                var notes = new List<RuntimeNote>(phrase.notes.Length);
                foreach (ChartNoteData note in phrase.notes)
                {
                    if (!Enum.TryParse(note.action, true, out NoteActionType action))
                        throw new FormatException($"Unknown note action '{note.action}' in phrase '{phrase.id}'.");
                    if (string.IsNullOrWhiteSpace(note.targetId))
                        throw new FormatException($"A note in phrase '{phrase.id}' has no targetId.");

                    notes.Add(new RuntimeNote
                    {
                        Index = noteIndex++, Beat = note.beat,
                        Time = song.BeatToSongSeconds(note.beat), TargetId = note.targetId,
                        Action = action, Duration = song.BeatToSeconds(note.beat + note.duration) - song.BeatToSeconds(note.beat)
                    });
                }
                notes.Sort((a, b) => a.Time.CompareTo(b.Time));
                phrases.Add(new RuntimePhrase
                {
                    Id = phrase.id,
                    CallStartTime = song.BeatToSongSeconds(phrase.callStartBeat),
                    CallEndTime = song.BeatToSongSeconds(phrase.callEndBeat),
                    ResponseStartTime = song.BeatToSongSeconds(phrase.responseStartBeat),
                    ResponseEndTime = song.BeatToSongSeconds(phrase.responseEndBeat),
                    Notes = notes
                });
            }
            phrases.Sort((a, b) => a.CallStartTime.CompareTo(b.CallStartTime));
            return new RuntimeChart(phrases);
        }

        private static void ValidatePhrase(ChartPhraseData phrase)
        {
            if (phrase == null || string.IsNullOrWhiteSpace(phrase.id))
                throw new FormatException("Every phrase needs a non-empty id.");
            if (!(phrase.callStartBeat <= phrase.callEndBeat && phrase.callEndBeat <= phrase.responseStartBeat && phrase.responseStartBeat <= phrase.responseEndBeat))
                throw new FormatException($"Phrase '{phrase.id}' windows are not chronological.");
            phrase.notes ??= Array.Empty<ChartNoteData>();
            foreach (ChartNoteData note in phrase.notes)
                if (note.beat < phrase.responseStartBeat || note.beat > phrase.responseEndBeat)
                    throw new FormatException($"Note at beat {note.beat} is outside response window '{phrase.id}'.");
        }
    }
}
