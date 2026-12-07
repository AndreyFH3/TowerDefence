using System.Collections.Generic;
using Levels.Game;
using Levels.Info;
using TMPro;
using UnityEngine;

namespace Levels.Tower
{
    public class TowerView : MonoBehaviour
    {
        public const float ShotTravelTime = 0.05f;
        private const float ImpactDuration = 0.2f;
        private const int TrailCount = 4;
        private const int MaximumRecentShots = 16;

        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Transform _attackStartPoint;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private Sprite _impactSprite;
        [SerializeField] private Color _shotColor = Color.white;

        private sealed class Shot
        {
            public readonly SpriteRenderer[] Trail = new SpriteRenderer[TrailCount];
            public SpriteRenderer Impact;
            public float StartTime = float.NegativeInfinity;
            public Vector3 Origin;
            public Vector3 Target;
        }

        private readonly List<Shot> _shots = new();
        private Texture2D _brushTexture;
        private Sprite _brush;
        private SpriteRenderer _muzzle;
        private Sprite _originalArt;
        private SpritePiece _baseArt;
        private SpritePiece _movingArt;
        private Vector3 _movingOrigin;
        private BulletType _attackType;
        private float _lastAttack = float.NegativeInfinity;
        private float _aimAngle;
        private float _facing = 1f;
        private Vector2 _muzzleOffset;
        private Vector3 _effectOrigin;

        private void Awake()
        {
            _originalArt = _spriteRenderer.sprite;
            _brush = CreateBrush();
            _muzzle = CreateEffect("Muzzle flash", _brush);
        }

        public void SetAttackType(BulletType type)
        {
            _attackType = type;
            RebuildVisualParts();
        }

        private void RebuildVisualParts()
        {
            _baseArt?.Dispose();
            _movingArt?.Dispose();
            _baseArt = null;
            _movingArt = null;
            _spriteRenderer.enabled = true;
            if (_spriteRenderer.sprite == null || _spriteRenderer.sprite != _originalArt)
                return;

            float split = _attackType == BulletType.Base ? 0.51f : 0.483f;
            float pivotX = _attackType == BulletType.Base ? 0.42f : 0.5f;
            float pivotY = _attackType == BulletType.Base ? 0.07f : 0f;
            _baseArt = new SpritePiece(_spriteRenderer, new Rect(0f, 0f, 1f, split), Vector2.one * 0.5f, "Tower base");
            _movingArt = new SpritePiece(_spriteRenderer, new Rect(0f, split, 1f, 1f - split),
                new Vector2(pivotX, pivotY), "Tower animated top");
            _movingArt.Renderer.sortingOrder++;
            _movingOrigin = _movingArt.Transform.localPosition;
            var sprite = _spriteRenderer.sprite;
            var pivot = new Vector2(pivotX, split + (1f - split) * pivotY);
            _muzzleOffset = Vector2.Scale(new Vector2(0.65f, 0.621f) - pivot, sprite.rect.size) / sprite.pixelsPerUnit;
            _spriteRenderer.enabled = false;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
            transform.localScale = Vector3.one / 2f;
        }

        public void Attack(Vector3 target)
        {
            _aimAngle = 0f;
            _lastAttack = Time.time;
            _effectOrigin = _attackStartPoint.position;
            if (_attackType == BulletType.Base && _movingArt != null)
            {
                var direction = target - _movingArt.Transform.position;
                _facing = direction.x < 0f ? -1f : 1f;
                float elevation = Mathf.Atan2(direction.y, Mathf.Abs(direction.x)) * Mathf.Rad2Deg;
                float barrelElevation = Mathf.Atan2(_muzzleOffset.y, _muzzleOffset.x) * Mathf.Rad2Deg;
                _aimAngle = _facing * Mathf.Clamp(elevation - barrelElevation, -76f, 64f);
                AnimateTower(_lastAttack);
                _effectOrigin = _movingArt.Transform.TransformPoint(_muzzleOffset);
            }

            var shot = GetShot();
            shot.StartTime = _lastAttack;
            shot.Origin = _effectOrigin;
            shot.Target = target;
            DrawShot(shot, _lastAttack);
        }

        private void Update()
        {
            float now = Time.time;
            AnimateTower(now);
            float flashAge = now - _lastAttack;
            _muzzle.enabled = flashAge < 0.095f;
            if (_muzzle.enabled)
            {
                float flash = flashAge / 0.095f;
                Place(_muzzle, _effectOrigin, Vector2.one * Mathf.Lerp(0.32f, 0.78f, flash), 0f,
                    Fade(Color.Lerp(Color.white, _shotColor, flash), (1f - flash) * 0.9f));
            }

            foreach (var shot in _shots)
            {
                if (!float.IsNegativeInfinity(shot.StartTime))
                    DrawShot(shot, now);
            }
        }

        private void AnimateTower(float now)
        {
            if (_movingArt == null)
                return;

            var motion = _movingArt.Transform;
            float age = now - _lastAttack;
            float kick = 1f - Mathf.Clamp01(age / 0.15f);
            if (_attackType == BulletType.Base)
            {
                motion.localRotation = Quaternion.Euler(0f, 0f, _aimAngle);
                motion.localScale = new Vector3(_facing, 1f, 1f);
                var recoil = motion.localRotation * new Vector3(_facing * 0.42f * kick, 0f, 0f);
                motion.localPosition = _movingOrigin - recoil;
                return;
            }

            float phase = now * (_attackType == BulletType.Fire ? 14f : 3.8f) + transform.position.x;
            float pulse = Mathf.Sin(phase);
            motion.localPosition = _movingOrigin + Vector3.up * (kick * 0.22f);
            motion.localRotation = Quaternion.Euler(0f, 0f, pulse * (_attackType == BulletType.Fire ? 3f : 6f));
            motion.localScale = new Vector3(1f - pulse * 0.032f, 1f + pulse * 0.055f + kick * 0.1f, 1f);
        }

