using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class TileEffect : MonoBehaviour
{
    [SerializeField] private AnimationCurve _yCurve;
    [SerializeField] private GameObject _parent;
    [SerializeField] private RectTransform _tilePrefab;
    [SerializeField] private float _dulation;
    [SerializeField] private float _xMovement = 20;

    private List<Tween> _tween;

    private void Awake()
    {
        _tween = new List<Tween>();
        ServiceLocator.Instance.Register(this);
    }

    public void PlayEffect(Vector2 worldPosition)
    {
        var rect = Instantiate(_tilePrefab, _parent.transform);

        RectTransform parentRect = _parent.GetComponent<RectTransform>();

        // ワールド座標 → スクリーン座標
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, worldPosition);

        // スクリーン座標 → 親のローカル座標
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPos,
            null,
            out Vector2 localPos
        );

        rect.anchoredPosition = localPos;

        float targetX = localPos.x + Random.Range(-_xMovement, _xMovement);
        float targetY = localPos.y - 500;

        Sequence seq = DOTween.Sequence();

        seq.Join(
            rect.DOAnchorPos(
                new Vector2(targetX, targetY),
                _dulation
            ).SetEase(_yCurve)
        );

        var canvasGroup = rect.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = rect.gameObject.AddComponent<CanvasGroup>();

        seq.Join(
            canvasGroup.DOFade(0f, _dulation)
        );

        seq.OnComplete(() => { Destroy(rect.gameObject); });
    }


    private void OnDestroy()
    {
        foreach (var tween in _tween)
        {
            tween?.Kill();
        }
    }
}