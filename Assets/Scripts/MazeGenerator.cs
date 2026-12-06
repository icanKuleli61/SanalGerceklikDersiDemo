using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public float cellSize = 1.5f;
    public float wallHeight = 2.5f;
    public Material wallMaterial;

private string[] maze =
{
    "####S####",
    "#.......#",
    "#.......#",
    "#.......#",
    "#.......#",
    "#.......#",
    "#.......#",
    "#.......#",
    "####F####"
};

    [ContextMenu("Generate Maze")]
    public void GenerateMaze()
    {
        ClearMaze();

        for (int z = 0; z < maze.Length; z++)
        {
            for (int x = 0; x < maze[z].Length; x++)
            {
                Vector3 position = new Vector3(
                    x * cellSize,
                    wallHeight / 2f,
                    z * cellSize
                );

                if (maze[z][x] == '#')
                {
                    GameObject wall =
                        GameObject.CreatePrimitive(
                            PrimitiveType.Cube);

                    wall.name = "MazeWall";
                    wall.transform.SetParent(transform);
                    wall.transform.localPosition = position;
                    wall.transform.localRotation =
                        Quaternion.identity;

                    wall.transform.localScale =
                        new Vector3(
                            cellSize,
                            wallHeight,
                            cellSize
                        );

                    if (wallMaterial != null)
                    {
                        wall.GetComponent<Renderer>()
                            .sharedMaterial = wallMaterial;
                    }
                }

                if (maze[z][x] == 'S' ||
                    maze[z][x] == 'F')
                {
                    GameObject point = new GameObject(
                        maze[z][x] == 'S'
                        ? "MazeStart"
                        : "MazeFinish"
                    );

                    point.transform.SetParent(transform);

                    point.transform.localPosition =
                        new Vector3(
                            x * cellSize,
                            0,
                            z * cellSize
                        );
                }
            }
        }
    }

    [ContextMenu("Clear Maze")]
    public void ClearMaze()
    {
        for (int i = transform.childCount - 1;
             i >= 0; i--)
        {
            if (Application.isPlaying)
                Destroy(transform.GetChild(i).gameObject);
            else
                DestroyImmediate(
                    transform.GetChild(i).gameObject);
        }
    }
}