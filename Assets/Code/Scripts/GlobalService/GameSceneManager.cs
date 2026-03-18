using System;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UsefulTools.AutoGenerate;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }
    
    [SerializeField]
    private Image upperPanel;
    
    [SerializeField]
    private Image lowerPanel;
    
    [SerializeField]
    private float fadeDuration = 0.5f;
    
    [SerializeField]
    private Ease fadeInEase = Ease.InSine;
    
    [SerializeField]
    private Ease fadeOutEase = Ease.OutSine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        FadeOut();
    }

    private void FadeOut(Action onComplete = null)
    {
        upperPanel.DOFade(0, fadeDuration).SetEase(fadeOutEase);
        lowerPanel.DOFade(0, fadeDuration).SetEase(fadeOutEase);
        upperPanel.rectTransform.DOAnchorPosX(2000, fadeDuration).SetEase(fadeOutEase);
        lowerPanel.rectTransform.DOAnchorPosX(-2000, fadeDuration).SetEase(fadeOutEase).OnComplete(() =>
        {
            upperPanel.gameObject.SetActive(false);
            lowerPanel.gameObject.SetActive(false);
            onComplete?.Invoke();
        });
    }
    
    private async Task FadeIn(Action onComplete = null)
    {
        upperPanel.gameObject.SetActive(true);
        lowerPanel.gameObject.SetActive(true);
        
        upperPanel.DOFade(1, fadeDuration).SetEase(fadeInEase);
        lowerPanel.DOFade(1, fadeDuration).SetEase(fadeInEase);
        
        upperPanel.rectTransform.DOAnchorPosX(0, fadeDuration).SetEase(fadeInEase);
        lowerPanel.rectTransform.DOAnchorPosX(0, fadeDuration).SetEase(fadeInEase).OnComplete(() =>
        {
            onComplete?.Invoke();
        });
        await Task.Delay(TimeSpan.FromSeconds(fadeDuration));
    }

    public async void LoadScene(InListSceneName sceneName)
    {
        await FadeIn();
        await SceneManager.LoadSceneAsync(sceneName.ToString());
        FadeOut();
        switch (sceneName)
        {
            case InListSceneName.Title:
                SoundManager.Instance.PlayBGM(BGMType.BGM_Title);
                break;
            case InListSceneName.InGame:
                SoundManager.Instance.PlayBGM(BGMType.BGM_InGame);
                break;
        }
    }
}
