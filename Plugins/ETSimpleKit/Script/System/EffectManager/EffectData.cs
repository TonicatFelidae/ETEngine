using UnityEngine;

namespace ETSimpleKit.EffectSystem
{
    [CreateAssetMenu(fileName = "FX_NewEffectData", menuName = "Night Sweeper/Effect/Effect Data")]
    public class EffectData : ScriptableObject
    {
        [Header("Effect Prefab (Requires ETEffect)")]
        [SerializeField] private GameObject _pp_effectPrefab;
        [SerializeField] [Min(0.01f)] private float _scaleMultiplier = 1f;

        public GameObject EffectPrefab => _pp_effectPrefab;
        public float ScaleMultiplier => _scaleMultiplier;
    }
}
