using UnityEngine;
using UnityEngine.UI;
using UsefulTools.AutoGenerate;

public class TitleManager : MonoBehaviour
{
    [SerializeField]
    private CanvasGroup _selectPanel;

    [SerializeField]
    private CanvasGroup _settingPanel;

    [SerializeField]
    private Button _startButton;

    [SerializeField]
    private Button _selectNormalButton;

    [SerializeField]
    private Button _selectHardButton;

    [SerializeField]
    private Button _closeSelectButton;

    [SerializeField]
    private Button _settingButton;

    [SerializeField]
    private Button _closeSettingButton;

    [SerializeField]
    private Button _howToPlayButton;

    private void Start()
    {
        _startButton.onClick.AddListener(OpenSelectPanel);
        _selectNormalButton.onClick.AddListener(() => SelectDifficulty(Difficulty.Normal));
        _selectHardButton.onClick.AddListener(() => SelectDifficulty(Difficulty.Hard));
        _closeSelectButton.onClick.AddListener(CloseSelectPanel);
        _settingButton.onClick.AddListener(() => ToggleSettingPanel(true));
        _closeSettingButton.onClick.AddListener(() => ToggleSettingPanel(false));
        _howToPlayButton.onClick.AddListener(OpenHowToPlay);
    }

    private void SelectDifficulty(Difficulty difficulty)
    {
        PlayerPrefs.SetInt("SelectedDifficulty", (int)difficulty);
        StartGame();
    }

    private void OpenHowToPlay()
    {
        // ここにHow To Playパネルを開く処理を追加
        Debug.Log("Open How To Play Panel");
    }

    public enum Difficulty
    {
        Normal = 0,
        Hard = 1
    }
    
    private void ToggleSettingPanel(bool enable)
    {
        _settingPanel.gameObject.SetActive(enable);
    }

    public void StartGame()
    {
        GameSceneManager.Instance.LoadScene(InListSceneName.InGame);
    }

    public void OpenSelectPanel()
    {
        _selectPanel.gameObject.SetActive(true);
    }

    public void CloseSelectPanel()
    {
        _selectPanel.gameObject.SetActive(false);
    }
}