        private Shot GetShot()
        {
            foreach (var shot in _shots)
            {
                if (float.IsNegativeInfinity(shot.StartTime))
                    return shot;
            }

            if (_shots.Count == MaximumRecentShots)
            {
                var oldest = _shots[0];
                foreach (var shot in _shots)
                {
                    if (shot.StartTime < oldest.StartTime)
                        oldest = shot;
                }
                return oldest;
            }

            var created = new Shot { Impact = CreateEffect("Attack impact", _impactSprite) };
            for (int i = 0; i < TrailCount; i++)
                created.Trail[i] = CreateEffect("Shot particle", _brush);

            _shots.Add(created);
            return created;
        }

        private void DrawShot(Shot shot, float now)
        {
            float elapsed = now - shot.StartTime;
            if (elapsed >= ShotTravelTime + ImpactDuration)
            {
                shot.StartTime = float.NegativeInfinity;
                foreach (var particle in shot.Trail)
                    particle.enabled = false;
                shot.Impact.enabled = false;
                return;
            }

            Vector3 direction = shot.Target - shot.Origin;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            var sideways = Vector3.Cross(Vector3.forward, direction.normalized);
            for (int i = 0; i < TrailCount; i++)
            {
                float age = elapsed - i * 0.009f;
                float lifespan = ShotTravelTime + (i == 0 ? 0.013f : 0.048f);
                var particle = shot.Trail[i];
                particle.enabled = age >= 0f && age < lifespan;
                if (!particle.enabled)
                    continue;

                float progress = Mathf.Clamp01(age / ShotTravelTime);
                var position = Vector3.Lerp(shot.Origin, shot.Target, progress);
                float spread = _attackType == BulletType.Fire ? 0.14f : 0.065f;
                position += sideways * ((i % 2 == 0 ? 1f : -1f) * i * spread * progress);
                if (_attackType == BulletType.Water)
                    position += Vector3.up * (4f * progress * (1f - progress) * 0.26f);

                float opacity = (1f - age / lifespan) * (i == 0 ? 1f : 0.78f);
                var tint = _attackType == BulletType.Base && i > 0
                    ? new Color(0.55f, 0.51f, 0.44f)
                    : Color.Lerp(_shotColor, Color.white, i == 0 ? 0.56f : 0.12f);
                Vector2 dimensions = _attackType switch
                {
                    BulletType.Fire => new Vector2(0.46f, 0.24f),
                    BulletType.Water => new Vector2(0.35f, 0.17f),
                    _ => i == 0 ? new Vector2(0.20f, 0.16f) : Vector2.one * 0.29f
                };
                Place(particle, position, dimensions, angle, Fade(tint, opacity));
            }

            shot.Impact.enabled = elapsed >= ShotTravelTime && _impactSprite != null;
            if (shot.Impact.enabled)
            {
                float progress = (elapsed - ShotTravelTime) / ImpactDuration;
                Place(shot.Impact, shot.Target, Vector2.one * Mathf.Lerp(0.72f, 1.36f, progress), 0f,
                    Fade(Color.white, 1f - progress * progress));
            }
        }

        private SpriteRenderer CreateEffect(string name, Sprite sprite)
        {
            var effect = new GameObject(name);
            effect.transform.SetParent(transform, false);
            var renderer = effect.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = _spriteRenderer.sharedMaterial;
            renderer.sortingLayerID = _spriteRenderer.sortingLayerID;
            renderer.sortingOrder = _spriteRenderer.sortingOrder + 5;
            renderer.enabled = false;
            return renderer;
        }

        private Sprite CreateBrush()
        {
            const int size = 32;
            _brushTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Soft shot particle",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var uv = new Vector2((x + 0.5f) / size, (y + 0.5f) / size) * 2f - Vector2.one;
                float alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.23f, 0.98f, uv.magnitude));
                pixels[y * size + x] = Fade(Color.white, alpha);
            }

            _brushTexture.SetPixels(pixels);
            _brushTexture.Apply(false, true);
            return Sprite.Create(_brushTexture, new Rect(0, 0, size, size), Vector2.one * 0.5f,
                size, 0, SpriteMeshType.FullRect);
        }

        private void Place(SpriteRenderer renderer, Vector3 position, Vector2 size, float angle, Color color)
        {
            var effect = renderer.transform;
            effect.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
            effect.localScale = new Vector3(size.x / transform.lossyScale.x, size.y / transform.lossyScale.y, 1f);
            renderer.color = color;
        }

        private static Color Fade(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        public void SetLevel(int level) => _levelText.text = level.ToString();

        public void UpdateSpriteRenderer(Sprite sprite)
        {
            if (sprite == null || sprite == _spriteRenderer.sprite)
                return;

            _spriteRenderer.sprite = sprite;
            RebuildVisualParts();
        }

        private void OnDestroy()
        {
            _baseArt?.Dispose();
            _movingArt?.Dispose();
            Destroy(_brush);
            Destroy(_brushTexture);
        }
    }
}
