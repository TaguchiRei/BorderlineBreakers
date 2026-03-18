using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UsefulAttribute;
using UsefulTools.AutoGenerate;

public class InGameEffector : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private Text _bannerText;

    [SerializeField]
    private Text _aboveText;

    [SerializeField]
    private Text _belowText;

    [SerializeField]
    private ResultTextPair[] _resultTextPair;

    [Serializable]
    public struct ResultTextPair
    {
        public RuleState State;
        public string AboveText;
        public string BelowText;
        public Font AboveFont;
        public Font BelowFont;
    }

    [MethodExecutor("Result")]
    private async void ResultTest()
    {
        ShowWinner(RuleState.Player1Win, Color.red);
        await Task.Delay(3000);
        ShowWinner(RuleState.Player2Win, Color.blue);
        await Task.Delay(3000);
        ShowWinner(RuleState.Player1Perfect, Color.red);
        await Task.Delay(3000);
        ShowWinner(RuleState.Player2Perfect, Color.blue);
        await Task.Delay(3000);
        ShowWinner(RuleState.Draw, Color.white);
    }

    public void ShowWinner(RuleState resultState, Color textColor)
    {
        var resultData = _resultTextPair.FirstOrDefault(pair => pair.State == resultState);
        _aboveText.text = resultData.AboveText;
        _belowText.text = resultData.BelowText;
        
        if (resultData.AboveFont != null)
        {
            _aboveText.font = resultData.AboveFont;
        }
        if (resultData.BelowFont != null)
        {
            _belowText.font = resultData.BelowFont;
        }
        
        _belowText.color = textColor;
        _animator.SetTrigger("Result");
    }

    public void KnockOut(Color textColor)
    {
        _bannerText.text = "KNOCK OUT!";
        _bannerText.color = textColor;
        _animator.SetTrigger("KnockOut");
    }

    public void ShowNextTurnAnimation(int turn)
    {
        _bannerText.text = $"残り {turn} ターン";
        _animator.SetTrigger("NextTurn");
    }

    public void ReplayButton()
    {
        GameSceneManager.Instance.LoadScene(InListSceneName.InGame);
    }

    public void TitleButton()
    {
        GameSceneManager.Instance.LoadScene(InListSceneName.Title);
    }
}