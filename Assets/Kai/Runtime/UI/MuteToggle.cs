using UnityEngine;
using UnityEngine.UI;

namespace LakeSafe.Kai
{
    public sealed class MuteToggle : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;
        private void OnEnable() { if (toggle != null) toggle.onValueChanged.AddListener(SetMuted); }
        private void OnDisable() { if (toggle != null) toggle.onValueChanged.RemoveListener(SetMuted); }
        public void Configure(Toggle value) => toggle = value;
        public void SetMuted(bool muted) => AudioListener.volume = muted ? 0f : 1f;
    }
}
