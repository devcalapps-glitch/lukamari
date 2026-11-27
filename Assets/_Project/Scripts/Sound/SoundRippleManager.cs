using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lukamari.Sound
{
    /// <summary>
    /// Central pooled Sound Ripple dispatcher.
    /// Pre-warms SoundRippleVisual instances to guarantee zero runtime allocations during matches.
    /// </summary>
    public sealed class SoundRippleManager : MonoBehaviour
    {
        public static SoundRippleManager Instance { get; private set; }

        [Header("Pooling")]
        [SerializeField] private SoundRippleVisual rippleVisualPrefab;
        [SerializeField, Min(4)] private int initialPoolSize = 16;

        [Header("Colors")]
        [SerializeField] private Color footstepColor = new Color(1f, 0.878f, 0.510f, 0.75f); // #FFE082
        [SerializeField] private Color hazardColor = new Color(0.957f, 0.635f, 0.149f, 0.85f); // Marigold Gold #F4A226
        [SerializeField] private Color distractionColor = new Color(0.902f, 0.224f, 0.275f, 0.85f); // Alert Crimson #E63946

        private readonly Stack<SoundRippleVisual> _pool = new Stack<SoundRippleVisual>(32);
        private Action<SoundRippleVisual> _returnCallback;

        /// <summary>
        /// Subscribed to by Seeker AI (14m hearing range) and audio foley systems.
        /// </summary>
        public event Action<SoundRippleEvent> OnSoundRippleEmitted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _returnCallback = ReturnToPool;
            PrewarmPool();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void PrewarmPool()
        {
            if (rippleVisualPrefab == null)
            {
                return;
            }

            for (int i = 0; i < initialPoolSize; i++)
            {
                SoundRippleVisual instance = Instantiate(rippleVisualPrefab, transform);
                instance.gameObject.SetActive(false);
                _pool.Push(instance);
            }
        }

        public void EmitRipple(Vector3 origin, float radius, SoundSourceType sourceType, int emitterInstanceId = 0)
        {
            if (radius <= 0f)
            {
                return;
            }

            SoundRippleEvent evt = new SoundRippleEvent(origin, radius, sourceType, emitterInstanceId);
            OnSoundRippleEmitted?.Invoke(evt);

            SpawnVisual(origin, radius, GetColorForSource(sourceType));
        }

        private void SpawnVisual(Vector3 origin, float radius, Color color)
        {
            if (rippleVisualPrefab == null)
            {
                return;
            }

            SoundRippleVisual visual = _pool.Count > 0
                ? _pool.Pop()
                : Instantiate(rippleVisualPrefab, transform);

            visual.Play(origin, radius, color, _returnCallback);
        }

        private void ReturnToPool(SoundRippleVisual visual)
        {
            if (visual != null)
            {
                _pool.Push(visual);
            }
        }

        private Color GetColorForSource(SoundSourceType sourceType)
        {
            switch (sourceType)
            {
                case SoundSourceType.SPRINT_FOOTSTEP:
                    return footstepColor;
                case SoundSourceType.THROWN_PEBBLE:
                    return distractionColor;
                default:
                    return hazardColor;
            }
        }
    }
}
