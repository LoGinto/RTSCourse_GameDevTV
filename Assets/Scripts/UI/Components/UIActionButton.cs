using UnityEngine.UI;
using UnityEngine;
using GameDevTV.RTS.Commands;
using UnityEngine.Events;
using System;

namespace GameDevTV.RTS.UI.Components
{
    [RequireComponent(typeof(Button))]
    // One button in the command panel: shows a command's icon and runs onClick when pressed.
    public class UIActionButton : MonoBehaviour,IUIElement<ActionBase,UnityAction>
    {
        [SerializeField] Image icon;
        Button button;


        void Awake()
        {
            button = GetComponent<Button>();
        }
        public void EnableFor(ActionBase action,UnityAction onClick)
        {
            SetIcon(action.Icon);
            button.interactable = true;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(onClick);
        }
        public void Disable()
        {
            SetIcon(null);
            button.interactable = false;
            button.onClick.RemoveAllListeners();
        }
        private void SetIcon(Sprite icon)
        {
            if(icon == null)
            {
                this.icon.enabled = false;
                return;
            }
            this.icon.enabled = true;
            this.icon.sprite = icon;
        }
    }
}