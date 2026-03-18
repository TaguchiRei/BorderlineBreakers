using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TurnRule : IUpdateRule, ITurnManagement
{
    public int DiscardedTiles => _discardedTileCount;

    public TurnState CurrentTurn => _turnState;
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;
    [SerializeField] private int _turnLimit = 15;
    [SerializeField] private int _bombTime = 10;

    [SerializeField] private InputDispatcher _inputDispatcher;
    [SerializeField] private TimeRule _timeRule;
    [SerializeField] private BoardSurfaceRule _boardSurfaceRule;
    [SerializeField] private Color _defaultColor = Color.white;
    [SerializeField] private Color _player1Color = Color.red;
    [SerializeField] private Color _player2Color = Color.blue;
    [SerializeField] private DeckRule _deckRule;

    private TurnState _turnState;
    private int _turnCount;
    private int _discardedTileCount;
    private IUIController _inGameUIController;

    private bool _usedBomb;

    public void StartGame()
    {
        _usedBomb = false;
        _turnCount = 0;
        _turnState = TurnState.Player1;
        _deckRule.Player1Turn = _turnState == TurnState.Player1;
        _boardSurfaceRule.DefaultColor = _defaultColor;
        _boardSurfaceRule.Player1Color = _player1Color;
        _boardSurfaceRule.Player2Color = _player2Color;
        _deckRule.Player1Color = _player1Color;
        _deckRule.Player2Color = _player2Color;

        UpdateUI();

        ServiceLocator.Instance.Register<ITurnManagement>(this);
        ServiceLocator.Instance.Register<IDeckRule>(_deckRule);

        _boardSurfaceRule.Start();
        _deckRule.StartGame();
        _timeRule.OnGameEndAction += OnEndTurn;
        _timeRule.StartGame();
        _deckRule.CanGenerateBomb = true;
        Debug.Log("StartGame");

        _boardSurfaceRule.ChangeColor(new(2, 0), ColorState.Player2);
        _boardSurfaceRule.ChangeColor(new(2, 10), ColorState.Player1);
    }

    public void CountDiscardedTiles()
    {
        _discardedTileCount += 1;
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Stop()
    {
        _timeRule.Stop();
        _deckRule.Stop();
    }

    public void Update()
    {
        _timeRule.Update();
    }

    public void SetCard(List<Vector2Int> positions, int id)
    {
        CardData cardData = _deckRule.GetCardInHand(id);
        ColorState color = _turnState == TurnState.Player1 ? ColorState.Player1 : ColorState.Player2;
        Debug.Log(_turnState == TurnState.Player1 ? "Player 1 turn" : "Player 2 turn");

        _boardSurfaceRule.RegisterPlacedCard(color, cardData, positions);
        _boardSurfaceRule.CheckAndRemoveCards(_deckRule);
        _deckRule.RemoveToDeck(id);
        OnEndTurn();
    }

    public void RemoveDeck(int id)
    {
    }

    public void ClearBoard()
    {
        _usedBomb = true;
        _deckRule.CanGenerateBomb = false;
        _boardSurfaceRule.ClearColor();
        _boardSurfaceRule.ReleaseAllCards(_deckRule);
        OnEndTurn();
    }

    private void OnEndTurn(RuleState state = default)
    {
        if (_turnCount >= _turnLimit)
        {
            var result = _boardSurfaceRule.Result;
            switch (result)
            {
                case 0:
                    OnGameEndAction?.Invoke(RuleState.Draw);
                    return;
                case > 0:
                    OnGameEndAction?.Invoke(RuleState.Player1Win);
                    return;
                case < 0:
                    OnGameEndAction?.Invoke(RuleState.Player2Win);
                    return;
            }
        }

        Debug.Log("End Turn");
        _timeRule.Stop();
        _deckRule.EndTurn();
        _turnCount++;

        if (_turnCount % 3 == 0)
        {
            ColorState dominantPlayer = _boardSurfaceRule.GetMostTouchPlayer();

            bool moved = false;
            if (dominantPlayer == ColorState.Player1)
            {
                // P1優勢 → ボーダーをP2側へ
                moved = _boardSurfaceRule.MoveBorder(true);
            }
            else if (dominantPlayer == ColorState.Player2)
            {
                // P2優勢 → ボーダーをP1側へ
                moved = _boardSurfaceRule.MoveBorder(false);
            }

            if (!moved && dominantPlayer != ColorState.None)
            {
                OnGameEndAction?.Invoke(
                    dominantPlayer == ColorState.Player1
                        ? RuleState.Player1Perfect
                        : RuleState.Player2Perfect
                );
                return;
            }

            _boardSurfaceRule.CheckAndRemoveCards(_deckRule);
        }

        _turnState = (TurnState)(_turnCount % 2);
        _deckRule.Player1Turn = _turnState == TurnState.Player1;
        _boardSurfaceRule.TurnChange(_turnState, OnStartTurn);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_inGameUIController == null)
        {
            ServiceLocator.Instance.Get(out _inGameUIController);
        }

        _inGameUIController.UpdateBorderCount(3 - _turnCount % 3);
        _inGameUIController.UpdateTurn(_turnCount, _turnLimit);
    }

    private void OnStartTurn()
    {
        _timeRule.StartGame();
        _deckRule.OnNextTurn();
    }

#if UNITY_EDITOR
    private int testInt = 0;

    public void TurnRuleTest()
    {
        testInt++;
        _boardSurfaceRule.TurnChange((TurnState)(testInt %= 2));
    }

    public void TestMoveBorder(bool isUp)
    {
        if (!_boardSurfaceRule.MoveBorder(isUp))
        {
            OnGameEndAction?.Invoke(isUp ? RuleState.Player1Perfect : RuleState.Player2Perfect);
        }
    }
#endif
}

public enum TurnState
{
    Player1 = 0,
    Player2 = 1,
}

public interface ITurnManagement
{
    public int DiscardedTiles { get; }

    void SetCard(List<Vector2Int> positions, int id);
    void ClearBoard();
    void CountDiscardedTiles();
    TurnState CurrentTurn { get; }
}