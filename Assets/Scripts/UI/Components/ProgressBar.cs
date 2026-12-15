using UnityEngine;


namespace GameDevTV.RTS.UI.Components{
    public class ProgressBar : MonoBehaviour
    {
        [SerializeField] RectTransform mask;
        [SerializeField] Vector2 padding = new Vector2(9,8); 
        RectTransform maskParentRect;

        void Awake()
        {
            if(mask == null)
            {
                Debug.LogError($"Progress bar {name}is missing a mask");
                return;
            }
            maskParentRect = mask.parent.GetComponent<RectTransform>();
        }
        public void SetProgress(float progress)
        {
            Vector2 parentSize = maskParentRect.sizeDelta;

            Vector2 targetSize = parentSize - padding * 2;
            targetSize.x *= Mathf.Clamp01(progress);
            mask.offsetMin  = padding;
            mask.offsetMax = new Vector2(padding.x+targetSize.x-parentSize.x,-padding.y);
        }
    }
}
