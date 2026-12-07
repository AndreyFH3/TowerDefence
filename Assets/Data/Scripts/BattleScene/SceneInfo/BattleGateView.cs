using UnityEngine;

namespace Levels.Game
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class BattleGateView : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _openDuration = 0.38f;
        [SerializeField, Min(0.01f)] private float _closeDuration = 0.46f;
        [SerializeField, Min(0f)] private float _revealAfterDistance = 1.2f;
        [SerializeField, Min(0f)] private float _clearanceDistance = 3.1f;
        [SerializeField, Min(0f)] private float _closeDelay = 0.2f;

        public float RevealAfterDistance => _revealAfterDistance;

        private SpritePiece[] _pieces;
        private float _openFraction;
        private float _closeAt = float.NegativeInfinity;

        private void Awake()
        {
            var source = GetComponent<SpriteRenderer>();
            const float hingeLeft = 90f / 263f;
            const float middle = 142f / 263f;
            const float hingeRight = 187f / 263f;
            _pieces = new[]
            {
                MakeSection(source, 0f, hingeLeft, 0.5f, "Left palisade"),
                MakeSection(source, hingeRight, 1f, 0.5f, "Right palisade"),
                MakeSection(source, hingeLeft, middle, 0f, "Left gate leaf"),
                MakeSection(source, middle, hingeRight, 1f, "Right gate leaf")
            };
            source.enabled = false;
        }

        public float Open()
        {
            _closeAt = float.PositiveInfinity;
            return _openDuration * (1f - _openFraction);
        }

        public void CloseAfterExit(float speed)
        {
            _closeAt = Time.time + _clearanceDistance / speed + _closeDelay;
        }

        private void Update()
        {
            bool open = Time.time < _closeAt;
            float next = Mathf.MoveTowards(_openFraction, open ? 1f : 0f,
                Time.deltaTime / (open ? _openDuration : _closeDuration));
            if (next == _openFraction)
                return;

            _openFraction = next;
            float angle = Mathf.SmoothStep(0f, 82f, next) * Mathf.Deg2Rad;
            float width = Mathf.Cos(angle);
            _pieces[2].Transform.localScale = new Vector3(width, 1f, 1f);
            _pieces[3].Transform.localScale = new Vector3(width, 1f, 1f);
            var shade = Color.Lerp(Color.white, new Color(.56f, .43f, .31f), next);
            _pieces[2].Renderer.color = shade;
            _pieces[3].Renderer.color = shade;
        }

        private static SpritePiece MakeSection(SpriteRenderer source, float from, float to, float hinge, string name)
        {
            return new SpritePiece(source, new Rect(from, 0f, to - from, 1f), new Vector2(hinge, 0.5f), name);
        }

        private void OnDestroy()
        {
            if (_pieces == null)
                return;

            foreach (var piece in _pieces)
                piece.Dispose();
        }
    }
}
