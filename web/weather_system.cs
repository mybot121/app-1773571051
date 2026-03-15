
using UnityEngine;

public class WeatherSystem : MonoBehaviour
{
    public Light sun;
    public float daySpeed = 10f;

    void Update()
    {
        sun.transform.Rotate(Vector3.right * daySpeed * Time.deltaTime);
    }
}
