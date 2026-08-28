using System;

namespace MusicFountain.Charts
{
    public enum NoteActionType { Tap, Hold, Slide }

    [Serializable]
    public sealed class ChartData
    {
        public int version = 1;
        public ChartPhraseData[] phrases = Array.Empty<ChartPhraseData>();
    }

    [Serializable]
    public sealed class ChartPhraseData
    {
        public string id;
        public double callStartBeat;
        public double callEndBeat;
        public double responseStartBeat;
        public double responseEndBeat;
        public ChartNoteData[] notes = Array.Empty<ChartNoteData>();
    }

    [Serializable]
    public sealed class ChartNoteData
    {
        public double beat;
        public string targetId;
        public string action = "tap";
        public double duration;
    }
}
