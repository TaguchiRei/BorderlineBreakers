using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UsefulAttribute;
using Object = UnityEngine.Object;
using Random = System.Random;

[Serializable]
public class BoardSurfaceRule
{
    public RuleState State { get; private set; }

    [SerializeField] private Vector2Int _gridSize;
    [SerializeField] private GameObject _tilePrefab;
    [SerializeField] private GridLayoutGroup _gridPanel;
    [SerializeField] private Ease _ease = Ease.OutBack;
    [SerializeField] private float _rotateDuration = 0.5f;

    private Image[,] _board;
    private RectTransform _rect;

    /// <summary>
    /// ゲーム開始時に一度だけ呼ぶ
    /// </summary>
    public void Start()
    {
        _rect = _gridPanel.gameObject.GetComponent<RectTransform>();
        _board = new Image[_gridSize.x, _gridSize.y];
        _gridPanel.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridPanel.constraintCount = _gridSize.x;

        for (int y = 0; y < _gridSize.y; y++)
        {
            for (int x = 0; x < _gridSize.x; x++)
            {
                var obj = Object.Instantiate(_tilePrefab, _gridPanel.transform);
                _board[x, y] = obj.GetComponent<Image>();
            }
        }
    }

    private int i = 0;

    [MethodExecutor("TestMethod")]
    private void Test()
    {
        i++;
        i %= 2;
        TurnChange((TurnState)i);
    }

    private void TurnChange(TurnState state)
    {
        Sequence seq = DOTween.Sequence();

        // 半回転
        seq.Join(
            _rect.DOLocalRotate(new Vector3(0, 0, 180f), _rotateDuration, RotateMode.FastBeyond360)
        ).SetEase(_ease);

        // スケールの変化
        seq.Join(
            _rect.DOScale(1.5f, _rotateDuration / 2)
                .SetLoops(2, LoopType.Yoyo)
        ).SetEase(_ease);
    }
}