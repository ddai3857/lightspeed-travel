using System.Collections.Generic;
using System.IO.Pipes;
using UnityEngine;
using UnityEngine.UIElements;

public class HexagonSpawner : MonoBehaviour
{
public GameObject cannonPrefab;
public GameObject cannonballPrefab;

public float radius = 10f;
public float fireInterval = 1.5f;
public float ballSpeed = 15f;
public float ballLifetime = 20f;
public float spawnOffset = 4f;

public Vector3 ballScale = new Vector3(5, 5, 5);
public Vector3 fireDirection = Vector3.right;

private Transform[] cannons = new Transform[6];
private float[] timers = new float[6];

private List<GameObject> balls = new();

void Start()
{
    for (int i = 0; i < 6; i++)
    {
        float angle = i * 60f * Mathf.Deg2Rad;

        float y = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        Vector3 position = transform.position
            + new Vector3(0, y, z);

        GameObject cannon = Instantiate(
            cannonPrefab,
            position,
            Quaternion.LookRotation(fireDirection),
            transform
        );

        cannon.name = "Cannon " + (i + 1);
        cannons[i] = cannon.transform;

        timers[i] = i * fireInterval / 6f;
    }
}

void Update()
{
    // Fire cannonballs
    for (int i = 0; i < 6; i++)
    {
        timers[i] -= Time.deltaTime;

        if (timers[i] <= 0f)
        {
            Fire(i);
            timers[i] = fireInterval;
        }
    }

    // Move cannonballs
    for (int i = balls.Count - 1; i >= 0; i--)
    {
        if (balls[i] == null)
        {
            balls.RemoveAt(i);
            continue;
        }

        balls[i].transform.position +=
            fireDirection.normalized
            * ballSpeed * Time.deltaTime;
    }
}

void Fire(int i)
{
    Vector3 position = cannons[i].position
        + fireDirection.normalized * spawnOffset;

    GameObject ball = Instantiate(
        cannonballPrefab,
        position,
        Quaternion.identity
    );

    ball.name = "Cannonball";
    ball.transform.localScale = ballScale;

    // Disable gravity and physical forces
    Rigidbody rb = ball.GetComponent<Rigidbody>();

    if (rb != null)
    {
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    balls.Add(ball);

    Destroy(ball, ballLifetime);
}
}
