using System.Collections;
using UnityEngine;

public class panelAnim : MonoBehaviour
{
    [SerializeField] private Vector2 exitPos;
    [SerializeField] private Vector3 exitRot;
    [SerializeField] private Vector2 exitScale;
    [SerializeField] private float moveTime; //duration of the animation

    private RectTransform rectTransform;
    private bool songListActive = false;
    private MenuScript menuScript;

    private void Awake()
    {
        menuScript = GameObject.Find("Main Camera").GetComponent<MenuScript>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void Enable()
    {
        MenuScript.duringPanelAnim = true;

        rectTransform = GetComponent<RectTransform>();
        StopAllCoroutines();

        StartCoroutine(enablePanel());
    }

    public IEnumerator enablePanel()
    {
        float elapsedTime = 0;

        //check if panel is done moving
        while (elapsedTime <= moveTime || !rectTransform.localPosition.Equals(Vector2.zero) || !rectTransform.localScale.Equals(Vector2.one))
        {
            rectTransform.localPosition = Vector2.Lerp(exitPos, Vector2.zero, elapsedTime / moveTime);
            rectTransform.localRotation = Quaternion.Lerp(rectTransform.localRotation, Quaternion.Euler(0, 0, 0), elapsedTime / moveTime);
            rectTransform.localScale = Vector2.Lerp(rectTransform.localScale, Vector2.one, elapsedTime / moveTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (transform.parent.gameObject.name.Equals("SongListCanvas"))
        {
            menuScript.EnterSongSelect();
            //songListActive = true;
        }

        MenuScript.duringPanelAnim = false;
    }

    public void Disable()
    {
        if (transform.parent.gameObject.name.Equals("SongListCanvas"))
            menuScript.inSongSelect = false;

        StartCoroutine(disablePanel());
    }

    public IEnumerator disablePanel()
    {
        float elapsedTime = 0;

        while (elapsedTime <= moveTime)
        {
            rectTransform.localPosition = Vector2.Lerp(Vector2.zero, exitPos, elapsedTime / moveTime);
            rectTransform.localRotation = Quaternion.Lerp(rectTransform.localRotation, Quaternion.Euler(exitRot.x, exitRot.y, exitRot.z), elapsedTime / moveTime / 8f);
            rectTransform.localScale = Vector2.Lerp(Vector2.one, new Vector2(exitScale.x, exitScale.y), elapsedTime / moveTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.parent.gameObject.SetActive(false);
    }
}