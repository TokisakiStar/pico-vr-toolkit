using UnityEngine;

namespace PicoVrToolkit
{
    /// <summary>
    /// Keeps a spatial UI panel at a comfortable distance in front of the
    /// user's head pose on PICO XR, smoothly following head movement.
    /// Companion utility for VRLibrary-style spatial apps.
    /// </summary>
    public class SpatialPanelAnchor : MonoBehaviour
    {
        [Tooltip("Head/camera transform to follow. Defaults to Camera.main.")]
        public Transform head;

        [Tooltip("Distance in metres in front of the user.")]
        public float distance = 1.6f;

        [Tooltip("Vertical offset from eye level in metres.")]
        public float heightOffset = -0.1f;

        [Tooltip("How quickly the panel catches up (higher = snappier).")]
        public float followSpeed = 3f;

        private void Start()
        {
            if (head == null && Camera.main != null)
                head = Camera.main.transform;
            SnapToHead();
        }

        private void LateUpdate()
        {
            if (head == null) return;
            Vector3 target = TargetPosition();
            float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, target, t);
            FaceUser(t);
        }

        public void SnapToHead()
        {
            if (head == null) return;
            transform.position = TargetPosition();
            FaceUser(1f);
        }

        private Vector3 TargetPosition()
        {
            Vector3 forward = head.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward.Normalize();
            return head.position + forward * distance + Vector3.up * heightOffset;
        }

        private void FaceUser(float t)
        {
            Vector3 toUser = transform.position - head.position;
            toUser.y = 0f;
            if (toUser.sqrMagnitude < 0.001f) return;
            Quaternion target = Quaternion.LookRotation(toUser.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, t);
        }
    }
}
