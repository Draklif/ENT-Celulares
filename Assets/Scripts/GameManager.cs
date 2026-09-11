using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 50;
    public int height = 30;
    public float updateTime = 0.1f;

    private bool[,] grid;
    private bool[,] nextGrid;
    private float timer;
    private bool isPaused = false;
    private Texture2D texture;
    private Color32[] pixels;

    private static readonly Color32 AliveColor = new Color32(0, 0, 0, 255);
    private static readonly Color32 DeadColor = new Color32(255, 255, 255, 255);

    void Start()
    {
        grid = new bool[width, height];
        nextGrid = new bool[width, height];

        InputManager.Instance.OnPause += TogglePause;
        InputManager.Instance.OnRestart += RestartSimulation;
        InputManager.Instance.OnClear += ClearSimulation;
        InputManager.Instance.OnToggleCell += ToggleCellInput;

        BuildTexture();
        RandomizeGrid();
    }

    void Update()
    {
        if (isPaused) return;

        timer += Time.deltaTime;
        if (timer >= updateTime)
        {
            Step();
            UpdateVisuals();
            timer = 0f;
        }
    }

    void TogglePause()
    {
        isPaused = !isPaused;
        Debug.Log(isPaused ? "Simulación pausada" : "Simulación reanudada");
    }

    void ToggleCellInput()
    {
        // Si hay mouse disponible (PC), usar clic real
        if (Mouse.current != null)
        {
            HandleMouseClick();
            return;
        }

        // Si no hay mouse, usar el centro de la cámara
        Vector3 camPos = Camera.main.transform.position;
        ToggleCellAtWorld(camPos);
    }


    void ClearSimulation()
    {
        Debug.Log("Limpiando simulación...");
        ClearGrid();
        timer = 0f;
    }

    void RestartSimulation()
    {
        Debug.Log("Reiniciando simulación...");
        RandomizeGrid();
        timer = 0f;
    }

    void BuildTexture()
    {
        texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        pixels = new Color32[width * height];

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            Vector2.zero,
            1f);

        SpriteRenderer rend = GetComponent<SpriteRenderer>();
        if (rend == null) rend = gameObject.AddComponent<SpriteRenderer>();

        rend.sprite = sprite;
    }

    public void ClearGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = false;
            }
        }
        UpdateVisuals();
    }

    void RandomizeGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = Random.value > 0.95f;
            }
        }
        UpdateVisuals();
    }

    void Step()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int aliveNeighbors = CountAliveNeighbors(x, y);
                bool alive = grid[x, y];

                if (alive && (aliveNeighbors < 2 || aliveNeighbors > 3))
                    nextGrid[x, y] = false; // Muere
                else if (!alive && aliveNeighbors == 3)
                    nextGrid[x, y] = true;  // Nace
                else
                    nextGrid[x, y] = alive; // Se mantiene
            }
        }

        // Swap grids
        var temp = grid;
        grid = nextGrid;
        nextGrid = temp;
    }

    int CountAliveNeighbors(int x, int y)
    {
        int count = 0;

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                {
                    if (grid[nx, ny]) count++;
                }
            }
        }

        return count;
    }

    void HandleMouseClick()
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        ToggleCellAtWorld(worldPos);
    }

    void ToggleCellAtWorld(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x);
        int y = Mathf.FloorToInt(worldPos.y);

        if (x < 0 || x >= width || y < 0 || y >= height)
            return;

        grid[x, y] = !grid[x, y];
        UpdateVisuals();
    }



    void UpdateVisuals()
    {
        for (int y = 0; y < height; y++)
        {
            int row = y * width;
            for (int x = 0; x < width; x++)
            {
                pixels[row + x] = grid[x, y] ? AliveColor : DeadColor;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
    }
}
