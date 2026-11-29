using UnityEngine;
using GameDevTV.RTS.EventBus;
using GameDevTV.RTS.Events;
using GameDevTV.RTS.Commands;

namespace GameDevTV.RTS.Units{
    // Anything the player can select and give commands to (units AND buildings).
    // Select/Deselect toggle the selection decal and announce it on the Bus,
    // so PlayerInput and ActionsUI can react without referencing this class directly.
    public class AbstractCommandable : MonoBehaviour, ISelectable
    {
        [field: SerializeField] public int CurrentHealth { get; private set; }
        [field: SerializeField] public int MaxHealth { get; private set; }
        [field: SerializeField] public ActionBase[] AvailableCommands {get;private set;}
        [SerializeField] private UnitSO UnitSo;
        [SerializeField] GameObject decalProjector;


        protected virtual void Start()
        {
            CurrentHealth = UnitSo.Health;
            MaxHealth = UnitSo.Health;
        }

        public void Deselect()
        {
           //Debug.Log($"{name} DESELECT, decal active after = {decalProjector.activeSelf}", this);
            decalProjector.SetActive(false);
           Bus<UnitDeselectedEvent>.Raise(new UnitDeselectedEvent(this));
        }
         public void Select()
        {
           // Debug.Log($"{name} SELECT", this);
           decalProjector.SetActive(true);
           Bus<UnitSelectedEvent>.Raise(new UnitSelectedEvent(this));
        }
    }
}