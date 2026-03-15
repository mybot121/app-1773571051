
using UnityEngine;

public class StoreSystem : MonoBehaviour
{
    public int playerCoins = 1000;

    public void BuyItem(int price)
    {
        if(playerCoins >= price)
        {
            playerCoins -= price;
            Debug.Log("Item purchased");
        }
        else
        {
            Debug.Log("Not enough coins");
        }
    }
}
