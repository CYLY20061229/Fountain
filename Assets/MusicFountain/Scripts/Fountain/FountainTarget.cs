using System;
using UnityEngine;

namespace MusicFountain.Fountain
{
    [RequireComponent(typeof(Collider))]
    public sealed class FountainTarget : MonoBehaviour
    {
        [SerializeField] private string targetId = "target";
        [SerializeField] private FountainVisual visual;
        [SerializeField] private Color gizmoColor = new(0.15f, 0.75f, 1f, 0.35f);

        public event Action<FountainTarget> OnPressed;
        public string TargetId => targetId;
        public FountainVisual Visual => visual;

        public void NotifyPressed() => OnPressed?.Invoke(this);

        private void Reset() => visual = GetComponentInChildren<FountainVisual>();

        private void OnValidate()
        {
            targetId = targetId?.Trim();
            if (visual == null) visual = GetComponentInChildren<FountainVisual>();
        }

        private void OnDrawGizmos()
        {
            Collider area = GetComponent<Collider>();
            Gizmos.color = gizmoColor;
            if (area is BoxCollider box)
            {
                Matrix4x4 old = Gizmos.matrix;
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(box.center, box.size);
                Gizmos.DrawWireCube(box.center, box.size);
                Gizmos.matrix = old;
            }
            else Gizmos.DrawWireSphere(transform.position, 0.75f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = Color.white;
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2.8f, string.IsNullOrEmpty(targetId) ? "<targetId>" : targetId);
#endif
        }
    }
}
