using UnityEngine;

// Va en GameBackground. Lee la música de GameplayMusicManager
// y cambia el tinte del fondo al ritmo de los graves.
public class BackgroundMusicPulse : MonoBehaviour
{
    [Header("Fondo")]
    public SpriteRenderer backgroundRenderer;

    [Header("Colores de ambiente")]
    public Color[] ambientColors;

    [Header("Ritmo")]
    public float beatThreshold = 0.15f; // Energía de graves para cambiar de color
    public float colorChangeCooldown = 1f; // Segundos mínimos entre cambios
    public float pulseStrength = 0.5f; // Cuánto brilla en cada golpe
    public float lerpSpeed = 3f; // Qué tan suave cambia de color

    private AudioSource musicSource;
    private float[] spectrum = new float[64];
    private float smoothedBass;
    private int colorIndex = 0;
    private float lastChangeTime;
    private Color targetColor = Color.white;

    void Awake()
    {
        if (backgroundRenderer == null)
            backgroundRenderer = GetComponent<SpriteRenderer>();

        // Colores claros por defecto, para que la imagen se siga viendo
        if (ambientColors == null || ambientColors.Length == 0)
        {
            ambientColors = new Color[]
            {
                Color.white,
                new Color(0.6f, 0.8f, 1f),   // Azul claro
                new Color(1f, 0.6f, 0.8f),   // Rosa claro
                new Color(1f, 0.9f, 0.6f),   // Amarillo claro
                new Color(0.6f, 1f, 0.7f)    // Verde claro
            };
        }

        targetColor = ambientColors[0];
    }

    void Start()
    {
        // La música de juego suena en GameplayMusicManager, en su AudioSource
        GameplayMusicManager musicManager = FindObjectOfType<GameplayMusicManager>();
        if (musicManager != null)
            musicSource = musicManager.GetComponent<AudioSource>();
    }

    void Update()
    {
        if (backgroundRenderer == null) return;

        // Sin música, el fondo vuelve a blanco poco a poco
        if (musicSource == null || !musicSource.isPlaying)
        {
            backgroundRenderer.color = Color.Lerp(backgroundRenderer.color, Color.white, Time.deltaTime * lerpSpeed);
            return;
        }

        // Medir los graves de la música (primeros bins del espectro)
        musicSource.GetSpectrumData(spectrum, 0, FFTWindow.BlackmanHarris);
        float bass = 0f;
        for (int i = 0; i < 8; i++)
            bass += spectrum[i];
        bass /= 8f;

        smoothedBass = Mathf.Lerp(smoothedBass, bass, Time.deltaTime * 8f);

        // Con cada golpe fuerte, cambiar al siguiente color
        if (smoothedBass > beatThreshold && Time.time - lastChangeTime > colorChangeCooldown)
        {
            lastChangeTime = Time.time;
            colorIndex++;
            if (colorIndex >= ambientColors.Length)
                colorIndex = 0;
            targetColor = ambientColors[colorIndex];
        }

        // Cambiar de color suave, y pulsar con el grave
        Color current = Color.Lerp(backgroundRenderer.color, targetColor, Time.deltaTime * lerpSpeed);
        float brightness = 1f + smoothedBass * pulseStrength;
        backgroundRenderer.color = new Color(
            Mathf.Min(1f, current.r * brightness),
            Mathf.Min(1f, current.g * brightness),
            Mathf.Min(1f, current.b * brightness)
        );
    }
}