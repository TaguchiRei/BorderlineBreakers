using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class CardInstance : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IPointerUpHandler, IDragHandler
{
    [SerializeField]
    private Image cardImage;

    [SerializeField]
    private Image cardBackImage;

    [SerializeField]
    private Text cardText;
    
    [SerializeField]
    private GridLayoutGroup cardPaintArea;

    [SerializeField]
    private GridLayoutGroup fieldGrid;

    [SerializeField]
    private GameObject tilePrefab;

    [Header("表示アニメーションの設定")]
    [SerializeField]
    private float openDuration = 0.6f;

    [SerializeField]
    private Ease openEase = Ease.InOutSine;

    [Header("ホバー時の設定")]
    [SerializeField]
    private Ease hoverEase = Ease.InOutSine;

    [SerializeField]
    private float hoverDuration = 0.25f;

    [SerializeField]
    private float hoverScale = 1.1f;

    [Header("ドラック＆ドロップの設定")]
    [SerializeField]
    private Ease returnEase = Ease.OutBack;

    [SerializeField]
    private float returnDuration = 0.3f;

    private RectTransform _rectTransform;
    private Transform _originalParent;
    private CanvasGroup _canvasGroup;
    private CanvasGroup _cardWindowGroup;
    private Canvas _canvas;
    private CardData _cardData;
    private Image[,] _tiles;
    private Tweener returnTween;
    private int _originalIndex;
    private bool _isDragging;
    private Vector2 _gridEdgePosition;
    
    private List<Vector2> _gridPositions = new List<Vector2>();

    private void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _cardWindowGroup = cardPaintArea.GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        ToggleInteraction(false);
    }

    private void ToggleInteraction(bool enable)
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.blocksRaycasts = enable;
            _canvasGroup.interactable = enable;
        }
    }

    public void Init(CardData cardData, Color color = default)
    {
        _cardData = cardData;
        cardImage.sprite = cardData.CardDesign;
        cardText.text = cardData.CardName;
        var grid = cardData.grid;
        cardPaintArea.constraintCount = grid.width;
        var cardWindow = new Image[grid.width, grid.height];
        
        for (int i = 0; i < grid.width * grid.height; i++)
        {
            var cell = Instantiate(tilePrefab, cardPaintArea.transform);
            int x = i % grid.width;
            int y = i / grid.width;
            cardWindow[x, y] = cell.GetComponent<Image>();
        }

        SetTileColor(cardWindow, cardData, color, Color.clear);
        FlipY();
    }

    /// <summary>
    /// Y軸を中心に180度回転するアニメーションを再生
    /// </summary>
    private void FlipY()
    {
        // 前のTweenをキャンセルして初期状態にリセット
        _rectTransform.DOKill();
        _rectTransform.localEulerAngles = new Vector3(0f, 180f, 0f);

        _rectTransform
            .DORotate(Vector3.zero, openDuration)
            .SetEase(openEase)
            .OnUpdate(() =>
            {
                float y = _rectTransform.localEulerAngles.y;
                cardBackImage.enabled = y > 90f && y < 270f;
            })
            .OnComplete(() =>
                ToggleInteraction(true));
    }

    private static void SetTileColor(Image[,] images, CardData cardData, Color mainColor, Color subColor)
    {
        var grid = cardData.grid;
        for (int i = 0; i < grid.width * grid.height; i++)
        {
            int x = i % grid.width;
            int y = i / grid.width;
            images[x, y].color = grid.Get(x, y) ? mainColor : subColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_isDragging) return;
        transform.DOScale(Vector3.one * hoverScale, hoverDuration).SetEase(hoverEase);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_isDragging) return;
        transform.DOScale(Vector3.one, hoverDuration).SetEase(hoverEase);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isDragging = true;
        // 元の親とインデックスを記憶
        //TODO: カードがドラックされた時、見た目をプレビュー表示に変える
        _canvasGroup.DOFade(0f, 0.1f).SetEase(Ease.InSine);

        _originalParent = transform.parent;
        transform.SetParent(_canvas.transform);

        returnTween?.Kill();
        ToggleInteraction(false);
    }

    private void OnDrawGizmos()
    {
        if (_gridPositions == null) return;
        Gizmos.color = Color.red;
        foreach (var pos in _gridPositions)
        {
            Gizmos.DrawSphere(pos, 25f);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        //TODO: フィールド上にカードが移動された時、プレビューをスナップする


        Vector2 mousePos = Mouse.current.position.ReadValue();
        var results = new List<RaycastResult>();
        var pointerData = new PointerEventData(EventSystem.current)
        {
            position = mousePos,
        };
        
        EventSystem.current.RaycastAll(pointerData, results);
        
        if (results.Count > 0)
        {
            var hasGridTile = results[0].gameObject.TryGetComponent<GridTile>(out var gridTile);
            _cardWindowGroup.alpha = hasGridTile ? 0f : 1f;
        
            if (hasGridTile)
            {
                ServiceLocator.Instance.Get<IBoard>(out var instance);
                _gridPositions = new();
                
                var gridPos = gridTile.GridPosition;
                var allGridPosition = gridTile.transform.parent.GetComponentsInChildren<RectTransform>();
                for (int x = 0; x < _cardData.grid.width; x++)
                {
                    for (int y = 0; y < _cardData.grid.height; y++)
                    {
                        // カードのグリッドでtrueの部分をフィールドのグリッドに重ねる
                        var tileIndex = (gridPos.x + x) + (gridPos.y + y) * instance.GridSize.x;
                        
                        if (!_cardData.grid.Get(x, y)) continue;
                        var boardPos = allGridPosition[gridPos.x + x + (gridPos.y + y) * instance.GridSize.x].anchoredPosition;
                        _gridPositions.Add(boardPos);
                    }
                }
                return;
            }
        }
        _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;
        //TODO: ドロップ先に配置可能かどうかを判定して、配置可能ならドロップ先のGridに移動、配置不可能なら元の位置に戻す
        var paintGroup = cardPaintArea.GetComponent<CanvasGroup>();
        paintGroup.alpha = 1f;
        _canvasGroup.DOFade(1f, 0.1f).SetEase(Ease.InSine);
        transform.DOScale(Vector3.one, hoverDuration).SetEase(hoverEase);
        ReturnToOrigin();
    }

    private void ReturnToOrigin()
    {
        Vector3 targetWorldPos = _originalParent.position;

        returnTween = transform
            .DOMove(targetWorldPos, returnDuration)
            .SetEase(returnEase)
            .OnComplete(() =>
            {
                // アニメーション完了後にGridに戻す
                transform.SetParent(_originalParent);
                ToggleInteraction(true);
            });
    }

    private void OnDestroy()
    {
        returnTween?.Kill();
    }
}