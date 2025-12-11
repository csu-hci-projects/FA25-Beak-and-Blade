using UnityEngine;

public class FoodObject : CellObject
{
   public int AmountGranted = 50;
  
   public override void PlayerEntered()
   {
       Destroy(gameObject);
    

       GameManager.Instance.ChangeFood(AmountGranted);
   }
}