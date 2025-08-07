using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    public int score = 0;               // Current score
    public TextMeshProUGUI scoreText;              // UI Text to display score
    public TextMeshProUGUI highScoreText;          // UI Text to display high score
    public TextMeshProUGUI GameOverscoreText;
    public TextMeshProUGUI GameOverhighScoreText;
    public GameObject player;
    public GameObject gameoverpanel;
    private int highScore;              // Stored high score
    public AudioSource audioSource;
    public AudioClip coinpickupsound;
    public ParticleSystem explosion;
    public GameObject image;
    void Start()
    {
        // Load the high score from PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        // Update the UI
        UpdateScoreUI();
    }

    private void Update()
    {
        if (player.GetComponent<Player>().isDead)
        {
            gameoverpanel.SetActive(true);
            GameOverscoreText.text = "Score: " + score;
            GameOverhighScoreText.text = "High Score: " + highScore;
            scoreText.gameObject.SetActive(false);
            highScoreText.gameObject.SetActive(false);
            image.SetActive(false);
        }
    }
    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
        highScoreText.text = "High Score: " + highScore;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            explosion.Play();
            audioSource.PlayOneShot(coinpickupsound);
            // Increment score
            score += 1;

            // Check if the new score is greater than the high score
            if (score > highScore)
            {
                highScore = score;
                PlayerPrefs.SetInt("HighScore", highScore); // Save the new high score
            }

            // Update the UI
            UpdateScoreUI();

            // Destroy the collected coin
            Destroy(other.gameObject);
        }
    }

    public void OnApplicationQuit()
    {
        // Ensure high score is saved when the application is closed
        PlayerPrefs.Save();
        Application.Quit();
    }
}
