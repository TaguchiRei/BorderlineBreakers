using System;

[Serializable]
public class TimeRule : IRule
{
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;

    public void StartGame()
    {
        throw new NotImplementedException();
    }

    public void Pause()
    {
        throw new NotImplementedException();
    }

    public void Resume()
    {
        throw new NotImplementedException();
    }

    public void Stop()
    {
        throw new NotImplementedException();
    }
}