using System.Collections;
using UnityEngine;

namespace Ghostline
{
    [RequireComponent(typeof(Rigidbody))]
    public class GhostProjectile : MonoBehaviour
    {
        [SerializeField] private float projectileSpeed = 18f;
        [SerializeField] private float damageAmount = 20f;
        [SerializeField] private float lifeTimeSeconds = 4f;

        private Rigidbody projectileRigidbody;
        private Coroutine lifetimeRoutine;
        
        private void Awake() => projectileRigidbody = GetComponent<Rigidbody>();
        private void FixedUpdate() => projectileRigidbody.linearVelocity = GhostEntityController.AnyPaused ? Vector3.zero : transform.forward * projectileSpeed;

        private void OnEnable()
        {
            projectileRigidbody.linearVelocity = transform.forward * projectileSpeed;
            lifetimeRoutine = StartCoroutine(ExpiredAfterTimeRoutine());
        } 

        private void OnDisable()
        {
            if (lifetimeRoutine != null) StopCoroutine(lifetimeRoutine);
            projectileRigidbody.linearVelocity = Vector3.zero;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<GhostEntityController>() != null) return;
            if (other.TryGetComponent(out IDamageReceiver receiver)) receiver.ReceiveDamage(damageAmount);
            ReturnToPool();
        }

        private IEnumerator ExpiredAfterTimeRoutine()
        {
            yield return new WaitForSeconds(lifeTimeSeconds);
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (ProjectilePoolManager.Instance != null) ProjectilePoolManager.Instance.ReturnProjectile(gameObject);
            else gameObject.SetActive(false);
        }
    }
}