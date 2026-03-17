using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ターン全体の処理を纏めるクラス
/// </summary>
[Serializable]
public class TurnRule : IUpdateRule, ITurnManagement
{
    public TurnState CurrentTurn => _turnState;
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;
    [SerializeField] private int _turnLimit = 15;

    [SerializeField] private InputDispatcher _inputDispatcher;

    [SerializeField] private TimeRule _timeRule;
    [SerializeField] private BoardSurfaceRule _boardSurfaceRule;
    [SerializeField] private Color _defaultColor = Color.white;
    [SerializeField] private Color _player1Color = Color.red;
    [SerializeField] private Color _player2Color = Color.blue;

    [SerializeField] private DeckRule _deckRule;

    private TurnState _turnState;
    private int _turnCount;

    public void StartGame()
    {
        _turnCount = 0;
        _turnState = TurnState.Player1;
        _deckRule.Player1Turn = _turnState == TurnState.Player1;
        _boardSurfaceRule.DefaultColor = _defaultColor;
        _boardSurfaceRule.Player1Color = _player1Color;
        _boardSurfaceRule.Player2Color = _player2Color;
        _deckRule.Player1Color = _player1Color;
        _deckRule.Player2Color = _player2Color;

        ServiceLocator.Instance.Register<ITurnManagement>(this);
        ServiceLocator.Instance.Register<IDeckRule>(_deckRule);

        //開始演出を入れるならここから下を分離する
        _boardSurfaceRule.Start();
        _deckRule.StartGame();
        _timeRule.OnGameEndAction += OnEndTurn;
        _timeRule.StartGame();
        //初期盤面
        _boardSurfaceRule.ChangeColor(new(2, 0), ColorState.Player2);
        _boardSurfaceRule.ChangeColor(new(2, 10), ColorState.Player1);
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

    public void Update()
    {
        _timeRule.Update();
    }

    public void SetCard(List<Vector2Int> positions, int id)
    {
        // 設置されたカードの情報を取得
        CardData cardData = _deckRule.GetCardInHand(id);

        ColorState color;
        if (_turnState == TurnState.Player1)
        {
            color = ColorState.Player1;
            Debug.Log("Player 1 turn");
        }
        else
        {
            color = ColorState.Player2;
            Debug.Log("Player 2 turn");
        }

        // ボードの状態を更新
        foreach (var gridPos in positions)
        {
            _boardSurfaceRule.ChangeColor(gridPos, color);
        }

        // カードを管理リストに登録
        _boardSurfaceRule.RegisterPlacedCard(color, cardData, positions);

        // デッキから削除
        _deckRule.RemoveToDeck(id);

        OnEndTurn();
    }

    public void RemoveDeck(int id)
    {
        
    }

    public void ClearBoard()
    {
        _boardSurfaceRule.ClearColor();
    }

    //ターンが終了した時に実行する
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

        // 一往復(2ターン)終了ごとにボーダー移動とカード除去を行う
        if (_turnCount % 2 == 0)
        {
            // ボーダーライン上の占有状態を確認して移動
            ColorState dominantPlayer = _boardSurfaceRule.GetMostTouchPlayer();
            if (dominantPlayer == ColorState.Player1)
            {
                _boardSurfaceRule.MoveBorder(true); // P1側から遠ざける (Y+方向)
            }
            else if (dominantPlayer == ColorState.Player2)
            {
                _boardSurfaceRule.MoveBorder(false); // P2側から遠ざける (Y-方向)
            }

            // 条件を満たしたカードをデッキに戻す
            _boardSurfaceRule.CheckAndRemoveCards(_deckRule);
        }

        _turnState = (TurnState)(_turnCount % 2);
        _deckRule.Player1Turn = _turnState == TurnState.Player1;

        _boardSurfaceRule.TurnChange(_turnState, OnStartTurn);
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
    void SetCard(List<Vector2Int> positions, int id);

    void ClearBoard();

    TurnState CurrentTurn { get; }
}