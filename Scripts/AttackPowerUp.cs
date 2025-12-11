using UnityEngine;

public class AttackPowerUp : CellObject
{
    public int Cost = 5;


    public override bool PlayerWantsToEnter()
    {

        if (GameManager.Instance.TrySpendSeeds(Cost))
        {

            GameManager.Instance.ShowStatus("Purchased Upgrade!");
            

            GameManager.Instance.PlayerController.ActivatePowerUp();
            

            Destroy(gameObject);
            GameManager.Instance.BoardManager.SetCellTile(m_Cell, null); 
        }
        else
        {

            GameManager.Instance.ShowStatus("Cost: " + Cost + " Seeds!");
        }


        return false;
    }
}