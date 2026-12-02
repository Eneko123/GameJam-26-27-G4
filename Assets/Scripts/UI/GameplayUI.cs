using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

enum State { Playing, InMenu, Lose, Win }

public class GameplayUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI informationText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    public GameObject cristalRoto;

    private State actualState;
    private gameManager manager;

    void Start()
    {
        manager = gameManager.instance;
        manager.OnCrashed += GameOver;
        manager.OnVictoria += Victoria;

        actualState = State.Playing;
        manager.tutorialObject1.SetActive(true);
        manager.tutorialObject2.SetActive(true);
        //informationText.text = "Quien ha hakeado mi Ñesla?";
        //playButton.GetComponentInChildren<TextMeshProUGUI>().text = "Jugar";

        playButton.onClick.AddListener(PCButtons);
        exitButton.onClick.AddListener(Exit);
        cristalRoto.SetActive(false);
    }

    private void OnDestroy()
    {
        if (manager != null)
        {
            manager.OnCrashed -= GameOver;
            manager.OnVictoria -= Victoria;
        }
    }

    private void PCButtons()
    {
        Time.timeScale = 1.0f;
        gameManager.instance.BloquearEntrada();
        manager.gamePaused = false;
        panel.SetActive(false);
        playButton.GetComponentInChildren<TextMeshProUGUI>().text = "Continuar";
        actualState = State.Playing;
    }

    private void OnPause(InputValue value)
    {
        if (actualState == State.Lose || actualState == State.Win) return;

        Time.timeScale = 0.0f;
        informationText.text = "Juego pausado";
        playButton.GetComponentInChildren<TextMeshProUGUI>().text = "Continuar";
        manager.gamePaused = true;
        panel.SetActive(true);
        actualState = State.InMenu;
    }

    private void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu Principal");
    }

    private void GameOver()
    {
        Time.timeScale = 0;
        informationText.text = "Ostia terrible...";
        manager.gamePaused = true;
        panel.SetActive(true);
        actualState = State.Lose;
        playButton.GetComponentInChildren<TextMeshProUGUI>().text = "Volver a jugar";
        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(RestartGame);
        cristalRoto.SetActive(true);
    }

    private void Victoria()
    {
        Time.timeScale = 0f;
        informationText.text = "¡Has recuperado el control de tu Quesla!";
        manager.gamePaused = true;
        panel.SetActive(true);
        actualState = State.Win;
        playButton.GetComponentInChildren<TextMeshProUGUI>().text = "Volver a jugar";
        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(RestartGame);
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}