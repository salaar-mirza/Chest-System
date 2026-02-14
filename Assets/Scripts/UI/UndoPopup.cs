using UnityEngine;
using UnityEngine.UI;
using ChestSystem.Main;
using ChestSystem.Audio;

namespace ChestSystem.UI
{
    public class UndoPopup : MonoBehaviour
    {
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button undoButton;

        private void Awake()
        {
            // Directly wire the button to the Global Event Service
            undoButton.onClick.AddListener(() => 
                GameService.Instance.EventService.OnUndoCommand.InvokeEvent());
            undoButton.onClick.AddListener(PlayClickSound);
        }

        private void PlayClickSound()
        {
            if (GameService.HasInstance)
                GameService.Instance.SoundService.PlaySfx(SoundType.ButtonClick);
        }

        public void Show() => popupPanel.SetActive(true);
        public void Hide() => popupPanel.SetActive(false);
    }
}