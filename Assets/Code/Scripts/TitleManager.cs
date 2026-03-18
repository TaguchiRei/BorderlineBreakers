using UnityEngine;
using UsefulTools.AutoGenerate;

public class TitleManager : MonoBehaviour
{
    public void StartGame()
    {
        GameSceneManager.Instance.LoadScene(InListSceneName.InGame);
    }
}
