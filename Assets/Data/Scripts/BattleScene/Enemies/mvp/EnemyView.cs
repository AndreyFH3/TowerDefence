using Levels.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Levels.Enemies
{
    public class EnemyView : MonoBehaviour
    {
        private const float RevealDistance = 0.6f;
        private const float ShatterDuration = 0.36f;

        [SerializeField] private Slider _healthLine;
        [SerializeField] private Animator _animator;
        [SerializeField, Min(0)] private float _deathDisplayTime = 0.25f;

        private SpriteRenderer _sprite;
        private Vector3 _restScale;
        private Color _restColor;
        private bool _hasController;
        private Vector3 _previousPosition;
        private Vector3 _targetPosition;
        private bool _positionInitialized;
        private float _walkStart;
        private float _revealAt = float.NegativeInfinity;
        private float _travelled;
        private float _hitAt = float.PositiveInfinity;
        private float _healthAfterHit;
        private float _hitFlashUntil;
        private float _dieAt = float.PositiveInfinity;
        private float _shatterAt;
        private bool _controllerDeathStarted;
        private (SpritePiece Piece, Vector3 Origin, Vector3 Velocity, float Spin)[] _debris;

        public bool IsVisible => _travelled >= _revealAt + RevealDistance * 0.35f;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _restScale = transform.localScale;
            _restColor = _sprite.color;
            _hasController = _animator != null && _animator.runtimeAnimatorController != null;
        }

        public void PlayEntrance(float distance)
        {
            _revealAt = distance;
            _sprite.color = new Color(_restColor.r, _restColor.g, _restColor.b, 0f);
            _healthLine.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (_controllerDeathStarted)
                return;

            if (_debris != null)
            {
                UpdateShatter();
                return;
            }

            float now = Time.time;
            if (now >= _dieAt)
            {
                _dieAt = float.PositiveInfinity;
                _hitAt = float.PositiveInfinity;
                BeginShatter(now);
                return;
            }

            if (now >= _hitAt)
            {
                SetHealth(_healthAfterHit);
                _hitAt = float.PositiveInfinity;
                _hitFlashUntil = now + 0.1f;
            }

            if (_positionInitialized)
            {
                float stepProgress = Mathf.Clamp01((now - Time.fixedTime) / Time.fixedDeltaTime);
                transform.position = Vector3.Lerp(_previousPosition, _targetPosition, stepProgress);
            }

            float reveal = Mathf.Clamp01((_travelled - _revealAt) / RevealDistance);
            var color = now < _hitFlashUntil ? Color.Lerp(_restColor, new Color(1f, 0.68f, 0.5f), 0.65f) : _restColor;
            color.a *= Mathf.SmoothStep(0f, 1f, reveal);
            _sprite.color = color;

            if (!_healthLine.gameObject.activeSelf && reveal >= 1f && float.IsPositiveInfinity(_dieAt))
                _healthLine.gameObject.SetActive(true);

            if (!_hasController)
            {
                float stride = (now - _walkStart) * 13f;
                float step = Mathf.Sin(stride);
                float rise = Mathf.Abs(Mathf.Cos(stride));
                transform.localScale = Vector3.Scale(_restScale, new Vector3(1f - step * 0.045f, 0.96f + rise * 0.12f, 1f));
                transform.localRotation = Quaternion.Euler(0f, 0f, step * 3f);
            }
        }

        public void SetHealth(float value) => _healthLine.value = value;

        public void ShowHit(float value, float delay)
        {
            _healthAfterHit = value;
            _hitAt = Mathf.Min(_hitAt, Time.time + delay);
        }

        public void SetWalkingAnimation()
        {
            _walkStart = Time.time;
            if (_hasController)
                _animator.SetTrigger("WALK");
        }

        public void SetDieAnimation(float delay)
        {
            _dieAt = Time.time + delay;
        }

        private void BeginShatter(float now)
        {
            _healthLine.gameObject.SetActive(false);
            if (_hasController)
            {
                _controllerDeathStarted = true;
                _animator.SetTrigger("DIE");
                Destroy(gameObject, _deathDisplayTime);
                return;
            }

            _shatterAt = now;
            transform.localScale = _restScale;
            transform.localRotation = Quaternion.identity;
            _sprite.enabled = false;
            _debris = new (SpritePiece, Vector3, Vector3, float)[9];
            const float size = 1f / 3f;
            for (int i = 0; i < _debris.Length; i++)
            {
                int x = i % 3;
                int y = i / 3;
                var region = new Rect(x * size, y * size, size, size);
                var piece = new SpritePiece(_sprite, region, Vector2.one * 0.5f, "Golem fragment");
                var velocity = new Vector3((x - 1) * 0.48f + ((i * 13) % 7 - 3) * 0.035f,
                    0.38f + y * 0.15f + (i % 4) * 0.045f);
                _debris[i] = (piece, piece.Transform.position, velocity, (i % 2 == 0 ? 1f : -1f) * (75f + i * 9f));
            }

            Destroy(gameObject, ShatterDuration);
        }

        private void UpdateShatter()
        {
            float elapsed = Time.time - _shatterAt;
            float progress = Mathf.Clamp01(elapsed / ShatterDuration);
            foreach (var (piece, origin, velocity, spin) in _debris)
            {
                piece.Transform.position = origin + velocity * elapsed + Vector3.down * (3.4f * elapsed * elapsed);
                piece.Transform.localRotation = Quaternion.Euler(0f, 0f, spin * elapsed);
                piece.Transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.56f, progress);
                var color = _restColor;
                color.a *= 1f - Mathf.SmoothStep(0f, 1f, progress);
                piece.Renderer.color = color;
            }
        }

        public void SetPosition(Vector3 position, float travelled = 0f)
        {
            _travelled = travelled;
            _previousPosition = _positionInitialized ? _targetPosition : position;
            _targetPosition = position;
            if (!_positionInitialized)
                transform.position = position;
            _positionInitialized = true;
        }

        public void Dispose() => Destroy(gameObject);

        private void OnDestroy()
        {
            if (_debris == null)
                return;

            foreach (var (piece, _, _, _) in _debris)
                piece?.Dispose();
        }
    }
}
