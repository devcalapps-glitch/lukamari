using System;
using UnityEngine;

namespace Lukamari.Sound
{
    /// <summary>
    /// Pooled expanding radial ring representing a visible sound ripple.
    /// Uses MaterialPropertyBlock for alpha fade with zero per-frame allocations.
    /// </summary>
    public sealed class SoundRippleVisual : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Renderer ringRenderer;
        [SerializeField] private float groundYOffset = 0.06f;
        [SerializeField] private float durationSec = 0.75f;
        [SerializeField] private Color defaultColor = new Color(1f, 0.878f, 0.510f, 0.85f); // Lantern Warm Glow #FFE082

        private MaterialPropertyBlock _propBlock;
        private int _colorPropId;
        private float _elapsed;
        private float _targetDiameter;
        private Color _activeColor;
        private Action<SoundRippleVisual> _onComplete;
        private bool _isPlaying;

        private void Awake()
        {
            if (ringRenderer == null)
            {
                ringRenderer = GetComponentInChildren<Renderer>();
            }

            _propBlock = new MaterialPropertyBlock();
            Material sharedMat = ringRenderer != null ? ringRenderer.sharedMaterial : null;
            _colorPropId = (sharedMat != null && sharedMat.HasProperty(BaseColorId)) ? BaseColorId : ColorId;
        }

        public void Play(Vector3 origin, float radius, Action<SoundRippleVisual> onComplete)
        {
            Play(origin, radius, defaultColor, onComplete);
        }

        public void Play(Vector3 origin, float radius, Color color, Action<SoundRippleVisual> onComplete)
        {
            transform.position = new Vector3(origin.x, origin.y + groundYOffset, origin.z);
            transform.localScale = Vector3.zero;

            _targetDiameter = radius * 2f;
            _activeColor = color;
            _elapsed = 0f;
            _onComplete = onComplete;
            _isPlaying = true;

            gameObject.SetActive(true);
            ApplyColorAlpha(1f);
        }

        private void Update()
        {
            if (!_isPlaying)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            float t = durationSec > 0f ? Mathf.Clamp01(_elapsed / durationSec) : 1f;

            // Ease-out expansion
            float eased = 1f - ((1f - t) * (1f - t));
            float scale = _targetDiameter * eased;
            transform.localScale = new Vector3(scale, 1f, scale);

            ApplyColorAlpha(1f - t);

            if (t >= 1f)
            {
                _isPlaying = false;
                gameObject.SetActive(false);
                _onComplete?.Invoke(this);
            }
        }

        private void ApplyColorAlpha(float normalizedAlpha)
        {
            if (ringRenderer == null)
            {
                return;
            }

            ringRenderer.GetPropertyBlock(_propBlock);
            Color c = _activeColor;
            c.a = _activeColor.a * normalizedAlpha;
            _propBlock.SetColor(_colorPropId, c);
            ringRenderer.SetPropertyBlock(_propBlock);
        }
    }
}
