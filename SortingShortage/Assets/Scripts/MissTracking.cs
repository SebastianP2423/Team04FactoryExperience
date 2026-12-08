using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Miss Settings")]
    public int missedBoxes = 0;
    public int maxMisses = 10;

    private void Awake()
    {
        Instance = this;
    }

    public void AddMiss()
    {
        missedBoxes++;

        Debug.Log("Missed Boxes: " + missedBoxes);

        if (missedBoxes >= maxMisses)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        Debug.Log("GAME OVER");

        Time.timeScale = 0f;
    }
}