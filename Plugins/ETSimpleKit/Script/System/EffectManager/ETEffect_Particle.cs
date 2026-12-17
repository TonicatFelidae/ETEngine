using UnityEngine;

namespace ETSimpleKit.EffectSystem
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ETEffect_Particle : ETEffect
    {
        [SerializeField] private ParticleSystem _particleSystem;
        [SerializeField] [Min(1)] private int _emitCountMin = 3;
        [SerializeField] [Min(1)] private int _emitCountMax = 6;

        private bool _playing;

        private void Awake()
        {
            _particleSystem = GetComponent<ParticleSystem>();
        }

        public override void Init(string textData = "")
        {
            _particleSystem = GetComponent<ParticleSystem>();
            _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _particleSystem.Play(true);
            if (!_particleSystem.emission.enabled)
            {
                _particleSystem.Emit(Random.Range(_emitCountMin, _emitCountMax + 1));
            }

            _playing = true;
        }

        private void Update()
        {
            if (!_playing)
            {
                return;
            }

            if (!_particleSystem.IsAlive(true))
            {
                _playing = false;
                gameObject.SetActive(false);
            }
        }
    }
}
