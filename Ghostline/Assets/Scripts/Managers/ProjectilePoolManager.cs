using System.Collections.Generic;
using UnityEngine;

namespace Ghostline
{
    public class ProjectilePoolManager : MonoBehaviour
    {
        public static ProjectilePoolManager Instance {get; private set;}

        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private int initialPoolSize = 15;

        private readonly Queue<GameObject> availableProjectiles = new Queue<GameObject>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            InitializePool();
        }

        public GameObject BorrowProjectile(Vector3 position, Quaternion rotation)
        {
            GameObject instance = availableProjectiles.Count > 0 ? availableProjectiles.Dequeue()
                : CreateProjectileInstance();
            instance.transform.SetPositionAndRotation(position, rotation);
            instance.SetActive(true);
            return instance;
        }

        public void ReturnProjectile(GameObject projectileObject)
        {
            if (projectileObject == null) return;
            projectileObject.SetActive(false);
            projectileObject.transform.SetParent(transform);
            availableProjectiles.Enqueue(projectileObject);
        }

        private void InitializePool()
        {
            for (int i = 0; i < initialPoolSize; i++)
            {
                GameObject instance = CreateProjectileInstance();
                availableProjectiles.Enqueue(instance);
            }
        }

        private GameObject CreateProjectileInstance()
        {
            GameObject instance = Instantiate(projectilePrefab, transform);
            instance.SetActive(false);
            return instance;
        }
    }
}