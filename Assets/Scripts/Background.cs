using UnityEngine;

namespace LanternHollow
{
    public class Background : MonoBehaviour
    {
        [SerializeField] private Sprite _sprite;

        private void Awake()
        {
            if (_sprite == null)
            {
                Debug.LogError("Background sprite is not assigned.", this);
                return;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera == null || !mainCamera.orthographic)
            {
                Debug.LogError("Background requires an orthographic main camera.", this);
                return;
            }

            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = _sprite;
            spriteRenderer.color = Color.white;
            spriteRenderer.sortingOrder = -100;

            float visibleWidth = mainCamera.orthographicSize * 2f * mainCamera.aspect;
            float visibleHeight = mainCamera.orthographicSize * 2f;
            float widthScale = visibleWidth / _sprite.bounds.size.x;
            float heightScale = visibleHeight / _sprite.bounds.size.y;
            float scale = Mathf.Max(widthScale, heightScale);

            transform.position = new Vector3(
                mainCamera.transform.position.x,
                mainCamera.transform.position.y,
                0f);
            transform.localScale = Vector3.one * scale;
        }
    }
}
