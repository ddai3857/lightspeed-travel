using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SpiralSpawn : MonoBehaviour
{
    public GameObject prefab;
    public Material ungrappleable;
    public int count = 40;
    public float radius = 3f;
    public float heightStep = 0.3f;
    public float angleStep = 30f;
    public Vector3 objectScale = Vector3.one;

    public float rotationSpeed = 10f;
    public Vector3 rotationAxis = Vector3.right;

    public float deadlyMoveSpeed = 2f;
    public float deadlyMoveHeight = 5f;

    private List<Transform> deadlyObjects = new();
    private List<Vector3> originalPositions = new();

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

            // Every third sphere is deadly
            if ((i + 1) % 3 == 0)
            {
                obj.name = "Deadly Sphere " + (i + 1);

                // Store original position for movement
                deadlyObjects.Add(obj.transform);
                originalPositions.Add(obj.transform.localPosition);

                // Make the sphere red
                foreach (Renderer rend in
                    obj.GetComponentsInChildren<Renderer>())
                {
                    foreach (Material mat in rend.materials)
                    {
                        mat.color = Color.orange;
                    }
                }

                // Make the sphere deadly
                foreach (Collider col in
                    obj.GetComponentsInChildren<Collider>())
                {
                    col.isTrigger = true;

                    int layer = LayerMask.NameToLayer("Ungrappleable");

                    if (layer != -1)
                    {
                        col.gameObject.layer = layer;
                    }

                    if (col.GetComponent<Respawn>() == null)
                    {
                        col.gameObject.AddComponent<Respawn>();
                    }
                }
            }
            else
            {
                obj.name = "Safe Sphere " + (i + 1);
            }
        }
    }

    void Update()
    {
        // Rotate the entire spiral
        transform.Rotate(rotationAxis.normalized,
            rotationSpeed * Time.deltaTime, Space.World);

        // Move deadly spheres up and down
        for (int i = 0; i < deadlyObjects.Count; i++)
        {
            float offset = Mathf.Sin(
                Time.time * deadlyMoveSpeed + i
            ) * deadlyMoveHeight;

            deadlyObjects[i].localPosition =
                originalPositions[i] + Vector3.up * offset;
        }
    }
}