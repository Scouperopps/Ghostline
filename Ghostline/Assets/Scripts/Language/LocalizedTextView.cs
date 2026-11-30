using TMPro;
using UnityEngine;

namespace Ghostline
{
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedTextView : MonoBehaviour
    {
        [SerializeField] private string localizationKey;

        private TMP_Text targetText;

        private void Awake() => targetText = GetComponent<TMP_Text>();

        private void OnEnable ()
        {
            if (LocalizationManager.Instance != null) LocalizationManager.Instance.LanguageChanged += RefreshText;
            RefreshText();
        }

        private void OnDisable()
        {
            if (LocalizationManager.Instance != null) LocalizationManager.Instance.LanguageChanged -= RefreshText;
        }

        private void RefreshText()
        {
            if (targetText == null || LocalizationManager.Instance == null) return;
            targetText.text = LocalizationManager.Instance.TranslateKey(localizationKey);
        }

    }
}