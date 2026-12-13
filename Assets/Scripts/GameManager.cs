using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int orbsCollected = 0;
    public int enemiesSlain = 0;

    public int currentHealth = 0;

    [SerializeField]
    private TMP_Text currentHealthDisplay;
    [SerializeField]
    private TMP_Text currentOrbsDisplay;
    [SerializeField]
    private TMP_Text enemiesSlainDisplay;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        currentHealthDisplay.SetText("Health: " + currentHealth);
        currentOrbsDisplay.SetText("Current Orbs: " + orbsCollected);
        enemiesSlainDisplay.SetText("Enemies Slain: " + enemiesSlain);
    }

    public void incrementEnemiesSlain()
    {
        enemiesSlain++;
    }

    public void incrementOrbCount()
    {
        orbsCollected++;
        Debug.Log("Orb Count = " + orbsCollected);
    }

    public void decrementOrbCount()
    {
        orbsCollected--;
    }

    public void gameOver(bool gameWon)
    {
        GameOverScreen screen = FindFirstObjectByType<GameOverScreen>();
        if (screen != null)
        {
            screen.gameover(1);
        }
        Time.timeScale = 0f;
        //game over screen with win or loss
    }

    public void setCurrentHealth(int health)
    {
        currentHealth = health;
    }
}
