using System;
using MusicFountain.Audio;
using MusicFountain.Fountain;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MusicFountain.Input
{
    public sealed class PointerFountainInput : MonoBehaviour, IRhythmInputSource
    {
        [SerializeField] private Camera raycastCamera;
        [SerializeField] private SongPlaybackController playback;
        [SerializeField] private LayerMask fountainLayers = ~0;
        [SerializeField, Min(1f)] private float maxRayDistance = 100f;

        public event Action<InputHit> OnInput;
        public bool Enabled { get; set; }

        private void Awake()
        {
            if (raycastCamera == null) raycastCamera = Camera.main;
        }

        private void Update()
        {
            if (!Enabled || playback == null || !playback.Clock.IsScheduled || Pointer.current == null)
                return;
            if (!Pointer.current.press.wasPressedThisFrame)
                return;

            Vector2 position = Pointer.current.position.ReadValue();
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = raycastCamera.ScreenPointToRay(position);
            if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, fountainLayers, QueryTriggerInteraction.Collide) &&
                hit.collider.GetComponentInParent<FountainTarget>() is { } target)
            {
                target.NotifyPressed();
                OnInput?.Invoke(new InputHit(target.TargetId, playback.Clock.SongTime, position));
            }
        }
    }
}
