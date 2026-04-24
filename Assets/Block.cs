using UnityEngine;

public class Block : MonoBehaviour
{
    [HideInInspector] public int x, y; // Koordinatlar
    [HideInInspector] public int colorType; // Renk indeksi

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Görüntüyü günceller
    public void UpdateVisual(Sprite newSprite)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = newSprite;
    }

    // Tıklandığında GridManager'a haber verir
    private void OnMouseDown()
    {
        if (GridManager.Instance != null)
        {
            GridManager.Instance.OnBlockClick(this);
        }
    }
}