using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class TurnRule : IUpdateRule, ITurnManagement
{
    public int DiscardedTiles => _player1DiscardedCount + _player2DiscardedCount;

    public TurnState CurrentTurn => _turnState;
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;

    [Header("Normalモード")]
    [SerializeField]
    private int _turnLimit = 15;

    [SerializeField]
    private int _specialCount = 15;

    [Header("Herdモード")]
    [SerializeField]
    private int _turnLimitHerd = 30;

    [SerializeField]
    private int _specialCountHerd = 10;

    [SerializeField]
    private InputDispatcher _inputDispatcher;

    [SerializeField]
    private TimeRule _timeRule;

    [SerializeField]
    private BoardSurfaceRule _boardSurfaceRule;

    [SerializeField]
    private Color _defaultColor = Color.white;

    [SerializeField]
    private Color _player1Color = Color.red;

    [SerializeField]
    private Color _player2Color = Color.blue;

    [SerializeField]
    private DeckRule _deckRule;

    [SerializeField]
    private InGameEffector _inGameEffector;

    private TurnState _turnState;
    private int _turnCount;
    private int _player1DiscardedCount;
    private int _player2DiscardedCount;

    private int _player1NearDiscarded;
    private int _player2NearDiscarded;

    private int _inGameTurnLimit;
    private int _inGameSpecialCount;

    private IUIController _inGameUIController;
    private TitleManager.Difficulty _difficulty;

    public void StartGame(TitleManager.Difficulty difficulty)
    {
        _difficulty = difficulty;
        _turnCount = 0;
        _turnState = TurnState.Player1;
        _deckRule.Player1Turn = _turnState == TurnState.Player1;
        _boardSurfaceRule.DefaultColor = _defaultColor;
        _boardSurfaceRule.Player1Color = _player1Color;
        _boardSurfaceRule.Player2Color = _player2Color;
        _deckRule.Player1Color = _player1Color;
        _deckRule.Player2Color = _player2Color;
        _inGameTurnLimit = difficulty == TitleManager.Difficulty.Normal ? _turnLimit : _turnLimitHerd;
        _inGameSpecialCount = difficulty == TitleManager.Difficulty.Normal ? _specialCount : _specialCountHerd;
        UpdateUI();

        ServiceLocator.Instance.Register<ITurnManagement>(this);
        ServiceLocator.Instance.Register<IDeckRule>(_deckRule);

        _boardSurfaceRule.Start();
        _deckRule.StartGame(difficulty);
        _timeRule.OnGameEndAction += OnEndTurn;
        _timeRule.StartGame(difficulty);
        _deckRule.CanGenerateBomb = true;
        Debug.Log("StartGame");

        _boardSurfaceRule.ChangeColor(new(2, 0), ColorState.Player2);
        _boardSurfaceRule.ChangeColor(new(2, 10), ColorState.Player1);
    }

    public void CountDiscardedTiles()
    {
        if (_turnState == TurnState.Player1)
        {
            _player1DiscardedCount++;
            _player1NearDiscarded++;
        }
        else
        {
            _player2DiscardedCount++;
            _player2NearDiscarded++;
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
        _timeRule.Stop();
        _deckRule.Stop();
    }

    public void Update()
    {
        _boardSurfaceRule.ChangeColor(new(2, 0), ColorState.Player2);
        _boardSurfaceRule.ChangeColor(new(2, 10), ColorState.Player1);
        _timeRule.Update();
        _inGameUIController.UpdateRemainTileCount(Mathf.Max(_inGameSpecialCount - DiscardedTiles, 0));

        var counts = _boardSurfaceRule.GetBorderColorCount();
        var redPower = counts.Item1 + _player1DiscardedCount / 2;
        var bluePower = counts.Item2 + _player2DiscardedCount / 2;

        float ratio;
        if (redPower > 0)
        {
            ratio = (float)redPower / (redPower + bluePower);
        }
        else if (bluePower > 0)
        {
            // blueのみ
            ratio = 0f;
        }
        else
        {
            // 両者0のとき
            ratio = 0.5f;
        }
        
        _inGameUIController.UpdateColorBar(ratio);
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

    public void ClearBoard()
    {
        _deckRule.CanGenerateBomb = false;
        if (_turnState == TurnState.Player1)
        {
            _player1DiscardedCount += _boardSurfaceRule.ClearColor();
        }
        else
        {
            _player2DiscardedCount += _boardSurfaceRule.ClearColor();
        }

        _boardSurfaceRule.ReleaseAllCards(_deckRule);
        OnEndTurn();
        _boardSurfaceRule.ChangeColor(new(2, 0), ColorState.Player2);
        _boardSurfaceRule.ChangeColor(new(2, 10), ColorState.Player1);
    }

    private void OnEndTurn(RuleState state = default)
    {
        _boardSurfaceRule.ChangeColor(new(2, 0), ColorState.Player2);
        _boardSurfaceRule.ChangeColor(new(2, 10), ColorState.Player1);
        Sequence seq = DOTween.Sequence();

        if (DiscardedTiles >= _inGameSpecialCount)
        {
            seq.AppendCallback(() => ShowSpecialSeq(seq));
            seq.AppendInterval(2.5f);
            _player1DiscardedCount = 0;
            _player2DiscardedCount = 0;
        }

        if (_turnCount >= _inGameTurnLimit)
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
            ColorState dominantPlayer = _boardSurfaceRule.GetMostTouchPlayer(
                _player1NearDiscarded, _player2NearDiscarded);

            _player1NearDiscarded = 0;
            _player2NearDiscarded = 0;

            bool moved = false;
            if (dominantPlayer == ColorState.Player1)
            {
                for (int i = 0; i < _boardSurfaceRule.NextBorderMoveBonus; i++)
                {
                    if (!_boardSurfaceRule.MoveBorder(true, ref seq)) break;
                    moved = true;
                }

                if (_boardSurfaceRule.NextBorderMoveBonus < 0)
                {
                    if (_boardSurfaceRule.MoveBorder(false, ref seq))
                        moved = true;
                }
            }
            else if (dominantPlayer == ColorState.Player2)
            {
                for (int i = 0; i < _boardSurfaceRule.NextBorderMoveBonus; i++)
                {
                    if (!_boardSurfaceRule.MoveBorder(false, ref seq)) break;
                    moved = true;
                }

                if (_boardSurfaceRule.NextBorderMoveBonus < 0)
                {
                    if (_boardSurfaceRule.MoveBorder(true, ref seq))
                        moved = true;
                }
            }

            _boardSurfaceRule.NextBorderMoveBonus = 1;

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
        _boardSurfaceRule.TurnChange(_turnState, seq, OnStartTurn);
        UpdateUI();
    }

    private void ShowSpecialSeq(Sequence parentSeq)
    {
        const int A_MAX = 6;
        int a = Random.Range(0, A_MAX);
        string text = string.Empty;
        Color color = default;

        if (_boardSurfaceRule.BorderOriginHeight == 1 ||
            _boardSurfaceRule.BorderOriginHeight == _boardSurfaceRule.GridSize.y - 2)
        {
            if (a > A_MAX / 2)
            {
                text = "九死に一生を得る";
                color = Color.gold;
                bool up = _boardSurfaceRule.BorderOrigin > 0;
                for (int i = 0; i < math.abs(_boardSurfaceRule.BorderOrigin); i++)
                {
                    _boardSurfaceRule.MoveBorder(up, ref parentSeq);
                    parentSeq.AppendInterval(0.2f);
                }
            }

            return;
        }

        switch (a)
        {
            case 0:
                // 相手の最前列1行を全消去
                ColorState opponent = _turnState == TurnState.Player1 ? ColorState.Player2 : ColorState.Player1;
                _boardSurfaceRule.ClearFrontLines(opponent, 1);
                text = "相手の最前列マスが消えた！";
                color = Color.yellow;
                break;
            case 1:
                // 次のボーダーライン進行数が２になる
                _boardSurfaceRule.NextBorderMoveBonus = 3;
                text = "今が好期！";
                color = Color.red;
                break;
            case 2:
                // 自身の最前列1行を半分消去（左右ランダム）
                ColorState self = _turnState == TurnState.Player1 ? ColorState.Player1 : ColorState.Player2;
                bool clearRight = Random.Range(0, 2) == 0;
                _boardSurfaceRule.ClearFrontLines(self, 1, halfClear: true, clearRight: clearRight);
                text = "自分の最前列マスが消えた！";
                color = Color.red;
                break;
            case 3:
                // 次のターンのプレイヤーの手札枚数を半減
                _deckRule.NextTurnHalfHand = true;
                text = "相手はうっかり手札を落とした!";
                color = Color.green;
                break;
            case 4:
                // 次のボーダーライン進行数が-1になる（ペナルティ）
                _boardSurfaceRule.NextBorderMoveBonus = -1;
                text = "一歩進んで二歩下がる";
                color = Color.red;
                break;
            case 5:
                switch (_boardSurfaceRule.BorderOrigin)
                {
                    case 0:
                        text = "何も起こらなかった・・・";
                        color = Color.green;
                        break;
                    case > 0:
                        text = "形勢逆転";
                        color = Color.blue;
                        for (int i = 0; i < 2; i++)
                        {
                            for (int j = 0; j < 2; j++)
                            {
                                _boardSurfaceRule.MoveBorder(false, ref parentSeq);
                            }
                        }

                        break;
                    case < 0:
                        text = "盛者必滅";
                        color = Color.red;
                        for (int i = 0; i < 2; i++)
                        {
                            Sequence seq = DOTween.Sequence();
                            for (int j = 0; j < 2; j++)
                            {
                                _boardSurfaceRule.MoveBorder(true, ref parentSeq);
                            }
                        }

                        break;
                }

                break;

            default:
                _boardSurfaceRule.NextBorderMoveBonus = 2;
                text = "士気上昇";
                color = Color.black;
                break;
        }

        _inGameEffector.ShowAnyTextAnimation(text, color);
    }

    private void UpdateUI()
    {
        if (_inGameUIController == null)
        {
            ServiceLocator.Instance.Get(out _inGameUIController);
        }

        _inGameUIController.UpdateBorderCount(3 - _turnCount % 3);
        _inGameUIController.UpdateTurn(_turnCount, _inGameTurnLimit);
    }

    private void OnStartTurn()
    {
        _timeRule.StartGame(_difficulty);
        _deckRule.OnNextTurn();
    }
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