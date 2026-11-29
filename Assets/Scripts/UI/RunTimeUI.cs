using System;
using System.Collections.Generic;
using GameDevTV.RTS.EventBus;
using GameDevTV.RTS.Events;
using GameDevTV.RTS.UI.Containers;
using GameDevTV.RTS.Units;
using UnityEngine;

namespace GameDevTV.RTS.UI
{
    public class RunTimeUI : MonoBehaviour
    {
        [SerializeField]ActionsUI actionsUI;
        HashSet<AbstractCommandable> selectedUnits = new HashSet<AbstractCommandable>(12);

        void Awake()
        {
            Bus<UnitSelectedEvent>.OnEvent += HandleUnitSelected;
            Bus<UnitDeselectedEvent>.OnEvent += HandleUnitDeselcted;
        }

        void OnDestroy()
        {
             Bus<UnitSelectedEvent>.OnEvent -= HandleUnitSelected;
            Bus<UnitDeselectedEvent>.OnEvent -= HandleUnitDeselcted;
        }

        private void HandleUnitSelected(UnitSelectedEvent evt)
        {
            if(evt.Unit is AbstractCommandable commandable)
            {
                selectedUnits.Add(commandable);
                actionsUI.EnableFor(selectedUnits);
            }
        }

        private void HandleUnitDeselcted(UnitDeselectedEvent evt)
        {
             if(evt.Unit is AbstractCommandable commandable)
            {
                selectedUnits.Remove(commandable);
                if (selectedUnits.Count > 0)
                {
                    actionsUI.EnableFor(selectedUnits);
                }
                else
                {
                    actionsUI.Disable();
                }
            }
        }
    }
}