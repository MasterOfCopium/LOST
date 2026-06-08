using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;


public class BoardManager : MonoBehaviour
{
    public class CellData
    {
        public bool Passable;
        public bool IsDamaging;
        public bool IsFood;
        public bool IsSpecial;
        public bool IsBoss;
        public bool HasFoodBeenEaten;
        public bool HasSpecialBeenUsed;
        public bool HasBossBeenDefeated;
    }

   private CellData[,] m_BoardData;
   private Tilemap m_Tilemap;
   private Grid m_Grid;
  
    public int Width;
    public int Height;
    public Tile[] GroundTiles;
    public Tile[] WallTiles;
    public Tile[] DamagingWallTiles;
    public Tile[] FoodTiles;
    public Tile[] SpecialTiles;
    public Tile[] BossTiles;

    public int WallCount = 5;
    public int DamagingWallCount = 3;
    public int FoodCount = 3;
    public int SpecialCount = 1;
    public int BossCount = 1;
  
   public GameObject Player;

   public void Init()
   {
       m_Tilemap = GetComponentInChildren<Tilemap>();
       m_Grid = GetComponentInChildren<Grid>();
      
       m_BoardData = new CellData[Width, Height];

       for (int y = 0; y < Height; ++y)
       {
           for(int x = 0; x < Width; ++x)
           {
               Tile tile;
               m_BoardData[x, y] = new CellData();

               if(x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
               {
                   tile = WallTiles[Random.Range(0, WallTiles.Length)];
                   m_BoardData[x, y].Passable = false;
               }
               else
               {
                   tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
                   m_BoardData[x, y].Passable = true;
               }

               m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);
           }
       }

       PlaceRandomObstacles();
   }

   void PlaceRandomObstacles()
   {
       List<Vector2Int> emptyCells = new List<Vector2Int>();
       for (int x = 1; x < Width - 1; x++)
       {
           for (int y = 1; y < Height - 1; y++)
           {
               if (m_BoardData[x, y].Passable && !(x == 1 && y == 1))
               {
                   emptyCells.Add(new Vector2Int(x, y));
               }
           }
       }

       for (int i = 0; i < WallCount && emptyCells.Count > 0; i++)
       {
           int idx = Random.Range(0, emptyCells.Count);
           Vector2Int cell = emptyCells[idx];
           emptyCells.RemoveAt(idx);
           
           Tile tile = WallTiles[Random.Range(0, WallTiles.Length)];
           m_Tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile);
           m_BoardData[cell.x, cell.y].Passable = false;
       }

        for (int i = 0; i < DamagingWallCount && emptyCells.Count > 0; i++)
        {
            int idx = Random.Range(0, emptyCells.Count);
            Vector2Int cell = emptyCells[idx];
            emptyCells.RemoveAt(idx);
            
             Tile tile = DamagingWallTiles[Random.Range(0, DamagingWallTiles.Length)];
             m_Tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile);
             m_BoardData[cell.x, cell.y].Passable = true;
             m_BoardData[cell.x, cell.y].IsDamaging = true;
        }

        for (int i = 0; i < FoodCount && emptyCells.Count > 0; i++)
        {
            int idx = Random.Range(0, emptyCells.Count);
            Vector2Int cell = emptyCells[idx];
            emptyCells.RemoveAt(idx);

            Tile tile = FoodTiles[Random.Range(0, FoodTiles.Length)];
            m_Tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile);
            m_BoardData[cell.x, cell.y].Passable = true;
            m_BoardData[cell.x, cell.y].IsFood = true;
        }

        for (int i = 0; i < SpecialCount && emptyCells.Count > 0; i++)
        {
            int idx = Random.Range(0, emptyCells.Count);
            Vector2Int cell = emptyCells[idx];
            emptyCells.RemoveAt(idx);

            Tile tile = SpecialTiles[Random.Range(0, SpecialTiles.Length)];
            m_Tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile);
            m_BoardData[cell.x, cell.y].Passable = true;
            m_BoardData[cell.x, cell.y].IsSpecial = true;
        }

        for (int i = 0; i < BossCount && emptyCells.Count > 0; i++)
        {
            List<Vector2Int> farCells = new List<Vector2Int>();
            foreach (var c in emptyCells)
            {
                if (c.x >= 25 && c.y >= 25)
                {
                    farCells.Add(c);
                }
            }

            if (farCells.Count == 0) break;

            int idx = Random.Range(0, farCells.Count);
            Vector2Int cell = farCells[idx];
            emptyCells.Remove(cell);

            Tile tile = BossTiles[Random.Range(0, BossTiles.Length)];
            m_Tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), tile);
            m_BoardData[cell.x, cell.y].Passable = true;
            m_BoardData[cell.x, cell.y].IsBoss = true;
        }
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

   public bool IsCellPassable(Vector2Int cellIndex)
   {
       if (cellIndex.x < 0 || cellIndex.x >= Width || cellIndex.y < 0 || cellIndex.y >= Height)
           return false;
       return m_BoardData[cellIndex.x, cellIndex.y].Passable;
   }

    public bool IsCellDamaging(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        return data != null && data.IsDamaging;
    }

    public bool IsCellFood(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        return data != null && data.IsFood && !data.HasFoodBeenEaten;
    }

    public bool IsCellSpecial(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        return data != null && data.IsSpecial && !data.HasSpecialBeenUsed;
    }

    public bool IsCellBoss(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        return data != null && data.IsBoss && !data.HasBossBeenDefeated;
    }

    public void SetTileEaten(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        if (data == null) return;
        data.HasFoodBeenEaten = true;
        Tile tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public void SetSpecialUsed(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        if (data == null) return;
        data.HasSpecialBeenUsed = true;
        Tile tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public void SetBossDefeated(Vector2Int cellIndex)
    {
        var data = GetCellData(cellIndex);
        if (data == null) return;
        data.HasBossBeenDefeated = true;
        Tile tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

   void Start()
   {
       Init();
       Player.GetComponent<PlayerController>().Spawn(this, new Vector2Int(1, 1));
   }
}