using UnityEngine;

namespace JumpOrDie.Game
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField] private Tile tilePrefab;
        [SerializeField] private int gridSize = 6;
        [SerializeField] private float spacing = 1f;

        private Tile[,] tiles;
        private PlayerController player;
        private bool repairTileDue;

        public int GridSize => gridSize;
        public float Spacing => spacing;
        public Bounds WorldBounds => new Bounds(
            transform.position + Vector3.up * 0.8f,
            new Vector3(gridSize * spacing, 2.4f, gridSize * spacing));
        public Vector3 PlayerPosition => player != null ? player.transform.position : transform.position;

        private void Start()
        {
            GenerateGrid();
            PlacePlayer();
        }

        private void GenerateGrid()
        {
            tiles = new Tile[gridSize, gridSize];
            float offset = (gridSize - 1) * spacing * 0.5f;

            for (int gridX = 0; gridX < gridSize; gridX++)
            {
                for (int gridZ = 0; gridZ < gridSize; gridZ++)
                {
                    Vector3 position = new Vector3(gridX * spacing - offset, 0f, gridZ * spacing - offset);
                    Tile tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                    tile.Initialize(gridX, gridZ);
                    tiles[gridX, gridZ] = tile;
                }
            }
        }

        private void PlacePlayer()
        {
            player = FindObjectOfType<PlayerController>();
            int center = gridSize / 2;

            if (player != null)
            {
                player.Initialize(this, center, center);
            }
        }

        public bool IsInsideGrid(int gridX, int gridZ)
        {
            return gridX >= 0 && gridZ >= 0 && gridX < gridSize && gridZ < gridSize;
        }

        public void RestartGrid()
        {
            if (tiles != null)
            {
                foreach (Tile tile in tiles)
                {
                    if (tile != null)
                    {
                        tile.CancelAndReset();
                        Destroy(tile.gameObject);
                    }
                }
            }

            repairTileDue = false;
            GenerateGrid();
            PlacePlayer();
        }

        public void PlayerLeftTile(int gridX, int gridZ)
        {
            Tile tile = GetTile(gridX, gridZ);
            if (tile != null)
            {
                tile.BeginCracking(GameManager.Instance.CurrentBreakDelay, this);
            }
        }

        public void PlayerLanded(Tile tile)
        {
            if (tile == null || !tile.IsStanding)
            {
                GameManager.Instance.EndGame();
                return;
            }

            GameManager.Instance.AddPoint();
            GameManager.Instance.Effects.PlayDust(PlayerPosition);
            GameManager.Instance.Effects.PlayConfetti(PlayerPosition, 0.6f);
            bool landedOnRepair = tile.IsRepairTile;
            if (landedOnRepair)
            {
                GameManager.Instance.Effects.PlaySparkle(PlayerPosition);
                GameManager.Instance.PlayRepairSound();
                RestoreGrid();
                tile = tiles[tile.GridX, tile.GridZ];
            }

            tile.BeginCracking(GameManager.Instance.CurrentBreakDelay, this);

            if (GameManager.Instance.CurrentScore % GameManager.Instance.RepairEveryJumps == 0)
            {
                repairTileDue = true;
            }

            TryPlaceRepairTile();
        }

        public void TileStartingToFall(Tile tile)
        {
            if (player != null && !player.IsJumping && player.IsStandingOnTile(tile))
            {
                GameManager.Instance.EndGame();
            }
        }

        public void TileFinishedFalling(Tile tile)
        {
            if (tile.IsRepairTile)
            {
                repairTileDue = true;
            }

            TryPlaceRepairTile();
        }

        private void TryPlaceRepairTile()
        {
            if (!repairTileDue || HasRepairTile())
            {
                return;
            }

            Tile candidate = null;
            int candidates = 0;
            foreach (Tile tile in tiles)
            {
                if (tile == null || !tile.IsStanding ||
                    (player != null && player.IsStandingOnTile(tile)))
                {
                    continue;
                }

                candidates++;
                if (Random.Range(0, candidates) == 0)
                {
                    candidate = tile;
                }
            }

            if (candidate != null)
            {
                candidate.SetRepairTile(true);
                repairTileDue = false;
            }
        }

        private bool HasRepairTile()
        {
            foreach (Tile tile in tiles)
            {
                if (tile != null && tile.IsRepairTile && tile.gameObject.activeSelf)
                {
                    return true;
                }
            }

            return false;
        }

        private void RestoreGrid()
        {
            repairTileDue = false;
            foreach (Tile tile in tiles)
            {
                if (tile != null)
                {
                    tile.CancelAndReset();
                }
            }
        }

        public Tile GetTile(int gridX, int gridZ)
        {
            if (!IsInsideGrid(gridX, gridZ))
            {
                return null;
            }

            Tile tile = tiles[gridX, gridZ];
            return tile != null && tile.gameObject.activeSelf && tile.IsStanding ? tile : null;
        }
    }
}
