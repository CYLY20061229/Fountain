using UnityEngine;

namespace MusicFountain.Config
{
    [CreateAssetMenu(menuName = "Music Fountain/Level Definition", fileName = "LevelDefinition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        [SerializeField] private SongDefinition song;
        [SerializeField] private TextAsset chartJson;
        [SerializeField] private FountainLayout fountainLayout;
        [SerializeField] private JudgementConfig judgement;
        [SerializeField] private FountainVisualConfig visuals;

        public SongDefinition Song => song;
        public TextAsset ChartJson => chartJson;
        public FountainLayout FountainLayout => fountainLayout;
        public JudgementConfig Judgement => judgement;
        public FountainVisualConfig Visuals => visuals;
    }
}
