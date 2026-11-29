using System;
using System.Collections.Generic;
using System.Linq;
using GameDevTV.RTS.Commands;
using GameDevTV.RTS.EventBus;
using GameDevTV.RTS.Events;
using GameDevTV.RTS.Units;
using UnityEngine;
using UnityEngine.Events;

namespace GameDevTV.RTS.UI
{
    // The command button panel. Listens for select/deselect, collects the commands of all
    // selected units, and puts each command on the button matching its Slot.
    // Clicking a button raises ActionSelectedEvent, which PlayerInput picks up.
    public class ActionsUI : MonoBehaviour
    {
        [SerializeField] UIActionButton[] actionButtons;
        HashSet<AbstractCommandable> selectedUnits = new(12);

        void Awake()
        {
             Bus<UnitSelectedEvent>.OnEvent += HandleUnitSelected;
            Bus<UnitDeselectedEvent>.OnEvent += HandleUnitDeselected;
           
        }
        void Start()
        {
             foreach(UIActionButton button in actionButtons)
            {
                button.Disable();
            }
        }

        private void HandleUnitDeselected(UnitDeselectedEvent args)
        {
            if(args.Unit is AbstractCommandable commandable){
                selectedUnits.Remove(commandable);
                RefreshButtons();
            }
        }

        private void RefreshButtons()
        {
            HashSet<ActionBase> availableCommands = new HashSet<ActionBase>(9);
            foreach(AbstractCommandable commandable in selectedUnits)
            {
                availableCommands.UnionWith(commandable.AvailableCommands);
            }
            for(int i = 0; i < actionButtons.Length; i++)
            {
                ActionBase actionForSlot = availableCommands.Where(action=>action.Slot==i).FirstOrDefault();
                if(actionForSlot != null)
                {
                    actionButtons[i].EnableFor(actionForSlot,HandleClick(actionForSlot));
                }
                else
                {
                    actionButtons[i].Disable();
                }
            }
        }

        private UnityAction HandleClick(ActionBase action)
        {
            return () => Bus<ActionSelectedEvent>.Raise(new ActionSelectedEvent(action));
        }

        private void HandleUnitSelected(UnitSelectedEvent args)
        {
             if(args.Unit is AbstractCommandable commandable){
                selectedUnits.Add(commandable);
                RefreshButtons();
            }
        }

        void OnDestroy()
        {
             Bus<UnitSelectedEvent>.OnEvent -= HandleUnitSelected;
            Bus<UnitDeselectedEvent>.OnEvent -= HandleUnitDeselected;
        }
    }
}