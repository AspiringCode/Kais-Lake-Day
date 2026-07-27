using System.Collections;
using UnityEngine;

namespace LakeSafe.Kai
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class CanvasGroupFade : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float duration = 0.25f;
        private CanvasGroup group;
        private Coroutine running;

        private void Awake() => group = GetComponent<CanvasGroup>();

        public void Show()
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(FadeIn());
        }

        private IEnumerator FadeIn()
        {
            group.alpha = 0f;
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }

            group.alpha = 1f;
            running = null;
        }
    }
}
