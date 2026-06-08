using UnityEngine;

public class PlayerController : MonoBehaviour
{
   private BoardManager m_Board;
   private Vector2Int m_CellPosition;

   public void Spawn(BoardManager boardManager, Vector2Int cell)
   {
       m_Board = boardManager;
       m_CellPosition = cell;
       transform.position = m_Board.CellToWorld(cell);
   }

    void Update()
    {
        Vector2Int newCellPosition = m_CellPosition;
        bool moved = false;
        int moveX = 0;

        if (Input.GetKeyDown(KeyCode.W))
        {
            newCellPosition.y += 1;
            moved = true;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            newCellPosition.y -= 1;
            moved = true;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            newCellPosition.x += 1;
            moved = true;
            moveX = 1;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            newCellPosition.x -= 1;
            moved = true;
            moveX = -1;
        }

        if (moved && m_Board.IsCellPassable(newCellPosition))
        {
            m_CellPosition = newCellPosition;
            transform.position = m_Board.CellToWorld(m_CellPosition);

            if (m_Board.IsCellDamaging(m_CellPosition))
            {
                GameManager.Instance.PlayerHealth--;
            }

            if (m_Board.IsCellFood(m_CellPosition))
            {
                GameManager.Instance.PlayerHealth += 2;
                m_Board.SetTileEaten(m_CellPosition);
            }

            if (m_Board.IsCellSpecial(m_CellPosition))
            {
                GameManager.Instance.PlayerAttack++;
                m_Board.SetSpecialUsed(m_CellPosition);
            }

            if (m_Board.IsCellBoss(m_CellPosition))
            {
                if (GameManager.Instance.PlayerAttack >= 15)
                {
                    GameManager.Instance.LoadScene("WIN");
                    m_Board.SetBossDefeated(m_CellPosition);
                }
                else
                {
                    GameManager.Instance.PlayerHealth -= 5;
                }
            }

            if (moveX != 0)
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * moveX;
                transform.localScale = scale;
            }
        }
    }
}