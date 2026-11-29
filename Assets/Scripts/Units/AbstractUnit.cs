using GameDevTV.RTS.EventBus;
using GameDevTV.RTS.Events;
using UnityEngine;
using UnityEngine.AI;

namespace GameDevTV.RTS.Units
{
    [RequireComponent(typeof(NavMeshAgent))]

    // A commandable that can walk (has a NavMeshAgent). Announces itself on spawn
    // so PlayerInput knows which units exist for drag-select.
    public abstract class AbstractUnit : AbstractCommandable,IMovable
    {
        
        NavMeshAgent agent;
        public float AgentRadius => agent.radius;
        

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }
        protected override void Start()
        {
            base.Start();
            Bus<UnitpSpawnedEvent>.Raise(new UnitpSpawnedEvent(this));//uses abstract unit
        }

        

        public void MoveTo(Vector3 position)
        {
            agent.SetDestination(position);
        }
    }
}