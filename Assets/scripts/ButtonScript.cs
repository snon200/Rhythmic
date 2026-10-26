using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonScript : MonoBehaviour
{
    [SerializeField] private GameObject[] objectsToEnable;

    private EventTrigger eventTrigger;

    private void Awake() => eventTrigger = GetComponent<EventTrigger>();

    public void SetActive()
    {
        foreach (GameObject obj in objectsToEnable)
            obj.SetActive(true);

        eventTrigger.enabled = true;
    }

    public void SetInactive()
    {
        foreach (GameObject obj in objectsToEnable)
            obj.SetActive(false);

        eventTrigger.enabled = false;
    }
}