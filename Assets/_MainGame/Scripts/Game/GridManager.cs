using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    public GameObject tilePrefab;
    public GameObject playerPrefab;
    public Material matIdle, matWarning, matRepair;
    public int gridSize = 5;
    public float spacing = 1.0f;

    private FloorTile[,] grid;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        GenerateGrid();
        SpawnPlayer();
    }

    private void GenerateGrid()
    {
        grid = new FloorTile[gridSize, gridSize];
        float offset = (gridSize - 1) * spacing * 0.5f;

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 pos = new Vector3(x * spacing - offset, 0, z * spacing - offset);
                GameObject obj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                FloorTile tile = obj.GetComponent<FloorTile>();
                tile.Init(x, z, matIdle, matWarning, matRepair);
                grid[x, z] = tile;
            }
        }
    }

    private void SpawnPlayer()
    {
        int mid = gridSize / 2;
        FloorTile startTile = GetTile(mid, mid);
        if (startTile != null && playerPrefab != null)
        {
            GameObject p = Instantiate(playerPrefab, startTile.transform.position + Vector3.up * 0.45f, Quaternion.identity);
            p.GetComponent<PlayerController>().Init(mid, mid);
        }
    }

    public FloorTile GetTile(int x, int z)
    {
        if (x < 0 || z < 0 || x >= gridSize || z >= gridSize) return null;
        return grid[x, z];
    }

    public void RepairRandomTiles(int count)
    {
        List<FloorTile> broken = new List<FloorTile>();
        foreach (var tile in grid)
            if (!tile.isAvailable) broken.Add(tile);

        for (int i = 0; i < count && broken.Count > 0; i++)
        {
            int idx = Random.Range(0, broken.Count);
            broken[idx].RespawnTile(true);
            broken.RemoveAt(idx);
        }
    }

    public void PulseShrinkGrid() => StartCoroutine(ShrinkPulseRoutine());

    private IEnumerator ShrinkPulseRoutine()
    {
        Vector3 baseScale = Vector3.one;
        Vector3 smallScale = new Vector3(0.92f, 1f, 0.92f);
        float t = 0f;
        while (t < 1f) { t += Time.deltaTime * 4f; transform.localScale = Vector3.Lerp(baseScale, smallScale, t); yield return null; }
        t = 0f;
        while (t < 1f) { t += Time.deltaTime * 4f; transform.localScale = Vector3.Lerp(smallScale, baseScale, t); yield return null; }
    }
}
