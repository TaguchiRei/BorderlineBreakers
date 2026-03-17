using System;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

[Serializable]
public class BoardSurfaceRule : IRule
{
    public RuleState State { get; private set; }
    public event Action<RuleState> OnGameEndAction;

    [SerializeField] private Vector2Int _gridSize;
    [SerializeField] private GameObject _tilePrefab;
    [SerializeField] private GridLayoutGroup _gridPanel;

    private Image[,] _board;

    /// <summary>
    /// ゲーム開始時に一度だけ呼ぶ
    /// </summary>
    public void StartGame()
    {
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

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Stop()
    {
    }

    private void TurnChange(TurnState state)
    {
        
    }
}