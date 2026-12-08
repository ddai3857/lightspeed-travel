using UnityEngine;
using UnityEngine.UIElements;

public class SpiralSpawn : MonoBehaviour
{
    public GameObject prefab;
    public int count = 40;
    public float radius = 3.0f;
    public float heightStep = 0.3f;
    public float angleStep = 30f;
    public Vector3 objectScale = Vector3.one;

    public float rotationSpeed = 10f;
    public Vector3 rotationAxis = Vector3.right;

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

            GameObject obj = Instantiate(prefab, position,
                Quaternion.identity, transform);

            obj.transform.localScale = objectScale;
        }
    }
    void Update()
    {
        transform.Rotate(rotationAxis.normalized,
            rotationSpeed * Time.deltaTime, Space.World);
    }
}
