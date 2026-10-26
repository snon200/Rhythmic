using UnityEngine;

public class ParamCube : MonoBehaviour
{
    [SerializeField] private int band;
    [SerializeField] private float startScale, scaleMultiplier;
    [SerializeField] private bool useBuffer;

    private RectTransform rectTransform;

    private void Awake() => rectTransform = GetComponent<RectTransform>();

    private void Start()
    {
        band = transform.GetSiblingIndex() % AudioSpectrum.freqBands.Length;

        //set size and position for audio wave to fill screen width
        rectTransform.sizeDelta = new Vector2(Screen.width / (transform.parent.childCount - 1), rectTransform.rect.height);
        transform.localPosition = new Vector2((Screen.width / 2) - (transform.GetSiblingIndex() * rectTransform.rect.width), transform.localPosition.y);
    }
    
    private void Update()
    {
        if (useBuffer)
        {
            transform.localScale = new Vector3(transform.localScale.x,
                (AudioSpectrum.bandBuffer[band] * scaleMultiplier) + startScale,
                transform.localScale.z);
        }
        else
        {
            transform.localScale = new Vector3(transform.localScale.x,
                (AudioSpectrum.freqBands[band] * scaleMultiplier) + startScale,
                transform.localScale.z);
        }
    }
}