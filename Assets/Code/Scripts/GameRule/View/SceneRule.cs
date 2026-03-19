using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UsefulAttribute;
using UsefulTools.AutoGenerate;

public class SceneRule : MonoBehaviour
{
    [SerializeField] private bool _isUp;

    [SerializeField] private InGameEffector _inGameEffector;

    [SerializeReference, SubclassSelector] private IRule[] _rules;

    private Action _updates;

    private async void Start()
    {
        await Task.Delay(TimeSpan.FromSeconds(3));
        foreach (var rule in _rules)
        {
            if (rule is IUpdateRule updateRule)
            {
                _updates += updateRule.Update;
            }

            rule.OnGameEndAction += OnGameEnd;
            
            rule.StartGame((TitleManager.Difficulty)PlayerPrefs.GetInt("SelectedDifficulty"));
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
            SoundManager.Instance.PlayBGM(BGMType.BGM_Result);
        }
    }
}