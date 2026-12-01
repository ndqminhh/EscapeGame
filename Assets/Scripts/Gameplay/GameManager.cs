using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultDescription;

    private bool gameEnded;

    private void Start()
    {
        Time.timeScale = 1f;
        gameEnded = false;

        hud.SetActive(true);
        endPanel.SetActive(false);
    }

    public void WinGame()
    {
        EndGame(true);
    }

    public void LoseGame()
    {
        EndGame(false);
    }

    private void EndGame(bool playerWon)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        hud.SetActive(false);
        endPanel.SetActive(true);

        if (playerWon)
        {
            resultTitle.text = "MISSION COMPLETE";
            resultTitle.color = Color.green;

            resultDescription.text = "You escaped the facility!";
        }
        else
        {
            resultTitle.text = "MISSION FAILED";
            resultTitle.color = Color.red;

            resultDescription.text = "You were caught by security!";
        }

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}