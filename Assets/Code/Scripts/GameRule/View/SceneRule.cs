using System;
using System.Collections.Generic;
using UnityEngine;
using UsefulAttribute;

public class SceneRule : MonoBehaviour
{
    [SerializeField] private bool _isUp;

    [SerializeField] private InGameEffector _inGameEffector;

    [SerializeReference, SubclassSelector] private IRule[] _rules;

    private Action _updates;

    private void Start()
    {
        foreach (var rule in _rules)
        {
            if (rule is IUpdateRule updateRule)
            {
                _updates += updateRule.Update;
            }

            rule.OnGameEndAction += OnGameEnd;

            rule.StartGame();
        }
    }

    private void Update()
    {
        _updates?.Invoke();
    }

    /// <summary>
    /// ゲームが終了したときに呼ばれる。
    /// </summary>
    /// <param name="state"></param>
    private void OnGameEnd(RuleState state)
    {
        List<RuleState> ruleStates = new List<RuleState>();
        foreach (var rule in _rules)
        {
            rule.Stop();
            ruleStates.Add(rule.State);
        }

        var color = state switch
        {
            RuleState.Player1Win or RuleState.Player1Perfect => Color.red,
            RuleState.Player2Win or RuleState.Player2Perfect => Color.blue,
            RuleState.Draw => Color.white,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
        _inGameEffector.UpdateResultText(state, color);
        if (state is RuleState.Player1Perfect or RuleState.Player2Perfect)
        {
            _inGameEffector.KnockOut(Color.black);
        }
        else
        {
            _inGameEffector.ShowResult();
        }
    }

#if UNITY_EDITOR

    [SerializeField] private RuleState _testState;

    [MethodExecutor("TestResult")]
    public void TestResult()
    {
        OnGameEnd(_testState);
    }

    [MethodExecutor("TestRotate")]
    public void Hoge()
    {
        foreach (var rule in _rules)
        {
            if (rule is TurnRule turnRule)
            {
                turnRule.TurnRuleTest();
            }
        }
    }

    [MethodExecutor("TestMoveBorder")]
    public void TestMoveBorder()
    {
        foreach (var rule in _rules)
        {
            if (rule is TurnRule turnRule)
            {
                turnRule.TestMoveBorder(_isUp);
            }
        }
    }
#endif
}