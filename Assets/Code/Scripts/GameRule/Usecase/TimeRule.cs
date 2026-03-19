using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TimeRule : IUpdateRule
{
    public RuleState State { get; private set; }
    public event Action<RuleState> OnGameEndAction;

    [SerializeField] private float _timeLimit = 20;

    [SerializeField] private float _timeLimitHerd = 5;

    private IUIController _inGameUIController;
    private float _totalTime;
    private bool _isGameEnd;
    private bool _isPause;

    private TitleManager.Difficulty _difficulty;

    public void StartGame(TitleManager.Difficulty difficulty)
    {
        _totalTime = 0;
        _isGameEnd = false;
        _difficulty = difficulty;
        ServiceLocator.Instance.Get(out _inGameUIController);
    }

    public void Pause()
    {
        _isPause = true;
    }

    public void Resume()
    {
        _isPause = false;
    }

    public void Stop()
    {
        _isGameEnd = true;
    }

    public void Update()
    {
        if (_isGameEnd || _isPause)
        {
            return;
        }

        _totalTime += Time.deltaTime;
        if (_difficulty == TitleManager.Difficulty.Normal)
        {
            _inGameUIController?.UpdateTimeLimitBar(1f - _totalTime / _timeLimit);
            if (_totalTime >= _timeLimit)
            {
                State = RuleState.TimeOver;
                Stop();
                OnGameEndAction?.Invoke(State);
            }
        }
        else
        {
            _inGameUIController?.UpdateTimeLimitBar(1f - _totalTime / _timeLimitHerd);
            if (_totalTime >= _timeLimitHerd)
            {
                State = RuleState.TimeOver;
                Stop();
                OnGameEndAction?.Invoke(State);
            }
        }
    }
}