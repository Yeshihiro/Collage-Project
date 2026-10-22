using Project.KT_2;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(AudioSO))]
    public class AudioSOEditor : UnityEditor.Editor
    {
        private bool _listActive;
        private bool _textAreaActive;

        private SerializedProperty _uidProperty;
        private SerializedProperty _audioTypeProperty;

        private SerializedProperty _dangerousListProperty;
        private SerializedProperty _intermediateListProperty;
        private SerializedProperty _peacefulListProperty;

        private SerializedProperty _textAreaProperty;

        private void Awake()
        {
            _uidProperty = serializedObject.FindProperty("_uid");
            _audioTypeProperty = serializedObject.FindProperty("_audioType");

            _dangerousListProperty = serializedObject.FindProperty("_dangerousAudioList");
            _intermediateListProperty = serializedObject.FindProperty("_intermediateAudioList");
            _peacefulListProperty = serializedObject.FindProperty("_peacefulAudioList");

            _textAreaProperty = serializedObject.FindProperty("_text");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.PropertyField(_uidProperty);
            EditorGUILayout.PropertyField(_audioTypeProperty);
            if (GUILayout.Button("Show list")) _listActive = true;
            if (GUILayout.Button("Show text area")) _textAreaActive = true;
            if (GUILayout.Button("Hide all"))
            {
                _listActive = false;
                _textAreaActive = false;
            }


            if (_listActive)
            {
                switch (_audioTypeProperty.enumValueIndex)
                {
                    case 0:
                        EditorGUILayout.PropertyField(_dangerousListProperty, true);
                        break;
                    case 1:
                        EditorGUILayout.PropertyField(_intermediateListProperty, true);
                        break;
                    case 2:
                        EditorGUILayout.PropertyField(_peacefulListProperty, true);
                        break;
                }
            }

            if (_textAreaActive)
                EditorGUILayout.PropertyField(_textAreaProperty, true);
        }
    }
}