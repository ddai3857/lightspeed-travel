using UnityEngine;
using UnityEngine.SceneManagement;

public class WallSpawner : MonoBehaviour
{
    public int wallCount = 5;
    public float wallSpacing = 40f;

    public float wallWidth = 10;
    public float wallHeight = 10;
    public float wallThickness = 2f;

    public float blockSize = 4f;

    public float hexagonRadius = 10f;
    public float holeRadius = 5f;

    public Color wallColor = Color.grey;

    public bool deadlyWalls = true;

    private Material wallMaterial;

    void Start()
    {
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Lit"
        );

        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        wallMaterial = new Material(shader);
        wallMaterial.color = wallColor;

        for (int i = 0; i < wallCount; i++)
        {
            CreateWall(i);
        }
    }

    void CreateWall(int wallIndex)
    {
        GameObject wall = new GameObject(
            "Wall " + (wallIndex + 1)
        );

        wall.transform.parent = transform;

        wall.transform.position = transform.position
            + Vector3.right * wallIndex * wallSpacing;

        // Choose two adjacent cannonball paths
        int hole1 = (wallIndex * 2) % 6;
        int hole2 = (hole1 + 1) % 6;

        Vector2 center1 = GetHoleCenter(hole1);
        Vector2 center2 = GetHoleCenter(hole2);

        int rows = Mathf.CeilToInt(wallHeight / blockSize);
        int columns = Mathf.CeilToInt(wallWidth / blockSize);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float y = -wallHeight / 2f
                    + (row + 0.5f) * blockSize;

                float z = -wallWidth / 2f
                    + (col + 0.5f) * blockSize;

                Vector2 point = new Vector2(y, z);

                // Leave holes in the wall
                if (Vector2.Distance(point, center1)
                    < holeRadius)
                {
                    continue;
                }

                if (Vector2.Distance(point, center2)
                    < holeRadius)
                {
                    continue;
                }

                CreateBlock(wall.transform, y, z);
            }
        }
    }

    Vector2 GetHoleCenter(int index)
    {
        float angle = index * 60f * Mathf.Deg2Rad;

        return new Vector2(
            Mathf.Cos(angle) * hexagonRadius,
            Mathf.Sin(angle) * hexagonRadius
        );
    }

    void CreateBlock(Transform wall, float y, float z)
    {
        GameObject block =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        block.name = "Wall Block";
        block.transform.parent = wall;

        block.transform.localPosition =
            new Vector3(0, y, z);

        block.transform.localScale = new Vector3(
            wallThickness,
            blockSize,
            blockSize
        );

        block.GetComponent<Renderer>().sharedMaterial =
            wallMaterial;

        int layer = LayerMask.NameToLayer("Ungrappleable");

        if (layer != -1)
        {
            block.layer = layer;
        }

        if (deadlyWalls)
        {
            block.GetComponent<Collider>().isTrigger = true;
            block.AddComponent<Respawn>();
        }
    }

}