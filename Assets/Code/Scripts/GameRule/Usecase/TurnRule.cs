using System;

[Serializable]
public  class TurnRule : IRule
{
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;
    public void StartGame()
    {
        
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
}