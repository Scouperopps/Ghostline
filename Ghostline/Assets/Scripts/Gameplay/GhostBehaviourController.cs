using System;
using System.Collections;
using UnityEngine;
namespace Ghostline
{
    public enum GhostBehaviourState { Stalk, Combat }
    [RequireComponent(typeof(Rigidbody))]
    public class GhostEntityController : MonoBehaviour, IDamageReceiver
    {
        [SerializeField] private Transform targetPlayer;
        [SerializeField] private Renderer ghostRenderer;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float maxHealth = 120f;
        [SerializeField] private float stalkSpeed = 3.5f;
        [SerializeField] private float combatSpeed = 6f;
        [SerializeField] private float stopDistance = 3f;
        [SerializeField] private float provokeDistance = 2f;
        [SerializeField] private float contactDamage = 15f;
        [SerializeField] private float combatBurstDuration = 20f;
        [SerializeField] private float revealAfterShotDuration = 2.5f;
        [SerializeField] private float debrisPushForce = 12f;
        public static bool AnyPaused { get; private set; }
        public event Action<GhostEntityController> GhostBanished;
        private Rigidbody ghostRigidbody;
        private GhostBehaviourState currentState;
        private float currentHealth;
        private bool isPaused;
        private void Awake()
        {
            ghostRigidbody = GetComponent<Rigidbody>();
            ghostRigidbody.useGravity = false; ghostRigidbody.isKinematic = false;
            ghostRigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            ghostRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            foreach (Collider ghostCollider in GetComponents<Collider>()) ghostCollider.isTrigger = true;
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null) targetPlayer = player.transform;
            currentHealth = maxHealth;
            AnyPaused = false;
            SetVisibility(false);
        }
        private void OnEnable() => StartCoroutine(RunBehaviourLoopRoutine());
        private void FixedUpdate()
        {
            if (isPaused || targetPlayer == null) return;
            Vector3 toTarget = targetPlayer.position - transform.position;
            float heightError = toTarget.y;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.01f) return;
            bool combat = currentState == GhostBehaviourState.Combat;
            if (!combat && toTarget.magnitude < provokeDistance) { SwitchState(GhostBehaviourState.Combat); combat = true; }
            bool charging = combat && Mathf.Repeat(Time.time, 4f) < 0.8f;
            float speed = charging ? combatSpeed * 2.5f : (combat ? combatSpeed : stalkSpeed);
            if (toTarget.magnitude <= stopDistance && !charging) speed = 0f;
            Vector3 direction = toTarget.normalized;
            ghostRigidbody.MoveRotation(Quaternion.LookRotation(direction));
            float climb = Mathf.Clamp(heightError * 3f, -4f, 4f);
            ghostRigidbody.linearVelocity = new Vector3(direction.x * speed, climb, direction.z * speed);
        }
        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null) { if (currentState == GhostBehaviourState.Combat) player.ReceiveDamage(contactDamage); return; }
            Rigidbody body = other.attachedRigidbody;
            if (body == null || body.GetComponent<GhostProjectile>() != null) return;
            Vector3 push = (other.transform.position - transform.position).normalized + Vector3.up * 0.25f;
            body.AddForce(push * debrisPushForce, ForceMode.Impulse);
        }
        public void SetPausedState(bool paused)
        {
            isPaused = AnyPaused = paused;
            if (paused && ghostRigidbody != null) ghostRigidbody.linearVelocity = Vector3.zero;
        }
        public void ReceiveDamage(float damageAmount)
        {
            if (currentHealth <= 0f || isPaused) return;
            currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
            if (currentHealth <= 0f) { GhostBanished?.Invoke(this); gameObject.SetActive(false); return; }
            if (currentState == GhostBehaviourState.Stalk) SwitchState(GhostBehaviourState.Combat);
        }
        private void SwitchState(GhostBehaviourState nextState) { currentState = nextState; SetVisibility(nextState == GhostBehaviourState.Combat); }
        private void SetVisibility(bool visible) { if (ghostRenderer != null) ghostRenderer.enabled = visible; }
        private IEnumerator RunBehaviourLoopRoutine()
        {
            float combatElapsed = 0f;
            while (currentHealth > 0f)
            {
                bool combat = currentState == GhostBehaviourState.Combat;
                float waitTime = combat ? 1.5f : 3.5f;
                yield return new WaitForSeconds(waitTime);
                yield return new WaitWhile(() => isPaused);
                FireProjectileAndReveal();
                if (!combat) { combatElapsed = 0f; continue; }
                combatElapsed += waitTime;
                if (combatElapsed >= combatBurstDuration) SwitchState(GhostBehaviourState.Stalk);
            }
        }
        private void FireProjectileAndReveal()
        {
            if (projectilePrefab == null || firePoint == null) return;
            Quaternion aim = targetPlayer != null ? Quaternion.LookRotation(targetPlayer.position - firePoint.position) : firePoint.rotation;
            if (ProjectilePoolManager.Instance != null) ProjectilePoolManager.Instance.BorrowProjectile(firePoint.position, aim);
            else Instantiate(projectilePrefab, firePoint.position, aim);
            StartCoroutine(TemporaryRevealRoutine());
        }
        private IEnumerator TemporaryRevealRoutine()
        {
            SetVisibility(true);
            yield return new WaitForSeconds(revealAfterShotDuration);
            if (currentState == GhostBehaviourState.Stalk) SetVisibility(false);
        }
    }
}