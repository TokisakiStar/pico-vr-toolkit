using UnityEngine;
using UnityEngine.XR;

namespace PicoVrToolkit
{
    /// <summary>
    /// Reads the head-mounted display pose through Unity XR (the XR
    /// runtime used by the PICO Unity SDK) and mirrors it onto this
    /// transform, so spatial content can follow the user's head even
    /// when the main camera is managed by another rig.
    /// </summary>
    public class HeadPoseTracker : MonoBehaviour
    {
        public bool IsTracked { get; private set; }
        public Vector3 HeadPosition { get; private set; }
        public Quaternion HeadRotation { get; private set; } = Quaternion.identity;

        private InputDevice _headDevice;

        private void OnEnable()
        {
            _headDevice = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        }

        private void Update()
        {
            if (!_headDevice.isValid)
                _headDevice = InputDevices.GetDeviceAtXRNode(XRNode.Head);

            bool hasPosition = _headDevice.TryGetFeatureValue(
                CommonUsages.devicePosition, out Vector3 position);
            bool hasRotation = _headDevice.TryGetFeatureValue(
                CommonUsages.deviceRotation, out Quaternion rotation);

            IsTracked = hasPosition && hasRotation;
            if (!IsTracked) return;

            HeadPosition = position;
            HeadRotation = rotation;
            transform.SetPositionAndRotation(position, rotation);
        }

        /// <summary>Horizontal direction the user is facing.</summary>
        public Vector3 FacingDirection()
        {
            Vector3 forward = HeadRotation * Vector3.forward;
            forward.y = 0f;
            return forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;
        }
    }
}
