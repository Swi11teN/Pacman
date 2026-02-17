using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int coins = 0;
    public TMP_Text coinText;
    public GameObject gameOverScreen;
    public GameObject winScreen;
    public List<GameObject> allCoins;

    // Start is called before the first frame update
    void Start()
    {
        GameObject[] detectedCoins = GameObject.FindGameObjectsWithTag("Coin");

        allCoins = new List<GameObject>(detectedCoins);
    }

    // Update is called once per frame
    void Update()
    {
        if (allCoins.Count == 0)
        {
            Win();
        }
    }

    public void AddCoin(GameObject coin)
    {
        coins++;
        allCoins.Remove(coin);
        coinText.text = "Coins: " + coins;
        Debug.Log(coins);
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true);
    }

    public void Win()
    {
        Debug.Log(allCoins.Count);
        winScreen.SetActive(true);
    }
}
