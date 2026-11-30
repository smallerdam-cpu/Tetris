using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject gamePanel;
    public GameObject pausePanel; // Nuevo panel de pausa
    public GameObject gameOverPanel; // Panel de Game Over
    public TMP_Text finalScoreText; // Puntaje final en Game Over
    public TMP_InputField nameInput;
    public TMP_Text scoreText;
    public TMP_Text levelText;
    public TMP_Text playerNameText;
    public TMP_Text warningText; // Texto de advertencia
    public Slider volumeSlider; // Barra de volumen música
    public Slider sfxVolumeSlider; // Barra de volumen efectos
    public LoadingScreen loadingScreen; // Pantalla de carga
    public CountdownScreen countdownScreen; // Cuenta regresiva
    public MenuStatsDisplay menuStatsDisplay; // Estadísticas del menú
    public GameObject settingsPanel; // Nuevo panel de ajustes
    public Toggle fullscreenToggle; // Preparado para la pantalla completa

    // v5.0.4 - Salón de la Fama: 3 textos del top 3 en el menú y
    // 1 texto del récord a superar en el juego. Se asignan en el Inspector.
    public TMP_Text[] hallOfFameTexts; // Tamaño 3
    public TMP_Text recordText; // Texto en GamePanel

    // FIX v5.0.3: referencia guardada al Board al iniciar, cuando GamePanel
    // todavía está activo. FindObjectOfType<Board>() solo encuentra objetos
    // activos, y Board es hijo de GamePanel, así que buscarlo después de
    // apagar el panel devolvía null y ClearBoard() nunca corría.
    private Board cachedBoard;

    // v5.0.4 - Récord a superar en la partida actual.
    private int recordToBeat;
    private string recordName;
    private bool recordBeaten;

    void Awake()
    {
        cachedBoard = FindObjectOfType<Board>();
    }

    void Start()
    {
        // Configurar slider de volumen
        if (volumeSlider != null)
        {
            if (AudioManager.Instance != null)
                volumeSlider.value = AudioManager.Instance.musicVolume;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        // Configurar slider de efectos
        if (sfxVolumeSlider != null)
        {
            if (AudioManager.Instance != null)
                sfxVolumeSlider.value = AudioManager.Instance.sfxVolume;
            sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        }

                //configurar toggle de pantalla
        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = Screen.fullScreen;
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggle);
        }

        // Solo mostrar el menú si no hay jugador activo
        if (string.IsNullOrEmpty(GameManager.Instance.playerName))
        {
            ShowMenu();
        }
        else
        {
            ShowGame();
            UpdateScore(GameManager.Instance.score);
            UpdateLevel(GameManager.Instance.level);
        }

        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void Update()
    {
        bool canTogglePause = gamePanel != null && gamePanel.activeSelf
            && (menuPanel == null || !menuPanel.activeSelf)
            && (gameOverPanel == null || !gameOverPanel.activeSelf)
            && (loadingScreen == null || !loadingScreen.gameObject.activeSelf)
            && (countdownScreen == null || !countdownScreen.gameObject.activeSelf);

        if (!canTogglePause)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnPauseButton();
        }
    }


    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        gamePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (menuStatsDisplay != null)
        {
            menuStatsDisplay.UpdateStats();
        }

        // v5.0.4: actualizar la tabla del Salón de la Fama en el menú.
        UpdateHallOfFameDisplay();

        // FIX v5.0.3: usar la referencia guardada, no buscar el Board
        // después de apagar GamePanel (devolvería null).
        if (cachedBoard != null) cachedBoard.ClearBoard();

        GameManager.Instance.ResumeGame();

        // NUEVO: Verificamos si la música de la intro sigue sonando
        IntroSequence intro = FindObjectOfType<IntroSequence>(true);
        bool isIntroPlaying = intro != null && intro.introAudio != null && intro.introAudio.isPlaying;

        if (AudioManager.Instance != null && !isIntroPlaying)
        {
            AudioManager.Instance.ResumeMenuMusic();
        }
    }

    public void OnVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);
    }

    public void OnSfxVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSfxVolume(value);
    }

    // MÉTODOS PARA BOTONES
    public void OnPlayButton()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonSound();

        string playerName = nameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName))
        {
            if (warningText != null)
            {
                warningText.text = "¡Por favor ingresa tu usuario!";
                warningText.gameObject.SetActive(true);
            }
            return;
        }
        if (warningText != null) warningText.gameObject.SetActive(false);

        string savedName = playerName;
        menuPanel.SetActive(false);

        // Mostrar pantalla de carga
        if (loadingScreen != null)
        {
            loadingScreen.StartLoading(() =>
            {
                GameManager.Instance.playerName = savedName;
                GameManager.Instance.score = 0;
                GameManager.Instance.level = 1;
                ShowGame();
                UpdateScore(0);
                UpdateLevel(1);

                // FIX v5.0.3: limpiar el tablero al iniciar la partida,
                // antes de la cuenta regresiva. Así una partida nueva
                // siempre empieza vacía, sin importar por qué camino
                // se llegó al menú.
                if (cachedBoard != null) cachedBoard.ClearBoard();

                // Pausar el juego hasta que termine la cuenta regresiva
                GameManager.Instance.PauseGame();

                if (countdownScreen != null)
                {
                    countdownScreen.StartCountdown(() =>
                    {
                        GameManager.Instance.ResumeGame();
                        // Generar la primera pieza
                        Spawner spawner = FindObjectOfType<Spawner>();
                        if (spawner != null) 
                        {
                            spawner.ResetSpawner(); // ¡Borramos la memoria vieja!
                            spawner.SpawnTetromino();
                        }

                        // Pausar música del menú
                        if (AudioManager.Instance != null)
                            AudioManager.Instance.PauseMenuMusic();

                        // Iniciar música de gameplay
                        if (GameplayMusicManager.Instance != null)
                        {
                            GameplayMusicManager.Instance.PlayRandomTrack();
                        }
                    });
                }
                else
                {
                    GameManager.Instance.ResumeGame();
                    Spawner spawner = FindObjectOfType<Spawner>();
                    if (spawner != null) 
                    {
                        spawner.ResetSpawner();
                        spawner.SpawnTetromino();
                    }
                }
            });
        }
        else
        {
            GameManager.Instance.StartGame(savedName);
            ShowGame();
            UpdateScore(0);
            UpdateLevel(1);

            // FIX v5.0.3: limpiar el tablero también en este camino.
            if (cachedBoard != null) cachedBoard.ClearBoard();
        }
    }

        public void OnPauseButton()
    {
        if (GameManager.Instance.isPaused)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayResumeSound();
            GameManager.Instance.ResumeGame();
            if (pausePanel != null) pausePanel.SetActive(false);

            // Ya no pausamos la música aquí
        }
        else
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayPauseSound();
            GameManager.Instance.PauseGame();
            if (pausePanel != null) pausePanel.SetActive(true);

            // Ya no pausamos la música aquí
        }
    }

    public void OnExitButton()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonSound();
        GameManager.Instance.ExitGame();
    }

    public void ShowGame()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (gamePanel != null) gamePanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (playerNameText != null) playerNameText.text = GameManager.Instance.playerName;

        // v5.0.4: fijar el récord a superar en esta partida.
        recordBeaten = false;
        HallOfFame.Entry? first = HallOfFame.GetFirst();
        if (first.HasValue)
        {
            recordToBeat = first.Value.score;
            recordName = first.Value.playerName;
        }
        else
        {
            recordToBeat = 0;
            recordName = "";
        }
        UpdateRecordText();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = score.ToString();

        // v5.0.4: si el jugador pasa el récord, el texto cambia en vivo.
        if (!recordBeaten && recordToBeat > 0 && score > recordToBeat)
        {
            recordBeaten = true;
            UpdateRecordText();
        }
    }

    public void UpdateLevel(int level)
    {
        if (levelText != null) levelText.text = level.ToString();
    }

    // v5.0.4 - Salón de la Fama: llena los 3 textos del menú.
    // Si todavía no hay nadie, muestra "Sin jugador".
    public void UpdateHallOfFameDisplay()
    {
        if (hallOfFameTexts == null) return;

        System.Collections.Generic.List<HallOfFame.Entry> top = HallOfFame.GetTop();

        for (int i = 0; i < hallOfFameTexts.Length && i < HallOfFame.MaxEntries; i++)
        {
            if (hallOfFameTexts[i] == null) continue;

            if (i < top.Count)
            {
                hallOfFameTexts[i].text = (i + 1) + ". " + top[i].playerName + " - " + top[i].score + " pts - Nv " + top[i].level;
            }
            else
            {
                hallOfFameTexts[i].text = (i + 1) + ". --- Sin jugador ---";
            }
        }
    }

    // v5.0.4 - Texto del récord a superar en el juego.
    public void UpdateRecordText()
    {
        if (recordText == null) return;

        if (recordBeaten)
        {
            recordText.text = "¡Nuevo récord!";
        }
        else if (recordToBeat > 0)
        {
            recordText.text = "Récord a superar: " + recordName + " - " + recordToBeat + " pts";
        }
        else
        {
            recordText.text = "---";
        }
    }

    // GAME OVER
    public void ShowGameOver()
    {
        // v5.0.4: guardar el puntaje final en el Salón de la Fama.
        HallOfFame.AddScore(GameManager.Instance.playerName, GameManager.Instance.score, GameManager.Instance.level);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = GameManager.Instance.score.ToString();

        // Sonido de Game Over
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOverSound();

        // Parar música de gameplay
        if (GameplayMusicManager.Instance != null)
            GameplayMusicManager.Instance.StopMusic();

        GameManager.Instance.PauseGame();
    }

    public void OnRestartButton()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSfx();
            AudioManager.Instance.PlayButtonSound();
        }

        // Parar música de gameplay actual
        if (GameplayMusicManager.Instance != null)
            GameplayMusicManager.Instance.StopMusic();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        GameManager.Instance.ResumeGame();

        // Limpiar tablero
        // FIX v5.0.3: usar la referencia guardada.
        if (cachedBoard != null) cachedBoard.ClearBoard();

        string savedName = GameManager.Instance.playerName;

        if (loadingScreen != null)
        {
            loadingScreen.StartLoading(() =>
            {
                GameManager.Instance.score = 0;
                GameManager.Instance.level = 1;
                ShowGame();
                UpdateScore(0);
                UpdateLevel(1);

                GameManager.Instance.PauseGame();

                // MUEVE ESTO AQUÍ: Detenemos el menú justo antes del 3, 2, 1.
                if (AudioManager.Instance != null)
                    AudioManager.Instance.StopMusic();

                if (countdownScreen != null)
                {
                    countdownScreen.StartCountdown(() =>
                    {
                        GameManager.Instance.ResumeGame();
                        // Reemplaza esto en ambos botones:
                        Spawner spawner = FindObjectOfType<Spawner>();
                        if (spawner != null) 
                        {
                            spawner.ResetSpawner(); // ¡Borramos la memoria vieja!
                            spawner.SpawnTetromino();
                        }

                        // Quita el StopMusic() de aquí adentro, ya lo pusimos arriba.

                        // Iniciar música de gameplay
                        if (GameplayMusicManager.Instance != null)
                        {
                            GameplayMusicManager.Instance.PlayRandomTrack();
                        }
                    });
                }
                else
                {
                    GameManager.Instance.ResumeGame();
                    Spawner spawner = FindObjectOfType<Spawner>();
                    if (spawner != null) spawner.SpawnTetromino();
                }
            });
        }
        else
        {
            GameManager.Instance.StartGame(savedName);
            ShowGame();
            UpdateScore(0);
            UpdateLevel(1);
        }
    }

    public void OnPauseMenuButton()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopAllSfx();
            AudioManager.Instance.PlayButtonSound();
        }

        // --- SOLUCIÓN DE MÚSICA COMBINADA ---
        if (GameplayMusicManager.Instance != null)
            GameplayMusicManager.Instance.StopMusic();

        if (pausePanel != null) pausePanel.SetActive(false);

        // Limpiamos el tablero ANTES de reanudar el tiempo del juego
        // FIX v5.0.3: usar la referencia guardada, no buscar el Board
        // después de apagar GamePanel (devolvería null).
        if (cachedBoard != null) cachedBoard.ClearBoard();

        GameManager.Instance.ResumeGame(); 
        GameManager.Instance.playerName = "";

        if (loadingScreen != null)
        {
            loadingScreen.StartLoading(() => { ShowMenu(); });
        }
        else
        {
            ShowMenu();
        }
    }

    // Verificar si el juego está activo (no en menú ni pausa ni game over)
    public bool IsGameActive()
    {
        if (gamePanel == null) return false;

        bool menuActive = menuPanel != null && menuPanel.activeSelf;
        bool pauseActive = pausePanel != null && pausePanel.activeSelf;
        bool gameOverActive = gameOverPanel != null && gameOverPanel.activeSelf;
        bool loadingActive = loadingScreen != null && loadingScreen.gameObject.activeSelf;
        bool countdownActive = countdownScreen != null && countdownScreen.gameObject.activeSelf;

        return gamePanel.activeSelf && !menuActive && !pauseActive && !gameOverActive && !loadingActive && !countdownActive;
    }

    public void OpenSettings()
{
    if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonSound();
    if (settingsPanel != null) settingsPanel.SetActive(true);
}

public void CloseSettings()
{
    if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonSound();
    if (settingsPanel != null) settingsPanel.SetActive(false);
}

public void OnFullscreenToggle(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;

        if (AudioManager.Instance != null) 
            AudioManager.Instance.PlayButtonSound();
    }
}