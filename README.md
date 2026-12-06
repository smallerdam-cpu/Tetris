# Fiesta de Bloques (Tetris)

Tetris en Unity 2022.3.62f3, C#.

- Repositorio: https://github.com/smallerdam-cpu/Tetris
- Versión estable publicada: v4.0.0 en https://infra-red.itch.io/fiesta-de-bloques
- Versión en desarrollo: v5.0.0

## Abrir el proyecto

1. Unity Hub > Add > selecciona la carpeta del proyecto.
2. Unity 2022.3.62f3. La carpeta `Library/` se regenera sola al abrir.

## Flujo de trabajo (PC trabajo <-> PC casa)

- Cierra Unity completamente antes de `git pull` o `git push`.
- Al terminar: `git add .`, `git commit -m "mensaje"`, `git push origin main`.
- Al empezar en la otra PC: `git pull origin main`, luego abre Unity.
- Nunca muevas archivos de `Assets/` desde el Explorador de Windows. Mueve siempre desde el Project de Unity, para que el `.meta` (GUID) se mueva con el archivo.

## Historial de versiones

### v5.0.7 - 2026-12-06 - [MEJORA]

- Nueva canción `Mi Peor Enemigo.wav` en `Assets/Audio/Musicas V1/Sountrack. efectos, etc/Sountrack Fiesta de bloques/`.
- Nuevo icono `IconoV5.jpeg` en `Assets/texturas/`.
- Mejoras en la escena y en la configuración del proyecto (`ProjectSettings.asset`).
- Archivos: `Assets/Scenes/SampleScene.unity`, `ProjectSettings/ProjectSettings.asset`, `Assets/Audio/Musicas V1/Sountrack. efectos, etc/Sountrack Fiesta de bloques/Mi Peor Enemigo.wav`, `Assets/texturas/IconoV5.jpeg`.
- Commit hash: 8cadc24

### v5.0.6 - 2026-12-06 - [MEJORA]

- Fondo que pulsa al ritmo de la música, como ambiente, en vez de cambiar solo al romper líneas.
- Nuevo script `Assets/Scripts/BackgroundMusicPulse.cs` (MonoBehaviour, va en `GameBackground`). Lee el `AudioSource` de `GameplayMusicManager`, mide los graves con `GetSpectrumData` y con cada golpe cambia el tinte del `GameBackground` entre 5 colores claros, con pulso de brillo. Sin música, el fondo vuelve a blanco.
- `ThemeManager` ya no toca el fondo: su campo `Background Renderer` quedó en `None`, así no se pelea con el pulso. `ThemeManager` sigue cambiando solo los sprites de los bloques cada 4 líneas.
- Archivos: `Assets/Scripts/BackgroundMusicPulse.cs`, `Assets/Scripts/BackgroundMusicPulse.cs.meta`, `Assets/Scripts/ThemeManager.cs`, `Assets/Scenes/SampleScene.unity`.
- Commit hash: 03c1942

### v5.0.5 - 2026-12-06 - [BUG FIX]

- El tablero no se veía en juego: el `Image` de `Fondo` (1920 x 1080) en `GamePanel`, con el `Canvas` en Screen Space - Overlay, tapaba las piezas del mundo.
- Fix: `Fondo` se borró de `GamePanel`. `Board`, `BoardBackground` y `Border` se sacaron de `GamePanel` a la raíz de la escena, como en v4. Nuevo `GameBackground` en la raíz, con `SpriteRenderer` (sprite `fondo juego1`, `Order in Layer -10`, posición `(5, 10, -2)`, escala `3, 3, 1`).
- Posiciones finales: `Main Camera (5, 10, -10)`, `Board (0, 0, 0)`, `BoardBackground (5, 10, 0.44)`, `Border (5, 10, -1)`, `Spawner (4, 19, 0)`. El `Canvas` quedó en Screen Space - Overlay.
- Archivos: `Assets/Scenes/SampleScene.unity`.
- Commit hash: a7becad

### v5.0.4 - 2026-11-30 - [MEJORA]

- Salón de la Fama local (top 3): en el menú principal se muestra una tabla con los 3 mejores puntajes, con nombre, puntaje y nivel de cada partida. En el juego se muestra el primer lugar a superar.
- Empieza vacío, sin nombres sembrados: se llena solo cuando alguien termina una partida. El récord en juego queda fijo al iniciar con el primer lugar de ese momento, y si el jugador lo supera, el texto cambia en vivo a "¡Nuevo récord!".
- Guardado local por PC con PlayerPrefs. Nuevo script `Assets/Scripts/HallOfFame.cs` (clase static, no va en la Hierarchy, la usa `UIManager`).
- Archivos: `Assets/Scripts/HallOfFame.cs`, `Assets/Scripts/UIManager.cs`, `Assets/Scenes/SampleScene.unity`.
- Commit hash: 542308c

### v5.0.3 - 2026-11-30 - [BUG FIX]

- Salir a menú principal desde pausa no reiniciaba la partida: al volver a entrar, el tablero traía la pila vieja, con puntos y nivel en 0 y 1.
- Causa: `Board` es hijo de `GamePanel`. `ShowMenu()` apagaba `gamePanel` antes de buscar el tablero con `FindObjectOfType<Board>()`, que solo encuentra objetos activos, así que `ClearBoard()` nunca corría. `OnPlayButton()` tampoco limpiaba el tablero.
- Fix: en `UIManager.cs` se guarda la referencia al `Board` en `Awake()`, cuando `GamePanel` todavía está activo, y se usa esa referencia en `ShowMenu()`, `OnRestartButton()` y `OnPauseMenuButton()`. `OnPlayButton()` ahora limpia el tablero antes de la cuenta regresiva.
- Archivos: `Assets/Scripts/UIManager.cs`.
- Commit hash: cb41133

### v5.0.2 - 2026-11-28 - [BUG FIX]

- Se agregaron 37 `.meta` faltantes que el `.gitignore` anterior ignoraba: 16 `.wav.meta` de Audio, 1 `.prefab.meta` de controles, 4 `.png.meta` de Bonus, 12 `.png.meta` de Fondos de tableros y 4 `.png.meta` de icono. Sin ellos, en otra PC Unity regeneraba GUIDs nuevos.
- Archivos: 37 `.meta` nuevos.
- Commit hash: 5ba6f83

### v5.0.1 - 2026-11-28 - [BUG FIX]

- Reparación de referencias rotas de fondos en `SampleScene`.
- Causa: 17 .png se movieron desde el Explorador de Windows a `Assets/texturas/fonfos de juego/fondo canvas/`, sin sus `.meta`. Unity perdió los GUIDs y los sprites quedaron en None.
- Fix manual desde Unity: carpeta nueva `Assets/texturas/FondosV5/` creada desde el Project, 17 .png movidos arrastrando desde Unity, 17 `.meta` nuevos generados, sprites reasignados en el Inspector y escena verificada en Play.
- Archivos: `Assets/Scenes/SampleScene.unity`, `Assets/texturas/FondosV5/` (17 .png + 17 .meta).
- Commit hash: 6097be0

### v5.0.0 - en desarrollo

- Versión en desarrollo con bugs de referencias de assets. Respaldo en commit `8c6be27` ("RESPALDO v5 - estado actual antes de reparar").

### v4.0.0 - estable

- Versión estable publicada en itch.io.
- Tag `v4.0.0`, commit `21da9bd`.
- Punto de retorno seguro: `git reset --hard v4.0.0`.