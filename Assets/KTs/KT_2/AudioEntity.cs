using System;
using UnityEngine;

namespace Editor
{
    [Serializable]
    public class AudioEntity
    {
        public AudioClip _clip;
        [Range(0, 1)] public float _volume;
    }
}