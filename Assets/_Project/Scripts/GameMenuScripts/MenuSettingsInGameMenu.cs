using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.GameMenuScripts
{

    // скрипт отвечающий за меню игровых настроек(окон)
    public class MenuSettingsInGameMenu : MonoBehaviour
    {
        [SerializeField] GameObject panelDisplayMenu;
        [SerializeField] GameObject panelGraphicsMenu;
        [SerializeField] GameObject panelAudioMenu;
        [SerializeField] GameObject panelKeybindsMenu;

        [SerializeField] Button displayBtn;
        [SerializeField] Button graphicsBtn;
        [SerializeField] Button audioBtn;
        [SerializeField] Button contolsBtn;

        private void Awake()
        {
            displayBtn.onClick.AddListener(() => { DisplayMenuClick(); });

            graphicsBtn.onClick.AddListener(() => { GraphicsMenuClick(); });

            audioBtn.onClick.AddListener(() => { AudioMenuClick(); });

            contolsBtn.onClick.AddListener(() => { KeybindsMenuClick(); });
        }

#region MENU_BUTTONS_CLICK
        void DisplayMenuClick()
        {
            panelDisplayMenu.SetActive(true);
            HideButtonsExceptDisplay();
        }

        void GraphicsMenuClick()
        {
            panelGraphicsMenu.SetActive(true);
            HideButtonsExceptGraphics();
        }

        void AudioMenuClick()
        {
            panelAudioMenu.SetActive(true);
            HideButtonsExceptAudio();
        }

        void KeybindsMenuClick()
        {
            panelKeybindsMenu.SetActive(true);
            HideButtonsExceptKeybinds();
        }
#endregion

#region HIDE_BUTTONS
        void HideButtonsExceptDisplay()
        {
            panelGraphicsMenu.SetActive(false);
            panelAudioMenu.SetActive(false);
            panelKeybindsMenu.SetActive(false);
        }

        void HideButtonsExceptGraphics()
        {
            panelDisplayMenu.SetActive(false);
            panelAudioMenu.SetActive(false);
            panelKeybindsMenu.SetActive(false);
        }

        void HideButtonsExceptAudio()
        {
            panelDisplayMenu.SetActive(false);
            panelGraphicsMenu.SetActive(false);
            panelKeybindsMenu.SetActive(false);
        }

        void HideButtonsExceptKeybinds()
        {
            panelDisplayMenu.SetActive(false);
            panelGraphicsMenu.SetActive(false);
            panelAudioMenu.SetActive(false);
        }
#endregion
    }
}