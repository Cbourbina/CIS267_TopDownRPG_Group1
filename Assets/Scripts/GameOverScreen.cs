using TMPro;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    //the text shown when the player loses
    [SerializeField]
    private TextMeshProUGUI gameOverText;
    //the text shown when the player wins
    [SerializeField]
    private TextMeshProUGUI winText;
    //the buttons shown on the game over screen
    [SerializeField]
    private GameObject gameOverButtons;

    //how many light orbs the player has collected
    private int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //hide everything until the game ends
        gameOverText.enabled = false;
        winText.enabled = false;
        gameOverButtons.SetActive(false);
    }

    //other scripts call this when the player dies or wins
    //condition 1 means lose, condition 2 means win
    public void gameover(int condition)
    {
        if (condition == 1)
        {
            Debug.Log("Game Over! You lost.");
            Time.timeScale = 0;
            gameOverText.enabled = true;
           // gameOverText.text = "Game Over! Score: " + score;
            gameOverButtons.SetActive(true);
        }
        else if (condition == 2)
        {
            Debug.Log("Congratulations! You won the game.");
            Time.timeScale = 0;
            winText.enabled = true;
            //winText.text = "You Win! Score: " + score;
            gameOverButtons.SetActive(true);
        }
    }

    //other scripts call this to add to the score
    public void addScore(int amount)
    {
        score += amount;
    }
}
