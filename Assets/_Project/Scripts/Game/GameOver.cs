using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private AudioClip roundOverSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Show(string message, int score, bool isWin = false)
    {
        int best = PlayerPrefs.GetInt("echoes_best", 0);
        if (score > best)
        {
            best = score;
        }
        PlayerPrefs.SetInt("echoes_best", best);

        resultText.text = message + "\nPuan " + score + "\nEn iyi " + best;
        gameObject.SetActive(true);

        if (!isWin && audioSource != null && roundOverSound != null)
        {
            audioSource.PlayOneShot(roundOverSound);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}