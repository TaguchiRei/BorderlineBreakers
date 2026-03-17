using UnityEngine;
using UnityEngine.UI;

public class GridTile : MonoBehaviour
{
    public Vector2Int GridPosition;
    [SerializeField] private Image image;

    public void ChangeColor(Color color)
    {
        image.color = color;
    }
}