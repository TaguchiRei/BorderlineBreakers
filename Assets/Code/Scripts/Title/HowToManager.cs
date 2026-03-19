using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UsefulTools.AutoGenerate;

public class HowToManager : MonoBehaviour
{
    [SerializeField]
    private PageData[] pages;

    [SerializeField]
    private Image pageImage;

    [SerializeField]
    private TMP_Text pageText;

    [SerializeField]
    private Button nextButton;

    [SerializeField]
    private Button previousButton;

    [SerializeField]
    private Button closeButton;

    [Serializable]
    public struct PageData
    {
        public Sprite Image;

        [TextArea(2, 10)]
        public string Description;
    }

    private int currentPageIndex;

    private void Start()
    {
        if (pages.Length > 0)
        {
            ShowPageAtIndex(0);
        }

        nextButton.onClick.AddListener(NextPage);
        previousButton.onClick.AddListener(PreviousPage);
        closeButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySE(SEType.ButtonClick);
            gameObject.SetActive(false);
        });
        UpdateArrowButtonInteractability();
        gameObject.SetActive(false);
    }

    private void UpdateArrowButtonInteractability()
    {
        nextButton.interactable = currentPageIndex < pages.Length - 1;
        previousButton.interactable = currentPageIndex > 0;
    }

    public void NextPage()
    {
        if (currentPageIndex < pages.Length - 1)
        {
            currentPageIndex++;
            ShowPageAtIndex(currentPageIndex);
        }

        SoundManager.Instance.PlaySE(SEType.ButtonClick);
        UpdateArrowButtonInteractability();
    }

    public void PreviousPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            ShowPageAtIndex(currentPageIndex);
        }

        SoundManager.Instance.PlaySE(SEType.ButtonClick);
        UpdateArrowButtonInteractability();
    }

    public void ShowPageAtIndex(int index)
    {
        if (index >= 0 && index < pages.Length)
        {
            pageImage.sprite = pages[index].Image;
            pageText.text = pages[index].Description;
        }
    }
}