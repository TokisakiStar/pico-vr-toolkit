using System;
using UnityEngine;

namespace PicoVrToolkit
{
    /// <summary>
    /// Casts a ray from the user's head pose (gaze direction) and
    /// reports what it hits, for gaze-based selection in PICO XR
    /// spatial apps. Works with a HeadPoseTracker or any head transform.
    /// </summary>
    public class GazeRaycaster : MonoBehaviour
    {
        [Tooltip("Head transform to cast from. Defaults to Camera.main.")]
        public Transform head;

        [Tooltip("Maximum gaze distance in metres.")]
        public float maxDistance = 10f;

        public LayerMask layers = ~0;

        public event Action<RaycastHit> OnGazeEnter;
        public event Action OnGazeExit;

        public bool HasHit { get; private set; }
        public RaycastHit CurrentHit { get; private set; }

        private Collider _lastCollider;

        private void Start()
        {
            if (head == null && Camera.main != null)
                head = Camera.main.transform;
        }

        private void Update()
        {
            if (head == null) return;

            Ray ray = new Ray(head.position, head.forward);
            HasHit = Physics.Raycast(ray, out RaycastHit hit, maxDistance, layers);
            CurrentHit = hit;

            Collider current = HasHit ? hit.collider : null;
            if (current == _lastCollider) return;

            if (_lastCollider != null) OnGazeExit?.Invoke();
            _lastCollider = current;
            if (current != null) OnGazeEnter?.Invoke(hit);
        }

        private void OnDrawGizmosSelected()
        {
            if (head == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(head.position, head.forward * maxDistance);
        }
    }
}
