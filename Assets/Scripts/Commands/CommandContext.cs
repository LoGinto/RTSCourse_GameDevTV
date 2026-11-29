using GameDevTV.RTS.Units;
using UnityEngine;

namespace GameDevTV.RTS.Commands
{
    // Everything a command needs to know: which unit, where the player clicked,
    // and the unit's index in the selected group (Move uses it to spread units out).
    public struct CommandContext
    {
        public AbstractCommandable Commandable {get;private set;}
        public RaycastHit Hit{get;private set;}
        public int UnitIndex{get;private set;}

        public CommandContext(AbstractCommandable commandable,RaycastHit hit,int unitIndex = 0)
        {
            Commandable = commandable;
            Hit = hit;
            UnitIndex = unitIndex;
        }   
    }
}