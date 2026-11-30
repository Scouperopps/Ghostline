using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ghostline
{
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "Gameplay";
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private PlayerController playerController;
        [SerializeField] private GhostEntityController[] ghostControllers;
        [SerializeField] private SectorProgressionController sectorProgression;
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private Slider loadingBar;
        [SerializeField] private float minLoadSeconds;

        public event Action<bool> PauseStateChanged;
        public event Action GameOverTriggered;
        public event Action VictoryTriggered;

        private bool isPaused;
        private bool isGameEnded;

        private void OnEnable()
        {
            if (playerController != null)
            {
                playerController.PauseRequested += TogglePauseState;
                playerController.PlayerDefeated += TriggerGameOver;
            }
            if (sectorProgression != null) sectorProgression.SectorCleared += TriggerVictory;
        }

        private void OnDisable()
        {
            if(playerController != null)
            {
                playerController.PauseRequested -= TogglePauseState;
                playerController.PlayerDefeated -= TriggerGameOver;
            }
            if (sectorProgression != null) sectorProgression.SectorCleared -= TriggerVictory;
        }

        public void StartNewGame() => StartCoroutine(LoadSceneRoutine(gameplaySceneName));

        public void ReturnToMainMenu()
        {
            isPaused = false;
            Time.timeScale = 1f;
            StartCoroutine(LoadSceneRoutine(mainMenuSceneName));
        }

        public void RetryCurrentLevel()
        {
            isPaused = false;
            isGameEnded = false;
            Time.timeScale = 1f;
            Scene currentScene = SceneManager.GetActiveScene();
            StartCoroutine(LoadSceneRoutine(currentScene.name));
        }

        public void QuitGameApplication() => Application.Quit();

        public void TogglePauseState()
        {
            Debug.Log("TogglePauseState llamado | isGameEnded: " + isGameEnded);
            if(isGameEnded) return;
            SetPauseState(!isPaused);
        }

        public void SetPauseState(bool paused)
        {
            Debug.Log("2. SetPauseState: " + paused);
            if (isGameEnded) return;
            isPaused = paused;
            Time.timeScale = 1f;
            ApplyPauseToGameplay(isPaused);
            PauseStateChanged?.Invoke(isPaused);
        }

        private void ApplyPauseToGameplay(bool paused)
        {
            if (playerController != null) playerController.SetPausedState(paused);
            if (ghostControllers == null) return;
            for (int i = 0; i < ghostControllers.Length; i++)
            {
                if (ghostControllers[i] != null) ghostControllers[i].SetPausedState(paused);
            }
        }

        private void TriggerGameOver()
        {
            if (isGameEnded) return;
            isGameEnded = true;
            isPaused = false;
            ApplyPauseToGameplay(true);
            GameOverTriggered?.Invoke();
        }

        private void TriggerVictory()
        {
            if (isGameEnded) return;
            isGameEnded = true;
            isPaused = false;
            ApplyPauseToGameplay(true);
            VictoryTriggered?.Invoke();
        }

        private IEnumerator LoadSceneRoutine(string targetScene)
        {
            if (loadingPanel != null) loadingPanel.SetActive(true);
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(targetScene);
            if (loadOperation == null) yield break;
            loadOperation.allowSceneActivation = false;
            float elapsed = 0f;
            while (loadOperation.progress < 0.9f)
            {
                elapsed += Time.unscaledDeltaTime;
                if (loadingBar != null) loadingBar.value = Mathf.Clamp01(Mathf.Min(loadOperation.progress / 0.9f, elapsed/ minLoadSeconds));
                yield return null;
            }
            loadOperation.allowSceneActivation = true;
        }
    }
}