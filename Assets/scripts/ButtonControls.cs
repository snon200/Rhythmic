using UnityEngine;

public class ButtonControls : MonoBehaviour
{
    [SerializeField] private GameObject[] buttonControls;

    private void Start()
    {
        foreach (GameObject button in buttonControls)
            button.SetActive(SettingsManager.data.buttonControls);
    }
}
