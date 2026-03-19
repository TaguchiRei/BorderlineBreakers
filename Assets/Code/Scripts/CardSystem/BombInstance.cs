using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UsefulTools.AutoGenerate;

/// <summary>
/// ボム
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class BombInstance : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler,
    IDragHandler
{
    [Header("ホバー設定")] [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float hoverDuration = 0.25f;
    [SerializeField] private Ease hoverEase = Ease.InOutSine;

    [Header("ドラッグ中フェード設定")] [SerializeField]
    private float dragAlpha = 0.0f; // ドラッグ中の本体透明度

    [SerializeField] private float fadeDuration = 0.1f;

    [Header("元位置へ戻る設定")] [SerializeField] private float returnDuration = 0.3f;
    [SerializeField] private Ease returnEase = Ease.OutBack;

    public event System.Action OnDropped;
    public event System.Action OnReturned;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;

    private Transform _originalParent;
    private Vector3 _originalLocalPos;
    private Tweener _returnTween;

    private bool _isDragging;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>();
    }

    /// <summary>
    /// 元の親・位置へアニメーションして戻ります。
    /// 外部から強制的に戻したい場合にも呼び出せます。
    /// </summary>
    public void ReturnToOrigin()
    {
        Vector3 targetWorld = _originalParent.TransformPoint(_originalLocalPos);

        _returnTween = transform
            .DOMove(targetWorld, returnDuration)
            .SetEase(returnEase)
            .OnComplete(() =>
            {
                transform.SetParent(_originalParent, worldPositionStays: true);
                _rectTransform.localPosition = _originalLocalPos; // ズレ補正
                ToggleInteraction(true);
                OnReturned?.Invoke();
            });
    }

    private void ToggleInteraction(bool enable)
    {
        _canvasGroup.blocksRaycasts = enable;
        _canvasGroup.interactable = enable;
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

        _originalParent = transform.parent;
        _originalLocalPos = _rectTransform.localPosition;

        transform.SetParent(_canvas.transform, worldPositionStays: true);

        _canvasGroup.DOFade(dragAlpha, fadeDuration).SetEase(Ease.InSine);

        _returnTween?.Kill();
        ToggleInteraction(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.position += (Vector3)(eventData.delta / _canvas.scaleFactor);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;

        bool success = EvaluateDrop(eventData);

        if (success)
        {
            HandleDropSuccess();
        }
        else
        {
            HandleDropFailure(eventData);
        }
    }

    /// <summary>
    /// ドロップ成功かどうかを判定します。
    /// </summary>
    private bool EvaluateDrop(PointerEventData eventData)
    {
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            if (result.gameObject.CompareTag("UI"))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// ドロップ成功時の処理。デフォルトは OnDropped イベントを発火します。
    /// </summary>
    private void HandleDropSuccess()
    {
        _canvasGroup.DOFade(1f, fadeDuration);
        SoundManager.Instance.PlaySE(SEType.UseBomb);
        OnDropped?.Invoke();
        ServiceLocator.Instance.Get(out ITurnManagement turnManagement);
        turnManagement.ClearBoard();
        try
        {
            _returnTween.Kill();
            DOTween.Kill(gameObject);
        }
        finally
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// ドロップ失敗時の処理。デフォルトは元位置へ戻ります。
    /// </summary>
    private void HandleDropFailure(PointerEventData eventData)
    {
        _canvasGroup.DOFade(1f, fadeDuration).SetEase(Ease.InSine);
        transform.DOScale(Vector3.one, hoverDuration).SetEase(hoverEase);

        ReturnToOrigin();
    }

    private void OnDestroy()
    {
        _returnTween?.Kill();
        DOTween.Kill(gameObject);
    }
}