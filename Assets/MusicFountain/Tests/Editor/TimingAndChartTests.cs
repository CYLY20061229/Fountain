using System.Reflection;
using MusicFountain.Charts;
using MusicFountain.Config;
using NUnit.Framework;
using UnityEngine;

namespace MusicFountain.Tests
{
    public sealed class TimingAndChartTests
    {
        [Test]
        public void BeatAndSecondConversionsRoundTrip()
        {
            SongDefinition song = ScriptableObject.CreateInstance<SongDefinition>();
            Set(song, "bpm", 90d);
            Assert.That(song.BeatToSeconds(12d), Is.EqualTo(8d).Within(0.0001d));
            Assert.That(song.SecondsToBeat(8d), Is.EqualTo(12d).Within(0.0001d));
            Object.DestroyImmediate(song);
        }

        [Test]
        public void ChartLoaderUsesTargetIdsAndSongOffset()
        {
            SongDefinition song = ScriptableObject.CreateInstance<SongDefinition>();
            Set(song, "bpm", 120d);
            Set(song, "songOffsetSeconds", 1d);
            TextAsset json = new("{\"version\":1,\"phrases\":[{\"id\":\"p\",\"callStartBeat\":0,\"callEndBeat\":2,\"responseStartBeat\":2,\"responseEndBeat\":4,\"notes\":[{\"beat\":3,\"targetId\":\"any_future_target\",\"action\":\"tap\",\"duration\":0}]}]}");
            RuntimeChart chart = ChartLoader.Load(json, song);
            Assert.That(chart.Phrases[0].Notes[0].TargetId, Is.EqualTo("any_future_target"));
            Assert.That(chart.Phrases[0].Notes[0].Time, Is.EqualTo(2.5d).Within(0.0001d));
            Assert.That(chart.EndTime, Is.EqualTo(3d).Within(0.0001d));
            Object.DestroyImmediate(song);
        }

        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
