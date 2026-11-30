using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ghostline
{
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "Gameplay";
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private PlayerController playerController;
        [SerializeField] private GhostEntityController[] ghostControllers;
        [SerializeField] private SectorProgressionController sectorProgression;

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
            if(isGameEnded) return;
            SetPauseState(!isPaused);
        }

        public void SetPauseState(bool paused)
        {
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
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(targetScene);
            while (loadOperation != null && !loadOperation.isDone) yield return null;
        }
    }
}