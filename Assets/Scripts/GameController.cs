
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    public TextMeshProUGUI targetNameText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI timerText; 
    public Button btnRestart;

    private List<string> opcionesBuscar = new List<string>() { "florence", "eiffel", "pisa", "vendingMachine", "guiza", "alhambra", "coliseo" };
    private string targetABuscar;
    private int vidas = 3;
    private int puntuacion = 0;
    private bool juegoTerminado = false;
    private float tiempoRestante = 40f; 

    void Start()
    {
        generaSiguienteTarget();
        ActualizaUI();
        if (btnRestart != null)
        {
            btnRestart.gameObject.SetActive(false);
            btnRestart.onClick.AddListener(RestartGame);
        }
        if (timerText != null)
            timerText.gameObject.SetActive(true);
        tiempoRestante = 40f;
        juegoTerminado = false;
    }

    void ActualizaUI()
    {
        targetNameText.text = "Busca " + targetABuscar;
        livesText.text = "Vidas: " + vidas;
        scoreText.text = "Puntuación: " + puntuacion;
        if (timerText != null && !juegoTerminado)
            timerText.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante) + "s";
    }

    public void OnTargetFound(string targetReconocido)
    {
        if (juegoTerminado) return;

        scoreText.text = targetReconocido;

        if (targetReconocido == targetABuscar)
        {
            puntuacion++;
            generaSiguienteTarget();
        }
        else
        {
            vidas--;
            if (vidas <= 0)
            {
                GameOver();
                return;
            }
        }

        ActualizaUI();
    }

    void GameOver()
    {
        juegoTerminado = true;
        targetNameText.text = "<color=red>GAME OVER</color>";
        scoreText.text = $"<size=60><b>Puntuación: {puntuacion}</b></size>";
        livesText.text = "";
        if (timerText != null)
            timerText.text = "";
        if (btnRestart != null)
            btnRestart.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        vidas = 3;
        puntuacion = 0;
        juegoTerminado = false;
        tiempoRestante = 40f;
        generaSiguienteTarget();
        ActualizaUI();
        livesText.text = "Vidas: " + vidas;
        scoreText.text = "Puntuación: " + puntuacion;
        if (timerText != null)
            timerText.gameObject.SetActive(true);
        if (btnRestart != null)
            btnRestart.gameObject.SetActive(false);
    }

    void generaSiguienteTarget()
    {
        int posAleatoria = Random.Range(0, opcionesBuscar.Count);
        targetABuscar = opcionesBuscar[posAleatoria];
    }

    void Update()
    {
        if (juegoTerminado) return;

        // Actualiza el tiempo restante
        tiempoRestante -= Time.deltaTime;
        if (timerText != null && !juegoTerminado)
            timerText.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante) + "s";

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            GameOver();
        }
    }
}








//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;
//using System.Collections.Generic;

//public class GameController : MonoBehaviour
//{
//    public TextMeshProUGUI targetNameText;
//    public TextMeshProUGUI scoreText;
//    public TextMeshProUGUI livesText;
//    public Button playAgainButton;
//    public GameObject menuPanel;
//    public Button startButton;
//    public Button rulesButton;
//    public GameObject rulesPanel;

//    private List<string> opcionesBuscar = new List<string>() { "florence", "eiffel", "pisa", "vendingMachine", "guiza", "alhambra", "coliseo" };
//    private string targetABuscar;
//    private int vidas = 3;
//    private int puntuacion = 0;
//    private bool juegoTerminado = false;

//    void Start()
//    {
//        OcultarElementosJuego();
//        if (menuPanel != null) menuPanel.SetActive(true);
//        if (rulesPanel != null) rulesPanel.SetActive(false);
//        if (playAgainButton != null) playAgainButton.gameObject.SetActive(false);

//        if (startButton != null) startButton.onClick.AddListener(EmpezarJuego);
//        if (rulesButton != null) rulesButton.onClick.AddListener(MostrarReglas);
//        if (playAgainButton != null) playAgainButton.onClick.AddListener(ReiniciarJuego);
//    }

//    void EmpezarJuego()
//    {
//        vidas = 3;
//        puntuacion = 0;
//        juegoTerminado = false;
//        generaSiguienteTarget();
//        ActualizaUI();
//        MostrarElementosJuego();
//        if (menuPanel != null) menuPanel.SetActive(false);
//        if (rulesPanel != null) rulesPanel.SetActive(false);
//        if (playAgainButton != null) playAgainButton.gameObject.SetActive(false);
//        Time.timeScale = 1f;
//    }

//    void MostrarReglas()
//    {
//        if (rulesPanel != null) rulesPanel.SetActive(true);
//        if (menuPanel != null) menuPanel.SetActive(false);
//    }

//    void OcultarElementosJuego()
//    {
//        if (targetNameText != null) targetNameText.gameObject.SetActive(false);
//        if (scoreText != null) scoreText.gameObject.SetActive(false);
//        if (livesText != null) livesText.gameObject.SetActive(false);
//    }

//    void MostrarElementosJuego()
//    {
//        if (targetNameText != null) targetNameText.gameObject.SetActive(true);
//        if (scoreText != null) scoreText.gameObject.SetActive(true);
//        if (livesText != null) livesText.gameObject.SetActive(true);
//    }

//    void ActualizaUI()
//    {
//        targetNameText.text = "Busca " + targetABuscar;
//        livesText.text = "Vidas: " + vidas;
//        scoreText.text = "Puntuación: " + puntuacion;
//    }

//    public void OnTargetFound(string targetReconocido)
//    {
//        if (juegoTerminado) return;

//        scoreText.text = targetReconocido;

//        if (targetReconocido == targetABuscar)
//        {
//            puntuacion++;
//            generaSiguienteTarget();
//        }
//        else
//        {
//            vidas--;
//            if (vidas <= 0)
//            {
//                vidas = 0;
//                GameOver();
//                return;
//            }
//        }

//        ActualizaUI();
//    }

//    void GameOver()
//    {
//        juegoTerminado = true;
//        targetNameText.text = "<b><color=red>GAME OVER</color></b>";
//        if (playAgainButton != null) playAgainButton.gameObject.SetActive(true);
//        OcultarElementosJuego();
//    }

//    void ReiniciarJuego()
//    {
//        EmpezarJuego();
//    }

//    void generaSiguienteTarget()
//    {
//        int posAleatoria = Random.Range(0, opcionesBuscar.Count);
//        targetABuscar = opcionesBuscar[posAleatoria];
//    }

//    void Update()
//    {
//        if (juegoTerminado)
//        {
//            Time.timeScale = 0f;
//        }
//        else
//        {
//            if (playAgainButton != null && playAgainButton.gameObject.activeSelf)
//                playAgainButton.gameObject.SetActive(false);
//        }
//    }
//}