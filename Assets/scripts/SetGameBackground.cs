using Coffee.UIExtensions;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SetGameBackground : MonoBehaviour
{
    /// <summary>
    /// leave objectsToDisable disabled when scene starts to avoid stopping coroutines when objects are disabled
    /// </summary>
    [SerializeField] private GameObject[] objectsToDisable;
    [SerializeField] private MonoBehaviour[] scriptsToDisable;

    public static bool set = false;

    private Camera mainCamera;

    private void Awake() => mainCamera = Camera.main;

    private void Start()
    {
        if (SettingsManager.newBackground != null)
        {
            Texture2D tex = new Texture2D(1, 1);
            SettingsManager.newBackground.LoadImageIntoTexture(tex);

            GetComponent<Image>().sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }

        StartCoroutine(SetBackground());
    }

    public void newBackground()
    {
        StartCoroutine(SetBackground());
    }

    private IEnumerator SetBackground()
    {
        yield return new WaitForEndOfFrame();

        foreach (GameObject obj in objectsToDisable)
            obj.SetActive(false);
        foreach (MonoBehaviour obj in scriptsToDisable)
            obj.enabled = false;
        GetComponent<UIEffect>().enabled = true;

        yield return null;

        takeScreenShot();

        yield return null;

        foreach (GameObject obj in objectsToDisable)
            obj.SetActive(true);
        foreach (MonoBehaviour obj in scriptsToDisable)
            obj.enabled = true;
        GetComponent<UIEffect>().enabled = false;

        set = true;
    }

    private void takeScreenShot()
    {
        int resWidth = Screen.width;
        int resHeight = Screen.height;
        RenderTexture rt = new RenderTexture(resWidth, resHeight, 24);
        mainCamera.targetTexture = rt;
        Texture2D _screenShot = new Texture2D(resWidth, resHeight, TextureFormat.RGB24, false);
        mainCamera.Render();
        RenderTexture.active = rt;
        _screenShot.ReadPixels(new Rect(0, 0, resWidth, resHeight), 0, 0);
        _screenShot.Apply();
        mainCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        Sprite tempSprite = Sprite.Create(_screenShot, new Rect(0, 0, resWidth, resHeight), new Vector2(0, 0));
        GetComponent<Image>().sprite = tempSprite;
    }
}