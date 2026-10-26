using System.Collections;
using UnityEngine;

public class backgroundAnim : MonoBehaviour
{
    [Range(0, 50f)]
    [SerializeField] private float moveAmount;

    [SerializeField] private float moveTime;

    private RectTransform rectTransform;
    private Vector2 startPos;

    private void Awake() => rectTransform = GetComponent<RectTransform>();

    private void Start()
    {
        startPos = rectTransform.localPosition;

        StartCoroutine(MoveBackground());
    }

    private void Update()
    {
    }

    private IEnumerator MoveBackground()
    {
        Vector2 targetPos = new Vector2(startPos.x + Random.Range(-moveAmount, moveAmount), startPos.y + Random.Range(-moveAmount, moveAmount));

        float elapsedTime = 0;
        Vector2 moveFrom = rectTransform.localPosition;

        while (elapsedTime <= moveTime)
        {
            rectTransform.localPosition = Vector2.Lerp(moveFrom, targetPos, elapsedTime / moveTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        StartCoroutine(MoveBackground());
    }
}