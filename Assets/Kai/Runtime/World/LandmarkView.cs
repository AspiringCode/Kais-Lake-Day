using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class LandmarkView : MonoBehaviour
    {
        [SerializeField] private string chapterId;
        [SerializeField] private GameObject glow;
        [SerializeField] private GameObject check;

        public string ChapterId => chapterId;

        public LandmarkStatus Status { get; private set; }

        public void Configure(string id, GameObject glowObject, GameObject checkObject)
        {
            chapterId = id;
            glow = glowObject;
            check = checkObject;
        }

        public void SetStatus(LandmarkStatus status)
        {
            Status = status;
            if (glow != null) glow.SetActive(status == LandmarkStatus.Available);
            if (check != null) check.SetActive(status == LandmarkStatus.Complete);
        }

        private void Update()
        {
            if (glow == null || !glow.activeSelf) return;
            var scale = 1f + Mathf.Sin(Time.unscaledTime * 2f) * 0.06f;
            glow.transform.localScale = Vector3.one * scale;
        }
    }
}
