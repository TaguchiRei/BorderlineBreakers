using UnityEngine;
using UnityEngine.UI;

public class GridTile : MonoBehaviour
{
    public Vector2Int GridPosition;
    [SerializeField] private Image image;
    [SerializeField] private Image previewImage;

    public void ChangeColor(Color color)
    {
        image.color = color;
    }
    
    public void TogglePreview(bool enable, Color color)
    {
        previewImage.gameObject.SetActive(enable);
        previewImage.color = color;
    }
}