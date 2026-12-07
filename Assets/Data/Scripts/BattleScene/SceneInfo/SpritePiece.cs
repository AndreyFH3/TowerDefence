using UnityEngine;

namespace Levels.Game
{
    internal sealed class SpritePiece
    {
        private readonly Sprite _sprite;
        public SpriteRenderer Renderer { get; }
        public Transform Transform => Renderer.transform;

        public SpritePiece(SpriteRenderer source, Rect region, Vector2 pivot, string name)
        {
            var sprite = source.sprite;
            var rect = sprite.rect;
            var pixels = new Rect(
                Mathf.Round(region.x * rect.width), Mathf.Round(region.y * rect.height),
                Mathf.Round(region.xMax * rect.width) - Mathf.Round(region.x * rect.width),
                Mathf.Round(region.yMax * rect.height) - Mathf.Round(region.y * rect.height));
            var anchor = pixels.position + Vector2.Scale(pixels.size, pivot);
            pixels.position += rect.position;
            _sprite = Sprite.Create(sprite.texture, pixels, pivot, sprite.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            _sprite.name = name;

            var piece = new GameObject(name);
            piece.transform.SetParent(source.transform, false);
            piece.transform.localPosition = (anchor - sprite.pivot) / sprite.pixelsPerUnit;
            Renderer = piece.AddComponent<SpriteRenderer>();
            Renderer.sprite = _sprite;
            Renderer.sharedMaterial = source.sharedMaterial;
            Renderer.sortingLayerID = source.sortingLayerID;
            Renderer.sortingOrder = source.sortingOrder;
            Renderer.color = source.color;
        }

        public void Dispose()
        {
            if (Renderer != null)
                Object.Destroy(Renderer.gameObject);
            Object.Destroy(_sprite);
        }
    }
}
