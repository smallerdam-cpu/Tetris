using UnityEngine;
using UnityEngine.UI;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance;

    [System.Serializable]
    public class Theme
    {
        public string themeName;
        public Sprite[] blockSprites; // Sprites para los 7 tetrominós: I, O, T, S, Z, J, L
    }

    public Theme[] themes;
    private int currentThemeIndex = 0;

    [Header("Fondo del juego")]
    public SpriteRenderer backgroundRenderer; // Arrastra aquí GameBackground
    public Color[] backgroundColors; // Colores de tinte del fondo, uno por tema
    private int currentBackgroundColorIndex = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Cargar tema guardado
        currentThemeIndex = PlayerPrefs.GetInt("CurrentTheme", 0);

        // Colores por defecto si no hay ninguno asignado en el Inspector
        // Son claros para que la imagen del fondo se siga viendo
        if (backgroundColors == null || backgroundColors.Length == 0)
        {
            backgroundColors = new Color[]
            {
                Color.white,
                new Color(0.6f, 0.8f, 1f),   // Azul claro
                new Color(1f, 0.6f, 0.8f),   // Rosa claro
                new Color(1f, 0.9f, 0.6f),   // Amarillo claro
                new Color(0.6f, 1f, 0.7f)    // Verde claro
            };
        }
    }

    void Start()
    {
        // Aplicar tema inicial
        ApplyTheme(currentThemeIndex);
    }

    public void ChangeTheme()
    {
        currentThemeIndex++;
        if (currentThemeIndex >= themes.Length)
            currentThemeIndex = 0;

        ApplyTheme(currentThemeIndex);
        PlayerPrefs.SetInt("CurrentTheme", currentThemeIndex);
        PlayerPrefs.Save();

        Debug.Log($"🎨 Tema cambiado a: {themes[currentThemeIndex].themeName}");
    }

    public void ApplyTheme(int themeIndex)
    {
        if (themeIndex < 0 || themeIndex >= themes.Length) return;

        currentThemeIndex = themeIndex;
        Theme currentTheme = themes[themeIndex];

        // Cambiar sprites de todos los bloques del tablero
        Board board = FindObjectOfType<Board>();
        if (board != null)
        {
            board.SetTetrominoSprites(currentTheme.blockSprites);
        }

        // Cambiar sprites de los tetrominós activos
        Tetromino[] activeTetrominös = FindObjectsOfType<Tetromino>();
        foreach (Tetromino tetromino in activeTetrominös)
        {
            tetromino.UpdateSprite(currentTheme.blockSprites);
        }

        // Cambiar también el color del fondo, junto con el tema
        ChangeBackgroundColor();
    }

    public void ChangeBackgroundColor()
    {
        if (backgroundRenderer == null) return;
        if (backgroundColors == null || backgroundColors.Length == 0) return;

        currentBackgroundColorIndex++;
        if (currentBackgroundColorIndex >= backgroundColors.Length)
            currentBackgroundColorIndex = 0;

        backgroundRenderer.color = backgroundColors[currentBackgroundColorIndex];
    }

    public Sprite[] GetCurrentBlockSprites()
    {
        if (currentThemeIndex >= 0 && currentThemeIndex < themes.Length)
            return themes[currentThemeIndex].blockSprites;
        return themes[0].blockSprites;
    }

    public Theme GetCurrentTheme()
    {
        return themes[currentThemeIndex];
    }
}