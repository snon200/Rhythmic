using UnityEngine;

public class AudioLine : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Vector3[] positions;

    private void Awake() => lineRenderer = GetComponent<LineRenderer>();

    private void Start()
    {
        positions = new Vector3[transform.childCount];
        lineRenderer.positionCount = positions.Length;
    }

    private void Update()
    {
        for (int i = 0; i < positions.Length; i++)
        {
            Transform child = transform.GetChild(i);
            positions[i] = new Vector3(child.position.x, child.position.y + (child.localScale.y / 2), 0);
        }

        lineRenderer.SetPositions(positions);
    }
}
