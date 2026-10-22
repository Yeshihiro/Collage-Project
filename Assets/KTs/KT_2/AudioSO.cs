using System.Collections.Generic;
using Editor;
using UnityEngine;

namespace Project.KT_2
{
    [CreateAssetMenu(fileName = "AudioSO", menuName = "Scriptable Objects/AudioSO")]
    public class AudioSO : ScriptableObject
    {
        [SerializeField] private string _uid;
        [SerializeField] private AudioType _audioType;
        [SerializeField] private List<AudioEntity> _dangerousAudioList;
        [SerializeField] private List<AudioEntity> _intermediateAudioList;
        [SerializeField] private List<AudioEntity> _peacefulAudioList;
        [SerializeField, TextArea(5, 15)] private string _text;
    }

    public enum AudioType
    {
        Dangerous,
        Intermediate,
        Peaceful,
    }
}