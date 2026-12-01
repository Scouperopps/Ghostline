using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ghostline
{
    public enum GameLanguage
    {
        English, Spanish
    }

    [DefaultExecutionOrder(-100)]
    public class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance {get; private set;}

        public event Action LanguageChanged;

        private const string LanguageKey = "SelectedGameLanguage";
        private readonly Dictionary<string, string> englishDictionary = new Dictionary<string, string>();
        private readonly Dictionary<string, string> spanishDictionary = new Dictionary<string, string>();
        private GameLanguage currentLanguage = GameLanguage.English;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            PopulateDictionaries();
            int savedValue = PlayerPrefs.GetInt(LanguageKey, (int)GameLanguage.English);
            currentLanguage = (GameLanguage)savedValue;
        }

        public void SetLanguage(int languageIndex)
        {
            currentLanguage = (GameLanguage)Mathf.Clamp(languageIndex, 0, 1);
            PlayerPrefs.SetInt(LanguageKey, (int)currentLanguage);
            LanguageChanged?.Invoke();
        }

        public string TranslateKey(string key)
        {
            Dictionary<string, string> activeMap = currentLanguage == GameLanguage.Spanish ? spanishDictionary : englishDictionary;
            return activeMap.TryGetValue(key, out string translated) ? translated : key;
        }

        private void PopulateDictionaries()
        {
            englishDictionary["START_GAME"] = "START GAME";
            englishDictionary["SETTINGS"] = "SETTINGS";
            englishDictionary["CREDITS"] = "CREDITS";
            englishDictionary["QUIT"] = "QUIT";
            englishDictionary["RESUME"] = "RESUME";
            englishDictionary["MAIN_MENU"] = "MAIN MENU";
            englishDictionary["RETRY"] = "RETRY";
            englishDictionary["GAME_OVER"] = "GAME OVER";
            englishDictionary["VICTORY"] = "VICTORY";
            englishDictionary["MUSIC_VOLUME"] = "MUSIC VOLUME";
            englishDictionary["SFX_VOLUME"] = "SFX VOLUME";
            englishDictionary["LANGUAGE"] = "LANGUAGE";
            englishDictionary["PAUSE"] = "PAUSED";
            englishDictionary["LOADING"] = "LOADING...";
            englishDictionary["BACK"] = "BACK";
            englishDictionary["CREDITS_TEXT"] = "Ghostline\nDeveloped by Diego\nUniversidad Amerike - 2027-A";
            englishDictionary["GAME_TITLE"] = "GHOSTLINE";

            spanishDictionary["START_GAME"] = "INICIAR JUEGO";
            spanishDictionary["SETTINGS"] = "CONFIGURACIÓN";
            spanishDictionary["CREDITS"] = "CRÉDITOS";
            spanishDictionary["QUIT"] = "SALIR";
            spanishDictionary["RESUME"] = "CONTINUAR";
            spanishDictionary["MAIN_MENU"] = "MENÚ PRINCIPAL";
            spanishDictionary["RETRY"] = "REINTENTAR";
            spanishDictionary["GAME_OVER"] = "JUEGO TERMINADO";
            spanishDictionary["VICTORY"] = "VICTORIA";
            spanishDictionary["MUSIC_VOLUME"] = "VOLUMEN DE MÚSICA";
            spanishDictionary["SFX_VOLUME"] = "VOLUMEN DE EFECTOS DE SONIDO";
            spanishDictionary["LANGUAGE"] = "IDIOMA";
            spanishDictionary["PAUSE"] = "PAUSA";
            spanishDictionary["LOADING"] = "CARGANDO...";
            spanishDictionary["BACK"] = "ATRÁS";
            spanishDictionary["CREDITS_TEXT"] = "Ghostline\nDesarrollado por Diego\nUniversidad Amerike - 2027-A";
            spanishDictionary["GAME_TITLE"] = "GHOSTLINE";

        }
    }
}