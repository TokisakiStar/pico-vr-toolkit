using System;
using UnityEngine;
using Unity.XR.PXR;

namespace PicoVrToolkit
{
    /// <summary>
    /// Toggles PICO see-through (passthrough) mode through the PICO
    /// Unity SDK, so a spatial app can blend its panels with the
    /// user's real room. Requires the PICO Unity SDK package
    /// (Unity.XR.PXR) in the Unity project.
    /// </summary>
    public class PassthroughToggle : MonoBehaviour
    {
        [Tooltip("Enable see-through when this component starts.")]
        public bool enableOnStart;

        public bool IsEnabled { get; private set; }

        public event Action<bool> OnPassthroughChanged;

        private void Start()
        {
            if (enableOnStart) SetPassthrough(true);
        }

        public void Toggle()
        {
            SetPassthrough(!IsEnabled);
        }

        public void SetPassthrough(bool enabled)
        {
            if (IsEnabled == enabled) return;
            PXR_Boundary.EnableSeeThroughManual(enabled);
            IsEnabled = enabled;
            OnPassthroughChanged?.Invoke(enabled);
        }

        private void OnDisable()
        {
            if (IsEnabled) SetPassthrough(false);
        }
    }
}
