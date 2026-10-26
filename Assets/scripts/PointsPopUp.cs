using TMPro;
using UnityEngine;

public class PointsPopUp : MonoBehaviour
{
    private void Update()
    {
        if (GetComponent<TextMeshProUGUI>().color.a == 0)
            Destroy(gameObject);
    }
}