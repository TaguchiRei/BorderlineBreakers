using UnityEngine;

public class BackGroundManagement : MonoBehaviour
{
    [SerializeField] private RectTransform self;
    [SerializeField] private RectTransform borderPos;

    void Update()
    {
        self.anchoredPosition = borderPos.anchoredPosition;
    }
}