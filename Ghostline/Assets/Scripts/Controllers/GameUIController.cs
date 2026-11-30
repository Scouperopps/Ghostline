using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ghostline
{
    public class GameUIController : MonoBehaviour
    {
        [SerializeField] private GameFlowController flowController;
        [SerializeField] private AudioSettingsController audioController;
        [SerializeField] private SectorProgressionController sectorProgression;
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text progressLabel;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        private void OnDisable()
        {
            if (flowController != null)
            {
                flowController.PauseStateChanged -= HandlePauseStateChanged;
                flowController.GameOverTriggered -= HandleGameOverTriggered;
                flowController.VictoryTriggered -= HandleVictoryTriggered;
            }
            if (sectorProgression != null) sectorProgression.FragmentProgressUpdated -= UpdateFragmentProgress;
            if (musicSlider != null && audioController != null) musicSlider.onValueChanged.RemoveListener(audioController.SetMusicVolume);
            if (sfxSlider != null && audioController != null) sfxSlider.onValueChanged.RemoveListener(audioController.SetSfxVolume);
        }

        public void OpenSettingsPanel() => SetPanelActive(settingsPanel, true);
        public void CloseSettingsPanel() => SetPanelActive(settingsPanel, false);
        public void OpenCreditsPanel() => SetPanelActive(creditsPanel, true);
        public void CloseCreditsPanel() => SetPanelActive(creditsPanel, false);
        public void SelectEnglishLanguage() => LocalizationManager.Instance.SetLanguage(0);
        public void SelectSpanishLanguage() => LocalizationManager.Instance.SetLanguage(1);
        public void HandlePauseStateChanged(bool isPaused) => SetPanelActive(pausePanel, isPaused);
        public void HandleGameOverTriggered() => SetPanelActive(gameOverPanel, true);
        public void HandleVictoryTriggered() => SetPanelActive(gameOverPanel, true);
        private void UpdateFragmentProgress(int collected, int required)
        {
            if (progressLabel != null) progressLabel.text = collected + " / " + required;
        }

        private void SetPanelActive(GameObject targetPanel, bool active)
        {
            if (mainMenuPanel != null && targetPanel == settingsPanel) mainMenuPanel.SetActive(!active);
            if (mainMenuPanel != null && targetPanel == creditsPanel) mainMenuPanel.SetActive(!active);
            if (hudPanel != null && targetPanel == pausePanel) hudPanel.SetActive(!active);
            if (targetPanel != null) targetPanel.SetActive(!active);
        }
    }
}