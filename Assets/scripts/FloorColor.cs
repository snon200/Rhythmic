using System.Collections;
using UnityEngine;

public class FloorColor : MonoBehaviour
{
    [SerializeField] private Color32 beatColorChangeAmount;
    [SerializeField] private float idleColorChangeTime;

    private SpriteRenderer spriteRenderer;
    private Color32 idleColorStart;

    private void Awake() => spriteRenderer = GetComponent<SpriteRenderer>();

    private void Start() => StartCoroutine(idleColor());

    //change color idly
    private IEnumerator idleColor()
    {
        Color32 idleColorTarget = new Color32((byte)Random.Range(0, 255), (byte)Random.Range(0, 255), (byte)Random.Range(0, 255), 255);

        float elapsedTime = 0;
        idleColorStart = spriteRenderer.color;
        while (elapsedTime <= idleColorChangeTime)
        {
            spriteRenderer.color = Color32.Lerp(idleColorStart, idleColorTarget, elapsedTime / idleColorChangeTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        StartCoroutine(idleColor());
    }

    //change color on song beat
    public void OnBeat()
    {
        Color32 spriteColor = spriteRenderer.color;

        spriteRenderer.color = new Color32((byte)(spriteColor.r + beatColorChangeAmount.r),
            (byte)(spriteColor.g + beatColorChangeAmount.g), (byte)(spriteColor.b + beatColorChangeAmount.b), 255);
        idleColorStart = new Color32((byte)(idleColorStart.r + beatColorChangeAmount.r),
                    (byte)(idleColorStart.g + beatColorChangeAmount.g), (byte)(idleColorStart.b + beatColorChangeAmount.b), 255);
    }
}