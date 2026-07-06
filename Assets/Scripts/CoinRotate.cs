using UnityEngine;

public class CoinRotate : MonoBehaviour
{
    public float rotationSpeed = 100f;

    private void Update()
    {
        // Loop a constant mathematical rotation over the Y-axis every frame
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}