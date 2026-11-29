using GameDevTV.RTS.Units;
using UnityEngine;

namespace GameDevTV.RTS.Commands
{
    // Base for every command (Move, BuildUnit...). Each command is a ScriptableObject asset
    // that units list in AvailableCommands. Icon + Slot decide which UI button shows it.
    // RequiresClickToActivate: true = pick a spot on the ground after pressing the button.
    public abstract class ActionBase : ScriptableObject, ICommand
    {
        [field: SerializeField] public Sprite Icon{get;private set;}
        [field:Range(0,8)][field: SerializeField] public int Slot{get; private set;}
        [field:SerializeField] public bool RequiresClickToActivate{get;private set;} = true;
        // Can this command run for this unit / click? (used by right-click to pick a command)
        public abstract bool CanHandle(CommandContext context);

        // Actually perform the command for one unit.
        public abstract void Handle(CommandContext context);
    }
}