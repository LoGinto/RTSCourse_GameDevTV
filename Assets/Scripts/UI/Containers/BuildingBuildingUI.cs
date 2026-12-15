using System;
using System.Collections;
using GameDevTV.RTS.UI.Components;
using GameDevTV.RTS.Units;
using UnityEngine;

namespace GameDevTV.RTS.UI.Containers
{
    public class BuildingBuildingUI : MonoBehaviour, IUIElement<BaseBuilding>
    {
        [SerializeField] ProgressBar progressBar;
        Coroutine buildCoroutine;
        BaseBuilding building;
        public void Disable()
        {
          // Unsubscribe BEFORE clearing the reference, otherwise we never unsubscribe.
          if(building != null){
                building.OnQueueUpdated -= HandleQueueUpdated;
            }
          if(buildCoroutine != null){
                StopCoroutine(buildCoroutine);
            }
          gameObject.SetActive(false);
          building = null;
          buildCoroutine = null;
        }

        public void EnableFor(BaseBuilding item)
        {
          // Clean up the previous building first (EnableFor can be called again while already shown).
          if(building != null){
                building.OnQueueUpdated -= HandleQueueUpdated;
            }
          if(buildCoroutine != null){
                StopCoroutine(buildCoroutine);
            }
          gameObject.SetActive(true);
          building = item;
          building.OnQueueUpdated += HandleQueueUpdated;
          buildCoroutine = StartCoroutine(UpdateUnitProgress());
        }

        private void HandleQueueUpdated(UnitSO[] unitsQueue)
        {
            if(unitsQueue.Length == 1&&buildCoroutine == null)
            {
               buildCoroutine =  StartCoroutine(UpdateUnitProgress());
            }
        }

        IEnumerator UpdateUnitProgress()
        {
            while(building != null && building.QueueSize>0)
            {
                float startTime = building.CurrentQueueStartTime;
                float endTime = startTime + building.BuildingUnit.BuildTime;
                float progress = Mathf.Clamp01((Time.time-startTime)/(endTime-startTime));
                progressBar.SetProgress(progress);
                yield return null;
            }
            // Queue finished: reset the bar and mark the coroutine as done so the next build can restart it.
            progressBar.SetProgress(0);
            buildCoroutine = null;
        }
    }
}
