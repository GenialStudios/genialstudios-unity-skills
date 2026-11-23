using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace GenialStudios.Core.Assets
{
    public class EnemyAssetLoader : MonoBehaviour
    {
        [SerializeField] string _enemyAddressKey = "Enemy_Standard";

        AsyncOperationHandle<GameObject> _assetHandle;

        public async Awaitable<GameObject> LoadEnemyPrefabAsync()
        {
            _assetHandle = Addressables.LoadAssetAsync<GameObject>(_enemyAddressKey);
            await _assetHandle.Task;

            return _assetHandle.Status == AsyncOperationStatus.Succeeded ? _assetHandle.Result : null;
        }

        void OnDestroy()
        {
            if (_assetHandle.IsValid()) Addressables.Release(_assetHandle);
        }
    }
}

