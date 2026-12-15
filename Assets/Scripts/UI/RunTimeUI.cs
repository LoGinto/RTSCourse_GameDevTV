using System;
using System.Collections.Generic;
using System.Linq;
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
        [SerializeField] BuildingBuildingUI buildingBuildingUI;
        HashSet<AbstractCommandable> selectedUnits = new HashSet<AbstractCommandable>(12);

        void Awake()
        {
            Bus<UnitSelectedEvent>.OnEvent += HandleUnitSelected;
            Bus<UnitDeselectedEvent>.OnEvent += HandleUnitDeselcted;
        }
        void Start()
        {
            actionsUI.Disable();
            buildingBuildingUI.Disable();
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
            if(selectedUnits.Count == 1 && evt.Unit is BaseBuilding building)
            {
                buildingBuildingUI.EnableFor(building);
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
                    if(selectedUnits.Count == 1 && selectedUnits.First() is BaseBuilding building)
                    {
                        buildingBuildingUI.EnableFor(building);
                    }
                    else
                    {
                        buildingBuildingUI.Disable();
                    }
                }
                else
                {
                    actionsUI.Disable();
                    buildingBuildingUI.Disable();
                }
            }
        }
    }
}