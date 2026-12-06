using System.Collections.Generic;
using UnityEngine;

namespace Levels.Tower
{
    public class MainTowerView : MonoBehaviour
    {
        [SerializeField] private List<SpriteRenderer> _renderers;
        private Color[] _originalColors;
        private float _restoreAt;
        private bool _flashing;

        public void SetDamaged(float health)
        {
            if (health <= 0)
                return;

            if (!_flashing)
            {
                _originalColors ??= new Color[_renderers.Count];
                for (int i = 0; i < _renderers.Count; i++)
                {
                    _originalColors[i] = _renderers[i].color;
                    _renderers[i].color = Color.red;
                }
            }

            _flashing = true;
            _restoreAt = Time.time + 1;
        }

        private void Update()
        {
            if (!_flashing || Time.time < _restoreAt)
                return;

            _flashing = false;
            for (int i = 0; i < _renderers.Count; i++)
                _renderers[i].color = _originalColors[i];
        }

        public void Die()
        {
            _flashing = false;
            foreach (var renderer in _renderers)
                renderer.color = Color.red;
        }
    }
}
