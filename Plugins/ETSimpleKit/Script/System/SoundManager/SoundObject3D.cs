using System;
using System.Collections;
using UnityEngine;

namespace ETSimpleKit.SoundSystem
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundObject3D : MonoBehaviour
    {
        private SoundGeneral _soundGeneral;
        private AudioSource _audioSource;
        private float _baseVolume = 1f;
        private float _volumeScale = 1f;
        private float _volumn;
        private float _pitch = 1f;
        private bool _returning;

        public int SessionToken { get; private set; }
        public event Action OnReturnedToPool = delegate { };

        public AudioSource audioSource
        {
            get
            {
                if (_audioSource == null) _audioSource = GetComponent<AudioSource>();
                return _audioSource;
            }
        }

        public float Volumn
        {
            get => _volumn;
            set
            {
                _volumn = value;
                audioSource.volume = _volumn;
            }
        }

        public float Pitch
        {
            get => _pitch;
            set
            {
                _pitch = value;
                audioSource.pitch = _pitch;
            }
        }

        public void Init(SoundGeneral soundGeneral)
        {
            _soundGeneral = soundGeneral;
        }

        public int BeginSession(SoundGeneral soundGeneral)
        {
            _soundGeneral = soundGeneral;
            _returning = false;
            _baseVolume = 1f;
            _volumeScale = 1f;
            OnReturnedToPool = delegate { };
            StopAllCoroutines();
            audioSource.Stop();
            audioSource.loop = false;
            SessionToken++;
            return SessionToken;
        }

        public void SetVolumeScale(float volumeScale)
        {
            _volumeScale = Mathf.Clamp01(volumeScale);
            Volumn = _baseVolume * _volumeScale;
        }

        public void SetPitch(float pitch)
        {
            Pitch = pitch;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void Play(Vector3 position, AudioClip audioClip, float volumn, float pitch, bool allowOverlap = false, bool loop = false)
        {
            transform.position = position;
            _baseVolume = volumn;
            Pitch = pitch;
            Volumn = _baseVolume * _volumeScale;
            audioSource.loop = loop;

            if (allowOverlap && !loop)
            {
                audioSource.PlayOneShot(audioClip, 1f);
            }
            else
            {
                audioSource.clip = audioClip;
                audioSource.Play();
            }

            if (!loop)
            {
                StartCoroutine(DisableObjectAfterAudioClip(audioClip.length));
            }
        }

        public void Play(Vector3 position, AudioClip audioClip, float volumn, float pitch, float spatialBlend, float minDistance, float maxDistance, bool allowOverlap = false, bool loop = false)
        {
            audioSource.spatialBlend = spatialBlend;
            audioSource.minDistance = minDistance;
            audioSource.maxDistance = maxDistance;
            Play(position, audioClip, volumn, pitch, allowOverlap, loop);
        }

        public void Stop()
        {
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (_returning)
            {
                return;
            }

            _returning = true;
            StopAllCoroutines();
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = null;
            SessionToken++;

            Action callback = OnReturnedToPool;
            OnReturnedToPool = delegate { };
            callback();

            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            if (_returning)
            {
                return;
            }

            _returning = true;
            StopAllCoroutines();
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = null;
            SessionToken++;

            Action callback = OnReturnedToPool;
            OnReturnedToPool = delegate { };
            callback();
        }

        private IEnumerator DisableObjectAfterAudioClip(float clipLength)
        {
            yield return new WaitForSeconds(clipLength + 0.1f);
            ReturnToPool();
        }
    }
}
