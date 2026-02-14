// Assets/Scripts/Audio/SoundConfig.cs
using UnityEngine;
using System.Collections.Generic;

namespace ChestSystem.Audio
{
    [CreateAssetMenu(fileName = "SoundConfig", menuName = "Audio/Sound Config")]
    public class SoundConfig : ScriptableObject
    {
        [System.Serializable]
        public class SoundEntry
        {
            public SoundType Type;
            public AudioClip Clip;
            [Range(0f, 1f)] public float Volume = 1f;
        }

        public List<SoundEntry> Sounds;

        public AudioClip GetClip(SoundType type, out float volume)
        {
            var entry = Sounds.Find(s => s.Type == type);
            if (entry != null)
            {
                volume = entry.Volume;
                return entry.Clip;
            }
            volume = 1f;
            return null;
        }
    }
}