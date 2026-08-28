using MusicFountain.Charts;

namespace MusicFountain.Gameplay
{
    public enum JudgementType { Perfect, Good, WrongTarget, Miss }

    public readonly struct JudgementResult
    {
        public JudgementResult(JudgementType type, RuntimeNote note, string actualTargetId, double inputTime, double timingError)
        {
            Type = type;
            Note = note;
            ActualTargetId = actualTargetId;
            InputTime = inputTime;
            TimingError = timingError;
        }

        public JudgementType Type { get; }
        public RuntimeNote Note { get; }
        public string ActualTargetId { get; }
        public double InputTime { get; }
        public double TimingError { get; }
    }
}
