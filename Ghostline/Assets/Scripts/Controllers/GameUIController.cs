using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private TMP_Text progressLabel;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Slider healthSlider;

        private void OnEnable()
        {
            SectorProgressionController foundSector = FindFirstObjectByType<SectorProgressionController>();
            if (playerController != null) playerController.HealthChanged += UpdateHealth;
            if (foundSector != null) sectorProgression = foundSector;
            if (flowController != null)
            {
                flowController.PauseStateChanged += HandlePauseStateChanged;
                flowController.GameOverTriggered += HandleGameOverTriggered;
                flowController.VictoryTriggered += HandleVictoryTriggered;
            }
            if (sectorProgression != null) sectorProgression.FragmentProgressUpdated += UpdateFragmentProgress;
            BlindSlider(musicSlider, "MusicVolume", audioController != null ? audioController.SetMusicVolume : null);
            BlindSlider(sfxSlider, "SfxVolume", audioController != null ? audioController.SetSfxVolume : null);
        }
        private void OnDisable()
        {
            if (playerController != null) playerController.HealthChanged -= UpdateHealth;
            if (flowController != null)
            {
                flowController.PauseStateChanged -= HandlePauseStateChanged;
                flowController.GameOverTriggered -= HandleGameOverTriggered;
                flowController.VictoryTriggered -= HandleVictoryTriggered;
            }
            if (sectorProgression != null) sectorProgression.FragmentProgressUpdated -= UpdateFragmentProgress;
            if (musicSlider != null) musicSlider.onValueChanged.RemoveAllListeners();
            if (sfxSlider != null) sfxSlider.onValueChanged.RemoveAllListeners();
        }

        private void BlindSlider(Slider slider, string prefsKey, UnityEngine.Events.UnityAction<float>callback)
        {
            if (slider == null) return;
            slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(prefsKey, 0.8f));
            if (callback != null) slider.onValueChanged.AddListener(callback);
        }

        public void OpenSettingsPanel() => SetPanelActive(settingsPanel, true);
        public void CloseSettingsPanel() => SetPanelActive(settingsPanel, false);
        public void OpenCreditsPanel() => SetPanelActive(creditsPanel, true);
        public void CloseCreditsPanel() => SetPanelActive(creditsPanel, false);
        public void SelectEnglishLanguage() => LocalizationManager.Instance.SetLanguage(0);
        public void SelectSpanishLanguage() => LocalizationManager.Instance.SetLanguage(1);
        public void HandlePauseStateChanged(bool isPaused) => SetPanelActive(pausePanel, isPaused);
        public void HandleGameOverTriggered() => SetPanelActive(gameOverPanel, true);
        public void HandleVictoryTriggered() => SetPanelActive(victoryPanel, true);
        private void UpdateFragmentProgress(int collected, int required)
        {
            if (progressLabel != null) progressLabel.text = collected + " / " + required;
        }
        private void UpdateHealth(float normalized)
        {
            if (healthSlider != null) healthSlider.value = normalized;
        }

        private void SetPanelActive(GameObject targetPanel, bool active)
        {
            bool isSubMenu = targetPanel == settingsPanel || targetPanel == creditsPanel;
            if (mainMenuPanel != null && isSubMenu) mainMenuPanel.SetActive(!active);
            if (hudPanel != null && (targetPanel == pausePanel || targetPanel == gameOverPanel || targetPanel == victoryPanel)) hudPanel.SetActive(!active);
            if (targetPanel == null) return;
            targetPanel.SetActive(active);
            if (active) SelectFirstButton(targetPanel);
            else if (isSubMenu) SelectFirstButton(mainMenuPanel);
        }

        private void SelectFirstButton(GameObject panel)
        {
            if (panel == null || EventSystem.current == null) return;
            Selectable first = panel.GetComponentInChildren<Selectable>();
            if (first != null) EventSystem.current.SetSelectedGameObject(first.gameObject);
        }
    }
}