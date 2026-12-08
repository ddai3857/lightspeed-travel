using UnityEngine;

public class SpiralSpawner : MonoBehaviour
{
    public GameObject prefab;
    public int count = 40;
    public float radius = 3.0f;
    public float heightStep = 0.3f;
    public float angleStep = 30f;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;

            float x = i * heightStep;
            float y = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            Vector3 position = transform.position
                + new Vector3(x, y, z);

            Instantiate(prefab, position,
                Quaternion.identity, transform);
        }
    }
}
