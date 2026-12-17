using System;
using UnityEngine;

namespace ETSimpleKit.SoundSystem
{
    [CreateAssetMenu(fileName = "SND_NewAudioClipData", menuName = "Night Sweeper/Audio/Audio Clip Data")]
    public class AudioClipData : ScriptableObject
    {
        [Header("Audio")]
        [SerializeField] private AudioClip _clip;
        [SerializeField] private AudioClip[] _variations = Array.Empty<AudioClip>();

        [Header("Playback Defaults")]
        [SerializeField] [Range(0f, 1f)] private float _volume = 1f;
        [SerializeField] [Range(0.1f, 3f)] private float _pitchMin = 1f;
        [SerializeField] [Range(0.1f, 3f)] private float _pitchMax = 1f;
        [SerializeField] private bool _loop;
        [SerializeField] private bool _allowOverlap = true;

        [Header("3D Spatial")]
        [SerializeField] [Range(0f, 1f)] private float _spatialBlend = 1f;
        [SerializeField] private float _minDistance = 2f;
        [SerializeField] private float _maxDistance = 25f;

        public AudioClip Clip => _clip;
        public AudioClip[] Variations => _variations;
        public float Volume => _volume;
        public float PitchMin => _pitchMin;
        public float PitchMax => _pitchMax;
        public bool Loop => _loop;
        public bool AllowOverlap => _allowOverlap;
        public float SpatialBlend => _spatialBlend;
        public float MinDistance => _minDistance;
        public float MaxDistance => _maxDistance;

        public AudioClip PickClip()
        {
            if (_variations.Length > 0)
            {
                return _variations[UnityEngine.Random.Range(0, _variations.Length)];
            }

            return _clip;
        }

        public float PickPitch(float pitchOverride)
        {
            if (!Mathf.Approximately(pitchOverride, 1f))
            {
                return pitchOverride;
            }

            return Mathf.Approximately(_pitchMin, _pitchMax)
                ? _pitchMin
                : UnityEngine.Random.Range(_pitchMin, _pitchMax);
        }
    }
}
