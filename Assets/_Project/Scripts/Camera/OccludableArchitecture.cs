using UnityEngine;

namespace Lukamari.CameraSystem
{
    /// <summary>
    /// Attach to courtyard walls, roofs, or tall props that should fade out when
    /// occluding the player from the isometric camera.
    /// Uses MaterialPropertyBlock to avoid instancing materials on mobile.
    /// </summary>
    public sealed class OccludableArchitecture : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Renderer[] targetRenderers;
        [SerializeField, Range(0.05f, 1f)] private float fadedAlpha = 0.28f;
        [SerializeField] private float fadeSpeed = 8f;

        private MaterialPropertyBlock _propBlock;
        private Color[] _originalColors;
        private int[] _colorPropIds;
        private float _currentAlpha = 1f;
        private bool _isOccluding;

        private void Awake()
        {
            if (targetRenderers == null || targetRenderers.Length == 0)
            {
                targetRenderers = GetComponentsInChildren<Renderer>();
            }

            _propBlock = new MaterialPropertyBlock();
            _originalColors = new Color[targetRenderers.Length];
            _colorPropIds = new int[targetRenderers.Length];

            for (int i = 0; i < targetRenderers.Length; i++)
            {
                Material sharedMat = targetRenderers[i] != null ? targetRenderers[i].sharedMaterial : null;
                if (sharedMat != null && sharedMat.HasProperty(BaseColorId))
                {
                    _colorPropIds[i] = BaseColorId;
                    _originalColors[i] = sharedMat.GetColor(BaseColorId);
                }
                else if (sharedMat != null && sharedMat.HasProperty(ColorId))
                {
                    _colorPropIds[i] = ColorId;
                    _originalColors[i] = sharedMat.GetColor(ColorId);
                }
                else
                {
                    _colorPropIds[i] = BaseColorId;
                    _originalColors[i] = Color.white;
                }
            }
        }

        public void SetOccluding(bool occluding)
        {
            _isOccluding = occluding;
        }

        private void Update()
        {
            float targetAlpha = _isOccluding ? fadedAlpha : 1f;
            if (Mathf.Approximately(_currentAlpha, targetAlpha))
            {
                return;
            }

            _currentAlpha = Mathf.MoveTowards(_currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);
            ApplyAlpha(_currentAlpha);
        }

        private void ApplyAlpha(float alpha)
        {
            for (int i = 0; i < targetRenderers.Length; i++)
            {
                Renderer rend = targetRenderers[i];
                if (rend == null)
                {
                    continue;
                }

                rend.GetPropertyBlock(_propBlock);
                Color c = _originalColors[i];
                c.a = _originalColors[i].a * alpha;
                _propBlock.SetColor(_colorPropIds[i], c);
                rend.SetPropertyBlock(_propBlock);
            }
        }
    }
}
