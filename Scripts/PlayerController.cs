using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    
   private BoardManager m_Board;
   
   public Vector2Int m_CellPosition; 
   public int AttackDamage = 1;         
    public Sprite NormalSprite;          
    public Sprite PowerUpSprite;         
    private SpriteRenderer m_Renderer;   
   private bool m_IsGameOver;


   public Vector2Int Cell 
   { 
       get { return m_CellPosition; } 
   }


   public void Spawn(BoardManager boardManager, Vector2Int cell)
   {
       m_Board = boardManager;
       MoveTo(cell);
   }
  
   public void MoveTo(Vector2Int cell)
   {
       m_CellPosition = cell;
       transform.position = m_Board.CellToWorld(m_CellPosition);
   }
public void Init()
{
   m_IsGameOver = false;
   m_Renderer = GetComponent<SpriteRenderer>();
        AttackDamage = 1; 
        if (NormalSprite != null && m_Renderer != null)
        {
            m_Renderer.sprite = NormalSprite;
        }
}

    private void Update()
    {
        if (m_IsGameOver)
   {
       if (Keyboard.current.enterKey.wasPressedThisFrame)
       {
           GameManager.Instance.StartNewGame();
       }

       return;
   }
        Vector2Int newCellTarget = m_CellPosition;
        bool hasMoved = false;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y += 1;
            hasMoved = true;
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y -= 1;
            hasMoved = true;
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            newCellTarget.x += 1;
            hasMoved = true;
        }
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            newCellTarget.x -= 1;
            hasMoved = true;
        }

        if(hasMoved)
        {

        BoardManager.CellData cellData = m_Board.GetCellData(newCellTarget);

        if(cellData != null && cellData.Passable)
{
   GameManager.Instance.TurnManager.Tick();

   if (cellData.ContainedObject == null)
   {
       MoveTo(newCellTarget);
   }
   else if(cellData.ContainedObject.PlayerWantsToEnter())
   {
       MoveTo(newCellTarget);

       cellData.ContainedObject.PlayerEntered();
   }
}
        }
    }
    public void ActivatePowerUp()
    {

       AttackDamage += 1;
        Debug.Log("Damage upgraded! Now: " + AttackDamage);


        if (m_Renderer != null && PowerUpSprite != null)
        {
            m_Renderer.sprite = PowerUpSprite;
        }
        
        Debug.Log("PowerUp Collected! Damage is now " + AttackDamage);
    }

    public void GameOver()
{
   m_IsGameOver = true;
}

}