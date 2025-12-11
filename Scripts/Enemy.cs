using UnityEngine;


public class Enemy : CellObject
{
    public void SetStats(int maxHealth)
    {
        Health = maxHealth;
        m_CurrentHealth = maxHealth;
    }

    public int Health = 3;

    public int AttackDamage = 3; 
    public int SeedsDropAmount = 5;

    private int m_CurrentHealth;
    private SpriteRenderer m_Renderer;

    private void Awake()
    {
        GameManager.Instance.TurnManager.OnTick += TurnHappened;
        m_Renderer = GetComponent<SpriteRenderer>(); 
    }


    private void OnDestroy()
    {

        if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
        {
             GameManager.Instance.TurnManager.OnTick -= TurnHappened;
        }
    }


    public override void Init(Vector2Int coord)
    {
        base.Init(coord); 
        m_CurrentHealth = Health;
    }

 
    public override bool PlayerWantsToEnter()
    {
        m_CurrentHealth -= GameManager.Instance.PlayerController.AttackDamage;
        

        if (m_Renderer != null) StartCoroutine(FlashRed());

        Debug.Log($"Enemy at {m_Cell} hit! Health remaining: {m_CurrentHealth}");
        
        if (m_CurrentHealth <= 0)
        {
            GameManager.Instance.AddSeeds(SeedsDropAmount);
            GameManager.Instance.BoardManager.GetCellData(m_Cell).ContainedObject = null;
            Destroy(gameObject);
        }
        
        return false;
    }
    private System.Collections.IEnumerator FlashRed()
    {
        Color originalColor = m_Renderer.color;
        m_Renderer.color = Color.red;       
        yield return new WaitForSeconds(0.1f); 
        m_Renderer.color = originalColor;   
    }


    bool MoveTo(Vector2Int coord)
    {
        var board = GameManager.Instance.BoardManager;
        var targetCell = board.GetCellData(coord);


        if (targetCell == null || !targetCell.Passable || targetCell.ContainedObject != null)
        {
            return false;
        }


        var currentCell = board.GetCellData(m_Cell);
        if (currentCell != null)
        {
            currentCell.ContainedObject = null;
        }


        targetCell.ContainedObject = this;
        

        m_Cell = coord;
        transform.position = board.CellToWorld(coord);
        
        return true;
    }


    void TurnHappened()
    {

        var playerCell = GameManager.Instance.PlayerController.Cell;
        
 
        int xDist = playerCell.x - m_Cell.x;
        int yDist = playerCell.y - m_Cell.y;
        int absXDist = Mathf.Abs(xDist);
        int absYDist = Mathf.Abs(yDist);

  
        if ((absXDist == 0 && absYDist == 1) || (absYDist == 0 && absXDist == 1))
        {

            Debug.Log("Enemy attacked player!");
            GameManager.Instance.ChangeHealth(-AttackDamage);
        }
        else
        {

            if (absXDist > absYDist)
            {
                if (!TryMoveInX(xDist))
                {
                    
                    TryMoveInY(yDist);
                }
            }
            else
            {
                if (!TryMoveInY(yDist))
                {
                    
                    TryMoveInX(xDist);
                }
            }
        }
    }

    
    bool TryMoveInX(int xDist)
    {
        
        if (xDist > 0)
        {
            return MoveTo(m_Cell + Vector2Int.right);
        }
        else if (xDist < 0)
        {
            return MoveTo(m_Cell + Vector2Int.left);
        }
        return false; 
    }

    
    bool TryMoveInY(int yDist)
    {

        if (yDist > 0)
        {
            return MoveTo(m_Cell + Vector2Int.up);
        }
        else if (yDist < 0)
        {
            return MoveTo(m_Cell + Vector2Int.down);
        }
        return false; 
    }
}