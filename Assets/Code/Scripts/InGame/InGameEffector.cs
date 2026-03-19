using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UsefulAttribute;
using UsefulTools.AutoGenerate;

public class InGameEffector : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    [SerializeField] private TMP_Text _bannerText;

    [SerializeField] private TMP_Text _aboveText;

    [SerializeField] private TMP_Text _belowText;

    [SerializeField] private ResultTextPair[] _resultTextPair;

    [SerializeField]
    private bool useCountDown;

    [Serializable]
    public struct ResultTextPair
    {
        public RuleState State;
        public string AboveText;
        public string BelowText;
        public TMP_FontAsset AboveFont;
        public TMP_FontAsset BelowFont;
    }

    private void Start()
    {
        if (useCountDown)
        {
            SoundManager.Instance.PlaySE(SEType.CountDown);
            CountDown();
        }
    }

    [MethodExecutor("Result")]
    private async void ResultTest()
    {
        UpdateResultText(RuleState.Player1Win, Color.red);
        ShowResult();
        await Task.Delay(3000);
        UpdateResultText(RuleState.Player2Win, Color.blue);
        ShowResult();
        await Task.Delay(3000);
        UpdateResultText(RuleState.Player1Perfect, Color.red);
        ShowResult();
        await Task.Delay(3000);
        UpdateResultText(RuleState.Player2Perfect, Color.blue);
        ShowResult();
        await Task.Delay(3000);
        UpdateResultText(RuleState.Draw, Color.white);
        ShowResult();
    }

    public void UpdateResultText(RuleState resultState, Color textColor)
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
    }

    public void ShowResult()
    {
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

    public void ShowAnyTextAnimation(string text, Color color)
    {
        _bannerText.text = text;
        _bannerText.color = color;
        _animator.SetTrigger("NextTurn");
    }

    public void CountDown()
    {
        _animator.SetTrigger("CountDown");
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