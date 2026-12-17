using ET;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ETSimpleKit.EffectSystem
{
    public class EffectGeneral : Singleton<EffectGeneral>
    {
        [SerializeField] private GameObject _effectBox;
        private ETPoolManager _eTPoolManager = new();
        private readonly Dictionary<string, EffectData> _cachedEffectData = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, AsyncOperationHandle<EffectData>> _loadedEffectHandles = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, AsyncOperationHandle<IList<EffectData>>> _loadedLabelHandles = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<string>> _labelKeys = new(StringComparer.OrdinalIgnoreCase);
        private bool _isDestroyed;

        private void OnDestroy()
        {
            _isDestroyed = true;
            ReleaseAllAddressables();
        }
        public GameObject EffectBox
        {
            get
            {
                if (_effectBox == null)
                {
                    _effectBox = new GameObject();
                    _effectBox.name = "EffectBox";
                }
                return _effectBox;
            }
        }
        #region Single Effect
        [Header("Single Effects")]
        public List<GameObject> effects;
        public void ShowEffect0(Transform transform) => ShowEffect(0, transform);
        public void ShowEffect1(Transform transform) => ShowEffect(1, transform);
        public void ShowEffect2(Transform transform) => ShowEffect(2, transform);
        public void ShowEffect3(Transform transform) => ShowEffect(3, transform);
        public void ShowEffect4(Transform transform) => ShowEffect(4, transform);
        public void ShowEffect5(Transform transform) => ShowEffect(5, transform);
        public void ShowEffect(int ID, Transform transform) => ShowEffect(ID, transform.position);
        /// <summary>
        /// Normal GO effect
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="position"></param>
        public void ShowEffect(int ID, Vector3 position)
        {
            try
            {
                ETEffect go = _eTPoolManager.GetObjectFromPool<ETEffect>(ID.ToString(), EffectBox.transform, effects[ID]);
                go.transform.position = position;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                Debug.LogError("ShowEffect effectsCount :" + effects.Count);
                Debug.LogError("ShowEffect ID :" + ID);
                Debug.LogError("ShowEffect position :" + position);
            }
        }
        #endregion
        #region Buildin Effect
        [Header("Buildin Partial Effects")]
        public List<ParticleSystem> buildinParticleEffects;
        public void StopAllBPE(bool isForceDisableAll = false)
        {
            foreach (var item in buildinParticleEffects)
            {
                item.Stop();
                if (isForceDisableAll) item.gameObject.SetActive(false);
            }
        }
        public void ShowBPE(int index, BPEShowType showType = BPEShowType.Single)
        {
            switch (showType)
            {
                case BPEShowType.Single:
                    StopAllBPE();
                    break;
                case BPEShowType.SingleForceDisableAll:
                    StopAllBPE(true);
                    break;
                case BPEShowType.Additional:
                    break;
                default:
                    break;
            }
            buildinParticleEffects[index].gameObject.SetActive(true);
            buildinParticleEffects[index].Play();
        }
        public ParticleSystem GetBPE(int index)
        {
            return buildinParticleEffects[index];
        }
        #endregion
        #region String Effect
        /// <summary>
        /// ShowEffect Popup With String Data
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="position"></param>
        /// <param name="text"></param>
        public void ShowEffect(int ID, Vector3 position, string textData)
        {
            try
            {
                ETEffect go = _eTPoolManager.GetObjectFromPool<ETEffect>(ID.ToString(), EffectBox.transform, effects[ID]);
                go.Init(textData);
                go.transform.position = position;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                Debug.LogError("ShowEffect effectsCount :" + effects.Count);
                Debug.LogError("ShowEffect ID :" + ID);
                Debug.LogError("ShowEffect position :" + position);
            }
        }
        #endregion
        #region Addressable EffectData
        public void ShowEffect(GameObject prefab, Vector3 position, float scaleMultiplier = 1f)
        {
            ETEffect go = _eTPoolManager.GetObjectFromPool<ETEffect>(prefab.name, EffectBox.transform, prefab);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * scaleMultiplier;
            go.Init();
        }

        public void ShowEffect(string addressId, Transform target) => ShowEffect(addressId, target.position);
        public void ShowEffect(string addressId, Vector3 position)
        {
            LoadEffectData(addressId, data =>
            {
                ETEffect go = _eTPoolManager.GetObjectFromPool<ETEffect>(addressId, EffectBox.transform, data.EffectPrefab);
                go.transform.position = position;
                go.transform.localScale = Vector3.one * data.ScaleMultiplier;
                go.Init();
            });
        }

        public void ShowEffect(string addressId, Vector3 position, string textData)
        {
            LoadEffectData(addressId, data =>
            {
                ETEffect go = _eTPoolManager.GetObjectFromPool<ETEffect>(addressId, EffectBox.transform, data.EffectPrefab);
                go.transform.position = position;
                go.transform.localScale = Vector3.one * data.ScaleMultiplier;
                go.Init(textData);
            });
        }

        public void PreloadLabel(string label) => PreloadLabel(label, delegate { });
        public void PreloadLabel(string label, Action onComplete)
        {
            if (_loadedLabelHandles.ContainsKey(label))
            {
                onComplete();
                return;
            }

            List<string> keys = new();
            _labelKeys[label] = keys;

            AsyncOperationHandle<IList<EffectData>> handle = Addressables.LoadAssetsAsync<EffectData>(
                label,
                data =>
                {
                    _cachedEffectData[data.name] = data;
                    keys.Add(data.name);
                });

            _loadedLabelHandles[label] = handle;
            handle.Completed += _ => onComplete();
        }

        public void ReleaseLabel(string label)
        {
            if (!_loadedLabelHandles.TryGetValue(label, out AsyncOperationHandle<IList<EffectData>> handle))
            {
                return;
            }

            if (_labelKeys.TryGetValue(label, out List<string> keys))
            {
                for (int i = 0; i < keys.Count; i++)
                {
                    _cachedEffectData.Remove(keys[i]);
                }

                _labelKeys.Remove(label);
            }

            _loadedLabelHandles.Remove(label);
            Addressables.Release(handle);
        }

        public void ReleaseAddress(string addressId)
        {
            _cachedEffectData.Remove(addressId);
            if (_loadedEffectHandles.TryGetValue(addressId, out AsyncOperationHandle<EffectData> handle))
            {
                _loadedEffectHandles.Remove(addressId);
                Addressables.Release(handle);
            }
        }

        public void ReleaseAllAddressables()
        {
            foreach (var pair in _loadedEffectHandles)
            {
                Addressables.Release(pair.Value);
            }
            _loadedEffectHandles.Clear();

            foreach (var pair in _loadedLabelHandles)
            {
                Addressables.Release(pair.Value);
            }
            _loadedLabelHandles.Clear();
            _labelKeys.Clear();
            _cachedEffectData.Clear();
        }

        private void LoadEffectData(string addressId, Action<EffectData> onReady)
        {
            if (_cachedEffectData.TryGetValue(addressId, out EffectData cached))
            {
                onReady(cached);
                return;
            }

            if (_loadedEffectHandles.TryGetValue(addressId, out AsyncOperationHandle<EffectData> existingHandle))
            {
                if (existingHandle.IsDone)
                {
                    if (existingHandle.Status != AsyncOperationStatus.Succeeded)
                    {
                        _loadedEffectHandles.Remove(addressId);
                        return;
                    }

                    _cachedEffectData[addressId] = existingHandle.Result;
                    onReady(existingHandle.Result);
                }
                else
                {
                    existingHandle.Completed += op =>
                    {
                        if (_isDestroyed || op.Status != AsyncOperationStatus.Succeeded) return;
                        _cachedEffectData[addressId] = op.Result;
                        onReady(op.Result);
                    };
                }
                return;
            }

            AsyncOperationHandle<EffectData> handle = Addressables.LoadAssetAsync<EffectData>(addressId);
            if (handle.IsDone)
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _loadedEffectHandles[addressId] = handle;
                    _cachedEffectData[addressId] = handle.Result;
                    onReady(handle.Result);
                }
                return;
            }

            _loadedEffectHandles[addressId] = handle;
            handle.Completed += op =>
            {
                if (_isDestroyed || op.Status != AsyncOperationStatus.Succeeded)
                {
                    _loadedEffectHandles.Remove(addressId);
                    return;
                }

                _cachedEffectData[addressId] = op.Result;
                onReady(op.Result);
            };
        }
        #endregion

    }
    public enum BPEShowType
    {
        Single,
        SingleForceDisableAll,
        Additional,
    }

}
