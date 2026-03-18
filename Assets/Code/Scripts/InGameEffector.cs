using UnityEngine;
using UnityEngine.UI;
using UsefulAttribute;

public class InGameEffector : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private Text _nextTurnText;
    
    [MethodExecutor("DebugNextTurn")]
    public void DebugNextTurn()
    {
        ShowWinner(ColorState.Player1, Color.red);
    }
    
    public void ShowWinner(ColorState winner, Color textColor)
    {
        _nextTurnText.text = $"{winner} WIN!";
        _nextTurnText.color = textColor;
        _animator.SetTrigger("ShowWinner");
    }

    public void KnockOut(Color textColor)
    {
        _nextTurnText.text = "KNOCK OUT!";
        _nextTurnText.color = textColor;
        _animator.SetTrigger("KnockOut");
    }

    public void ShowNextTurnAnimation(int turn)
    {
        _nextTurnText.text = $"残り {turn} ターン";
        _animator.SetTrigger("NextTurn");
    }
}