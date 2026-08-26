using System;
using System.Collections.Generic;
using UnityEngine;

namespace MusicFountain.Config
{
    [CreateAssetMenu(menuName = "Music Fountain/Fountain Layout", fileName = "FountainLayout")]
    public sealed class FountainLayout : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string targetId;
            public string displayName;
            public Vector3 position;
        }

        [SerializeField] private Entry[] fountains = Array.Empty<Entry>();
        public IReadOnlyList<Entry> Fountains => fountains;
    }
}
