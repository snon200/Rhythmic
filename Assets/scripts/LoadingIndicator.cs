using UnityEngine;

public class LoadingIndicator : MonoBehaviour
{
    [Range(0, 359)]
    [SerializeField] private float rotateSpeed = 10f;

    private void Update()
    {
        transform.Rotate(new Vector3(0, 0, -rotateSpeed));
    }
}