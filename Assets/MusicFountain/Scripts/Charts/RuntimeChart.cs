using System;
using System.Collections.Generic;

namespace MusicFountain.Charts
{
    public sealed class RuntimeChart
    {
        public RuntimeChart(IReadOnlyList<RuntimePhrase> phrases) => Phrases = phrases;
        public IReadOnlyList<RuntimePhrase> Phrases { get; }
    }

    public sealed class RuntimePhrase
    {
        public string Id { get; set; }
        public double CallStartTime { get; set; }
        public double CallEndTime { get; set; }
        public double ResponseStartTime { get; set; }
        public double ResponseEndTime { get; set; }
        public IReadOnlyList<RuntimeNote> Notes { get; set; } = Array.Empty<RuntimeNote>();
    }

    public sealed class RuntimeNote
    {
        public int Index { get; set; }
        public double Beat { get; set; }
        public double Time { get; set; }
        public string TargetId { get; set; }
        public NoteActionType Action { get; set; }
        public double Duration { get; set; }
    }
}
