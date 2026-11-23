using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace GenialStudios.Gameplay.Combat
{
    public class ProjectilePoolSpawner : MonoBehaviour
    {
        public const int DefaultPoolCapacity = 32;
        public const int MaxPoolSize = 128;

        [SerializeField] PooledProjectile _projectilePrefab;
        [SerializeField] TMP_Text _ammoCounterText;

        readonly StringBuilder _stringBuilder = new StringBuilder(32);
        IObjectPool<PooledProjectile> _projectilePool;

        void Awake()
        {
            _projectilePool = new ObjectPool<PooledProjectile>(
                createFunc: CreateProjectile,
                actionOnGet: OnProjectileRetrieved,
                actionOnRelease: OnProjectileReleased,
                actionOnDestroy: OnProjectileDestroyed,
                collectionCheck: false,
                defaultCapacity: DefaultPoolCapacity,
                maxSize: MaxPoolSize
            );
        }

        public PooledProjectile SpawnProjectile(Vector3 position, Quaternion rotation)
        {
            PooledProjectile projectile = _projectilePool.Get();
            projectile.transform.SetPositionAndRotation(position, rotation);
            return projectile;
        }

        public void UpdateAmmoDisplay(int currentAmmo, int maxAmmo)
        {
            _stringBuilder.Clear().Append("Ammo: ").Append(currentAmmo).Append('/').Append(maxAmmo);
            _ammoCounterText.SetText(_stringBuilder);
        }

        PooledProjectile CreateProjectile()
        {
            PooledProjectile instance = Instantiate(_projectilePrefab);
            instance.SetPool(_projectilePool);
            return instance;
        }

        void OnProjectileRetrieved(PooledProjectile projectile) => projectile.gameObject.SetActive(true);

        void OnProjectileReleased(PooledProjectile projectile) => projectile.gameObject.SetActive(false);

        void OnProjectileDestroyed(PooledProjectile projectile) => Destroy(projectile.gameObject);
    }

    public class PooledProjectile : MonoBehaviour
    {
        IObjectPool<PooledProjectile> _pool;

        public void SetPool(IObjectPool<PooledProjectile> pool) => _pool = pool;

        void OnCollisionEnter(Collision collision) => _pool.Release(this);
    }
}

