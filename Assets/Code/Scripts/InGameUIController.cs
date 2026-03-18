using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InGameUIController : MonoBehaviour, IUIController
{
    [SerializeField]
    private TMP_Text elapsedTurnText;

    [SerializeField]
    private TMP_Text maxTurnText;

    [SerializeField]
    private TMP_Text borderCountText;

    [SerializeField]
    private Image timeLimitBar;

    private void Start()
    {
        ServiceLocator.Instance.Register<IUIController>(this);
    }

    public void UpdateTurn(int elapsedTurn, int maxTurn)
    {
        elapsedTurnText.text = elapsedTurn.ToString();
        maxTurnText.text = maxTurn.ToString();
    }

    public void UpdateBorderCount(int count)
    {
        borderCountText.text = count.ToString();
    }

    public void UpdateTimeLimitBar(float fillAmount)
    {
        timeLimitBar.fillAmount = fillAmount;
    }
}

public interface IUIController
{
    void UpdateTurn(int elapsedTurn, int maxTurn);
    void UpdateBorderCount(int count);
    void UpdateTimeLimitBar(float fillAmount);
}