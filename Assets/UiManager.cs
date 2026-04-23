using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject endGamePanel;

    // Arraste os textos do HUD aqui no Inspector
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text livesText;

    // Arraste o texto de resultado que fica DENTRO do endGamePanel
    public TMP_Text resultadoText;

    private bool _fimRegistrado = false;

    void Start()
    {
        GameController.Init();
    }

    void FixedUpdate()
    {
        // Atualiza o cronômetro
        GameController.Tick(Time.fixedDeltaTime);

        // Atualiza HUD
        if (scoreText != null)
            scoreText.text = "Score: " + GameController.score;

        if (timerText != null)
            timerText.text = "Tempo: " + Mathf.CeilToInt(GameController.timer) + "s";

        if (livesText != null)
            livesText.text = "Vidas: " + GameController.lives;

        // Detecta fim de jogo
        if (GameController.gameOver && !_fimRegistrado)
        {
            _fimRegistrado = true;
            GameController.tempoFinal = 60f - GameController.timer;

            endGamePanel.SetActive(true);

            if (resultadoText != null)
                resultadoText.text = "Score: " + GameController.score +
                                     "\nTempo: " + Mathf.FloorToInt(GameController.tempoFinal) + "s";
        }
    }
}