using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public float shakeDuration = 0f; //How long the object should shake for.

    //Amplitude of the shake. A larger value shakes the camera harder.
    [SerializeField] private float shakeAmount = 0.7f;

    [SerializeField] private float decreaseFactor = 1.0f;

    private Transform camTransform; //Transform of the camera to shake
    private Vector3 originalPos;

    private void Awake() => camTransform = Camera.main.transform;

    private void OnEnable() => originalPos = camTransform.localPosition;

    private void Update()
    {
        if (shakeDuration > 0)
        {
            camTransform.localPosition = originalPos + Random.insideUnitSphere * shakeAmount;

            shakeDuration -= Time.deltaTime * decreaseFactor;
        }
        else
        {
            shakeDuration = 0f;
            camTransform.localPosition = originalPos;
        }
    }
}