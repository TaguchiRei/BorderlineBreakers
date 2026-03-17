using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UsefulAttribute;

public class SceneRule : MonoBehaviour
{
    [SerializeField] private bool _isUp;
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
        if (state == RuleState.TimeOver)
        {
            List<RuleState> ruleStates = new List<RuleState>();
            foreach (var rule in _rules)
            {
                rule.Stop();
                ruleStates.Add(rule.State);
            }
        }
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
}