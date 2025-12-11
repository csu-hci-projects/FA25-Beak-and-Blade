using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public CellObject ContainedObject;
    }

    private CellData[,] m_BoardData;
    private Tilemap m_Tilemap;
    private Grid m_Grid;
    private List<Vector2Int> m_EmptyCellsList;

    public int Width;
    public int Height;

    
    [Header("Biome 1 (Levels 1-5)")]
    public Tile[] GroundTiles;
    public Tile[] WallTiles; 
    public Tile WaterTile;
    public WallObject WallPrefab; 
    public WallObject TreeTrunkPrefab;
    public WallObject TreeTopPrefab;

    
    [Header("Biome 2 (Levels 6+)")]
    public Tile[] GroundTiles2;
    public Tile[] WallTiles2; 
    public Tile WaterTile2;
    public WallObject WallPrefab2; 
    public WallObject TreeTrunkPrefab2;
    public WallObject TreeTopPrefab2;

    
    private Tile[] m_ActiveGroundTiles;
    private Tile m_ActiveWaterTile;
    private WallObject m_ActiveWallPrefab;
    private WallObject m_ActiveTreeTrunk;
    private WallObject m_ActiveTreeTop;
    

    [Header("Game Objects")]
    public FoodObject FoodPrefab;
    public ExitCellObject ExitCellPrefab;
    public Enemy EnemyPrefab;
    public AttackPowerUp PowerUpPrefab;

    
    public void Init(int currentLevel)
    {
        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_Grid = GetComponentInChildren<Grid>();
        m_EmptyCellsList = new List<Vector2Int>();

        m_BoardData = new CellData[Width, Height];

       
        if (currentLevel > 5)
        {
            
            m_ActiveGroundTiles = GroundTiles2;
            m_ActiveWaterTile = WaterTile2;
            m_ActiveWallPrefab = WallPrefab2;
            m_ActiveTreeTrunk = TreeTrunkPrefab2;
            m_ActiveTreeTop = TreeTopPrefab2;
        }
        else
        {
            m_ActiveGroundTiles = GroundTiles;
            m_ActiveWaterTile = WaterTile;
            m_ActiveWallPrefab = WallPrefab;
            m_ActiveTreeTrunk = TreeTrunkPrefab;
            m_ActiveTreeTop = TreeTopPrefab;
        }

        Vector2 center = new Vector2(Width / 2f, Height / 2f);

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                Tile tile;
                m_BoardData[x, y] = new CellData();


                float dist = Vector2.Distance(new Vector2(x, y), center);


                float islandRadius = (Width / 3f) + Random.Range(-1.5f, 1.5f);


                if (dist > islandRadius)
                {

                    tile = m_ActiveWaterTile;
                    m_BoardData[x, y].Passable = false;
                }

                else
                {

                    tile = m_ActiveGroundTiles[Random.Range(0, m_ActiveGroundTiles.Length)];
                    m_BoardData[x, y].Passable = true;


                    m_EmptyCellsList.Add(new Vector2Int(x, y));
                }

                m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }


        Vector2Int playerSpawnPoint = new Vector2Int(Width / 2, Height / 2);
        if (m_EmptyCellsList.Contains(playerSpawnPoint))
        {
            m_EmptyCellsList.Remove(playerSpawnPoint);
        }


        if (m_EmptyCellsList.Count > 0)
        {
            int exitIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int endCoord = m_EmptyCellsList[exitIndex];
            m_EmptyCellsList.RemoveAt(exitIndex);
            AddObject(Instantiate(ExitCellPrefab), endCoord);
        }


        GenerateTrees(); 
        GenerateWall();  
        GenerateEnemy(currentLevel);
        GenerateFood();
        GeneratePowerUp();
    }

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width
            || cellIndex.y < 0 || cellIndex.y >= Height)
        {
            return null;
        }

        return m_BoardData[cellIndex.x, cellIndex.y];
    }

    void GenerateFood()
    {
        int foodCount = 15;
        for (int i = 0; i < foodCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) return;
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];

            m_EmptyCellsList.RemoveAt(randomIndex);
            FoodObject newFood = Instantiate(FoodPrefab);
            AddObject(newFood, coord);
        }
    }

    void GenerateEnemy(int level)
    {

        int enemyBoost = level / 2;
        int enemyCount = Random.Range(1, 4) + enemyBoost;


        int healthBoost = level / 2;
        int newHealth = 3 + healthBoost;

        for (int i = 0; i < enemyCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) return;

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];

            m_EmptyCellsList.RemoveAt(randomIndex);

            Enemy newEnemy = Instantiate(EnemyPrefab);


            newEnemy.SetStats(newHealth);

            AddObject(newEnemy, coord);
        }

        Debug.Log("Level " + level + ": Spawning " + enemyCount + " enemies with " + newHealth + " HP.");
    }

    void GenerateWall()
    {
        if (m_EmptyCellsList.Count == 0) return;
        int wallCount = Random.Range(6, 10);
        for (int i = 0; i < wallCount; ++i)
        {
            if (m_EmptyCellsList.Count == 0) return;
            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int coord = m_EmptyCellsList[randomIndex];

            m_EmptyCellsList.RemoveAt(randomIndex);
            

            WallObject newWall = Instantiate(m_ActiveWallPrefab);
            AddObject(newWall, coord);
        }
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    void AddObject(CellObject obj, Vector2Int coord)
    {
        CellData data = m_BoardData[coord.x, coord.y];
        obj.transform.position = CellToWorld(coord);
        data.ContainedObject = obj;
        obj.Init(coord);
    }

    public void Clean()
    {
        if (m_BoardData == null)
            return;

        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                var cellData = m_BoardData[x, y];

                if (cellData.ContainedObject != null)
                {
                    Destroy(cellData.ContainedObject.gameObject);
                }

                SetCellTile(new Vector2Int(x, y), null);
            }
        }
    }

    void GenerateTrees()
    {
        int treeCount = 10; 
        int attempts = 0; 
        int treesPlaced = 0;

        while (treesPlaced < treeCount && attempts < 100)
        {
            attempts++;

            if (m_EmptyCellsList.Count == 0) break;

            int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
            Vector2Int trunkCoord = m_EmptyCellsList[randomIndex];
            Vector2Int topCoord = trunkCoord + Vector2Int.up;

            if (m_EmptyCellsList.Contains(topCoord))
            {
                m_EmptyCellsList.Remove(trunkCoord);
                m_EmptyCellsList.Remove(topCoord);


                WallObject newTrunk = Instantiate(m_ActiveTreeTrunk);
                AddObject(newTrunk, trunkCoord);


                WallObject newTop = Instantiate(m_ActiveTreeTop);
                AddObject(newTop, topCoord);

                treesPlaced++;
            }
        }
    }

    void GeneratePowerUp()
    {
        if (m_EmptyCellsList.Count == 0) return;

        int randomIndex = Random.Range(0, m_EmptyCellsList.Count);
        Vector2Int coord = m_EmptyCellsList[randomIndex];

        m_EmptyCellsList.RemoveAt(randomIndex);

        AttackPowerUp newPowerUp = Instantiate(PowerUpPrefab);
        AddObject(newPowerUp, coord);
    }
}