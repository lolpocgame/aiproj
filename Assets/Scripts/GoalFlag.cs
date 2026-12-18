using UnityEngine;

namespace LanternHollow
{
    public class GoalFlag : MonoBehaviour
    {
        private static Sprite _flagSprite;

        [SerializeField] private Sprite _sprite;

        private void Awake()
        {
            transform.position = new Vector3(
                Tuning.GoalFlagPositionX,
                Tuning.GoalFlagPositionY,
                0f);

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = _sprite != null ? _sprite : GetFlagSprite();
            spriteRenderer.color = _sprite != null ? Color.white : Color.yellow;
            spriteRenderer.sortingOrder = 1;

            Sprite flagSprite = spriteRenderer.sprite;
            Vector2 visibleSize = SpriteGeometry.GetVisibleBounds(flagSprite).size;
            transform.localScale = new Vector3(
                Tuning.GoalFlagWidth / visibleSize.x,
                Tuning.GoalFlagHeight / visibleSize.y,
                1f);

            BoxCollider2D collider = GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<BoxCollider2D>();
            }

            collider.size = visibleSize;
            collider.offset = Vector2.zero;
            collider.isTrigger = true;
            collider.enabled = true;
        }

        private static Sprite GetFlagSprite()
        {
            if (_flagSprite == null)
            {
                Texture2D texture = Texture2D.whiteTexture;
                _flagSprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    texture.width);
            }

            return _flagSprite;
        }
    }
}
