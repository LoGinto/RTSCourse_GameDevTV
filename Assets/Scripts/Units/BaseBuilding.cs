using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace GameDevTV.RTS.Units{
    public class BaseBuilding : AbstractCommandable
    {
        [field: SerializeField] public float delay{get;} = 1;
        const int MAX_QUEUE_SIZE = 5;
        private Queue<UnitSO> buildingQueue = new (MAX_QUEUE_SIZE);
        public void BuildUnit(UnitSO unit)
        {
            if(buildingQueue.Count == MAX_QUEUE_SIZE)
            {
                return; 
            }
            buildingQueue.Enqueue(unit);
            if(buildingQueue.Count == 1)
            {
                StartCoroutine(DoBuildUnits());
            }
        }
        private IEnumerator DoBuildUnits()
        {
            while (buildingQueue.Count > 0)
            {
                UnitSO unit =  buildingQueue.Peek();
                yield return new WaitForSeconds(delay);
                Instantiate(unit.Prefab,transform.position,Quaternion.identity);
                buildingQueue.Dequeue();
            }
        }
    }
}
