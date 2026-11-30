using System;
using System.Collections;
using UnityEngine;

namespace Ghostline
{
    public enum GhostBehaviourState
    {Stalk, Combat}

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
        [SerializeField] private float chargeForce = 18f;
        [SerializeField] private float combatBurstDuration = 20f;
        [SerializeField] private float revealAfterShotDuration = 2.5f;
        [SerializeField] private float debrisPushForce = 12f;

        public event Action<GhostEntityController> GhostBanished;
        public event Action<GhostBehaviourState> StateChanged;

        private Rigidbody ghostRigidbody;
        private GhostBehaviourState currentState;
        private float currentHealth;
        private bool isPaused;
        private bool isRevealed;

        private void Awake()
        {ghostRigidbody = GetComponent<Rigidbody>();
            currentHealth = maxHealth;
            SetVisibility(false);
            StartCoroutine(RunBehaviourLoopRoutine());}

        private void FixedUpdate()
        {if (isPaused || targetPlayer == null) return;
            Vector3 direction = (targetPlayer.position - transform.position).normalized;
            float speed = currentState == GhostBehaviourState.Combat ? combatSpeed : stalkSpeed;
            ghostRigidbody.linearVelocity = new Vector3(direction.x * speed, ghostRigidbody.linearVelocity.y, direction.z * speed);
            if (direction.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(direction);}

        private void OnTriggerEnter(Collider other)
        {
            if (other.attachedRigidbody != null && !other.CompareTag("Player"))
            {
                Vector3 pushDirection = (other.transform.position - transform.position).normalized + Vector3.up * 0.25f;
                other.attachedRigidbody.AddForce(pushDirection * debrisPushForce, ForceMode.Impulse);
            }
        }

        public void SetPausedState(bool paused)
        {isPaused = paused;
            if (isPaused) ghostRigidbody.linearVelocity = Vector3.zero;}

        public void ReceiveDamage(float damageAmount)
        {if (!isRevealed && currentState == GhostBehaviourState.Stalk) return;
            currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
            if (currentState == GhostBehaviourState.Stalk) SwitchState(GhostBehaviourState.Combat);}

        private void SwitchState(GhostBehaviourState nextState)
        {currentState = nextState;
            SetVisibility(currentState == GhostBehaviourState.Combat);
            StateChanged?.Invoke(currentState);}

        private void SetVisibility(bool visible)
        {isRevealed = visible;
            if (ghostRenderer != null) ghostRenderer.enabled = visible;}

        private IEnumerator RunBehaviourLoopRoutine()
        {while (currentHealth > 0f)
            {yield return new WaitWhile(() => isPaused);
                if (currentState == GhostBehaviourState.Stalk)
                {yield return new WaitForSeconds(3.5f);
                    FireProjectileAndReveal();}
                else
                {float elapsedCombat = 0f;
                    while (elapsedCombat < combatBurstDuration && currentState == GhostBehaviourState.Combat)
                    {yield return new WaitWhile(() => isPaused);
                        FireProjectileAndReveal();
                        yield return new WaitForSeconds(1.2f);
                        ExecuteChargeImpulse();
                        yield return new WaitForSeconds(1.3f);
                        elapsedCombat += 2.5f;}
                    SwitchState(GhostBehaviourState.Stalk);}}}

        private void FireProjectileAndReveal()
        {if (projectilePrefab == null || firePoint == null) return;
            GameObject projectile = ProjectilePoolManager.Instance != null
                ? ProjectilePoolManager.Instance.BorrowProjectile(firePoint.position, firePoint.rotation) : Instantiate(projectilePrefab);
                projectile.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);
                StartCoroutine(TemporaryRevealRoutine());}

        private void ExecuteChargeImpulse()
        {if (targetPlayer == null) return;
            Vector3 direction = (targetPlayer.position - transform.position).normalized;
            ghostRigidbody.AddForce(direction * chargeForce, ForceMode.Impulse);}

        private IEnumerator TemporaryRevealRoutine()
        {SetVisibility(true);
            yield return new WaitForSeconds(revealAfterShotDuration);
            if (currentState == GhostBehaviourState.Stalk) SetVisibility(false);}
    }

}