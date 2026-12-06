using TMPro;
using UnityEngine;

namespace Levels.Tower
{
    public class TowerView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private LineRenderer _lineRenderer;
        [SerializeField] private Transform _attackStartPoint;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private float _lineRendererShowTime = .25f;

        private float _hideLineAt;

        private void Awake()
        {
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.enabled = false;
        }

        private void Update()
        {
            if (_lineRenderer.enabled && Time.time >= _hideLineAt)
                _lineRenderer.enabled = false;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
            transform.localScale = Vector3.one / 2;
        }

        public void Attack(Vector3 target)
        {
            _lineRenderer.gameObject.SetActive(true);
            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPosition(0, _attackStartPoint.position);
            _lineRenderer.SetPosition(1, target);
            _lineRenderer.enabled = true;
            _hideLineAt = Time.time + _lineRendererShowTime;
        }

        public void SetLevel(int level) => _levelText.text = level.ToString();

        public void UpdateSpriteRenderer(Sprite sprite)
        {
            if (sprite != null)
                _spriteRenderer.sprite = sprite;
        }
    }
}
