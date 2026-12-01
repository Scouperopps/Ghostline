using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ghostline
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour, IDamageReceiver
    {
        [SerializeField] private float moveSpeed = 7f;
        [SerializeField] private float dashImpulse = 16f;
        [SerializeField] private float dashDuration = 0.18f;
        [SerializeField] private float guardDuration = 0.55f;
        [SerializeField] private float beamRange = 35f;
        [SerializeField] private float beamDamage = 40f;
        [SerializeField] private float beamCooldown = 0.9f;
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private Transform aimOrigin;
        [SerializeField] private LineRenderer beamRenderer;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float lookSensitivity = 140f;
        [SerializeField] private float minPitchAngle = -65f;
        [SerializeField] private float maxPitchAngle = 75f;
        [SerializeField] private AudioSettingsController audioController;
        public event Action<float> HealthChanged;
        public event Action PauseRequested;
        public event Action PlayerDefeated;
        private Rigidbody playerRigidbody;
        private Vector2 moveInput;
        private float currentHealth;
        private float nextFireTime;
        private bool isDashing;
        private bool isGuarding;
        private bool isPaused;
        private Vector2 lookInput;
        private float currentPitch;
        private void Awake()
        {playerRigidbody = GetComponent<Rigidbody>();
            currentHealth = maxHealth;
            if (beamRenderer != null) beamRenderer.enabled = false;}

        private void FixedUpdate()
        {if (isPaused || isDashing) return;
            ApplyFreeLook(Time.fixedDeltaTime);
            Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
            Vector3 right = new Vector3(transform.right.x, 0f, transform.right.z).normalized;
            Vector3 targetVelocity = (forward * moveInput.y + right * moveInput.x) * moveSpeed;
            playerRigidbody.linearVelocity = new Vector3(targetVelocity.x, playerRigidbody.linearVelocity.y, targetVelocity.z);}

        public void SetPausedState(bool paused)
        {isPaused = paused;
            if(isPaused) playerRigidbody.linearVelocity = Vector3.zero;}
        public void OnMove(InputAction.CallbackContext context) => moveInput = context.ReadValue<Vector2>();
        public void OnLook(InputAction.CallbackContext context) => lookInput = context.ReadValue<Vector2>();
        public void OnDash(InputAction.CallbackContext context)
        {if (isPaused || !context.performed || isDashing) return;
            StartCoroutine(PerformDashRoutine());}
        public void OnGuard(InputAction.CallbackContext context)
        {if (isPaused || !context.performed || isGuarding) return;
            StartCoroutine(PerformGuardRoutine());}
        public void OnFire(InputAction.CallbackContext context)
        {if (isPaused || !context.performed || Time.time < nextFireTime) return;
            FireBeamWeapon();}
        public void OnPause(InputAction.CallbackContext context)
        {if (context.performed) PauseRequested?.Invoke();}
        public void ReceiveDamage(float damageAmount)
        {if (isPaused || isGuarding || currentHealth <= 0f) return;
            currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
            HealthChanged?.Invoke(currentHealth / maxHealth);
            if (currentHealth <= 0f) PlayerDefeated?.Invoke();}
        private void FireBeamWeapon()
        {nextFireTime = Time.time + beamCooldown;
            if (audioController != null) audioController.PlayBeamShotSound();
            Transform muzzle = aimOrigin != null ? aimOrigin : transform;
            Vector3 origin = muzzle.position;
            Vector3 direction = muzzle.forward;
            Vector3 endPoint = origin + direction * beamRange;
            if (Physics.Raycast(origin, direction, out RaycastHit hitInfo, beamRange))
            {endPoint = hitInfo.point;
            if (hitInfo.collider.TryGetComponent(out IDamageReceiver target)) target.ReceiveDamage(beamDamage);}
            StartCoroutine(RenderBeamRoutine(origin, endPoint));}
        private IEnumerator PerformDashRoutine()
        {isDashing = true;
            Vector3 dashDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;
            if (dashDirection.sqrMagnitude < 0.01f) dashDirection = transform.forward;
            playerRigidbody.AddForce(dashDirection * dashImpulse, ForceMode.VelocityChange);
            yield return new WaitForSeconds(dashDuration);
            isDashing = false;}
        private IEnumerator PerformGuardRoutine()
        {isGuarding = true;
            yield return new WaitForSeconds(guardDuration);
            isGuarding = false;}
        private IEnumerator RenderBeamRoutine(Vector3 startPoint, Vector3 endPoint)
        {if (beamRenderer == null) yield break;
            beamRenderer.SetPosition(0, startPoint);
            beamRenderer.SetPosition(1, endPoint);
            beamRenderer.enabled = true;
            yield return new WaitForSeconds(0.12f);
            beamRenderer.enabled = false;}
        private void ApplyFreeLook(float deltaTime)
        {if (lookInput.sqrMagnitude < 0.0001f) return;
            float yawDelta = lookInput.x * lookSensitivity * deltaTime;
            playerRigidbody.MoveRotation(playerRigidbody.rotation * Quaternion.Euler(0f, yawDelta, 0f));
            if (cameraTransform == null) return;
            currentPitch = Mathf.Clamp(currentPitch - lookInput.y * lookSensitivity * deltaTime, minPitchAngle, maxPitchAngle);
            cameraTransform.localRotation = Quaternion.Euler(currentPitch, 0f, 0f);}
    }
}