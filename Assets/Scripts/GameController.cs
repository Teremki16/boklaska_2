using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private int coins = 0;
    private int score = 0;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] TextMeshProUGUI scoreText;

    public void UpdateScore(Vector3 pos)
    {
        if (score < pos.y)
        {
            score = (int)pos.y;
        }
    }

    public void AddCoin(int value)
    {
        if (value > 0)
        {
            coins += value;
        }
    }

    private void LateUpdate()
    {
        coinText.SetText(coins.ToString());
        scoreText.SetText(score.ToString());
    }

}
