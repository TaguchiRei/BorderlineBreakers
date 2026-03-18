using UnityEngine;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    [SerializeField] private Image _settingPanel;

    public void ToggleSettingPanel(bool enable)
    {
        _settingPanel.gameObject.SetActive(enable);
    }
}
