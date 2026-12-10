/**************************************************************
 * This script is attached to the Game Manager.
 * It tracks player survival time and calculates a whole-number
 * score until the player is destroyed.
 *
 * YourName
 * December 9, 2026 v1.0
 **************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    private Label scoreText;
    private Button restartButton;
    private AudioSource audioSource;
    private bool restartReady;
    private float elapsedTime = 0f;
    public static bool gameOver;
    private int score = 0;
    [SerializeField] private float scoreMultiplier = 10f;

    private void Start()
    {
        gameOver = false;
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Scorekeeper();
    }

    private void OnDestroy()
    {
        if (restartButton != null)
        {
            restartButton.clicked -= ReloadScene;
        }
    }

    private void Scorekeeper()
    {
        if (!gameOver)
        {
            elapsedTime += Time.deltaTime;
            score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
            scoreText.text = $"Score: {score}";
        }
        else
        {
            RestartGame();
        }
    }

    private void RestartGame()
    {
        if (!restartReady)
        {
            restartButton.style.display = DisplayStyle.Flex;
            audioSource.Play();
            restartReady = true;
        }
    }

    private void ReloadScene()
    {
        gameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
