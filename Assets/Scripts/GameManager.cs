using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private SpriteRenderer spriteRenderer;
    public Sprite[] cans;
    public int score = 0;
    public int lives = 3;
    private int spriteIndex = 0;
    public GameObject loseScreen;
    public GameObject endscreen;
    public TMP_Text scoreText;
    public GameObject[] lifeIcons; // Drag 3 basket icons here
    public GameObject dropper;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void AddPoint()
    {
        score++;
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;
        if (lives <= 0)
        {
            Debug.Log("GAME OVER");
            endscreen.SetActive(true);
            dropper.SetActive(false);
        }
        else
        {
            spriteIndex++;
            spriteRenderer.sprite = cans[spriteIndex];
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
    }

    public void RestartScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
