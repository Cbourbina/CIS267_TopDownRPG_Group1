using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int orbsCollected = 0;
    public int enemiesSLain = 0;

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
        
    }

    public void incrementEnemiesSlain()
    {
        enemiesSLain++;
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
        Time.timeScale = 0f;
        //game over screen with win or loss
    }
}
