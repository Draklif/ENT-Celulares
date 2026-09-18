using UnityEngine;

public class SandSim2D : MonoBehaviour
{
    public int width = 160;
    public int height = 100;
    public int stepsPerFrame = 2;
    public int spawnPerClick = 1;
    public Color32 backgroundColor = new Color32(15, 15, 20, 255);
    public Color32 sandColor = new Color32(230, 200, 120, 255);

    bool[,] grid, updated;
    Texture2D tex;
    SpriteRenderer sr;
    Color32[] pixels;
    bool preferLeft = true;

    void Start()
    {
        grid = new bool[width, height];
        updated = new bool[width, height];
        pixels = new Color32[width * height];

        tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 1f);

        if (Camera.main != null)
        {
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = height / 2f;
            Camera.main.transform.position = new Vector3(0, 0, -10);
        }
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
            for (int i = 0; i < spawnPerClick; i++) TrySpawnGrainAtMouseX();

        for (int s = 0; s < stepsPerFrame; s++) StepSimulation();
        DrawGridToTexture();
    }

    bool ScreenToGridX(out int gx)
    {
        gx = 0;
        if (Camera.main == null || sr == null || sr.sprite == null) return false;
        Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3 local = transform.InverseTransformPoint(world);
        float halfW = width * 0.5f, halfH = height * 0.5f;
        if (local.x < -halfW || local.x > halfW || local.y < -halfH || local.y > halfH) return false;
        gx = Mathf.Clamp(Mathf.FloorToInt(local.x + halfW), 0, width - 1);
        return true;
    }

    void TrySpawnGrainAtMouseX()
    {
        if (!ScreenToGridX(out int x)) return;
        for (int y = height - 1; y >= 0; y--)
            if (!grid[x, y]) { grid[x, y] = true; break; }
    }

    void StepSimulation()
    {
        System.Array.Clear(updated, 0, updated.Length);
        for (int y = height - 2; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                if (!grid[x, y] || updated[x, y]) continue;

                int by = y - 1;
                if (by >= 0)
                {
                    if (!grid[x, by]) { Move(x, y, x, by); continue; }
                    bool leftFree = (x > 0) && !grid[x - 1, by];
                    bool rightFree = (x < width - 1) && !grid[x + 1, by];

                    if (leftFree && rightFree)
                    {
                        Move(x, y, preferLeft ? x - 1 : x + 1, by);
                        preferLeft = !preferLeft;
                        continue;
                    }
                    else if (leftFree) { Move(x, y, x - 1, by); continue; }
                    else if (rightFree) { Move(x, y, x + 1, by); continue; }
                }
                updated[x, y] = true;
            }
        }
    }

    void Move(int fx, int fy, int tx, int ty)
    {
        grid[fx, fy] = false;
        grid[tx, ty] = true;
        updated[tx, ty] = true;
    }

    void DrawGridToTexture()
    {
        if (pixels == null) return;
        int i = 0;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++, i++)
                pixels[i] = grid[x, y] ? sandColor : backgroundColor;

        tex.SetPixels32(pixels);
        tex.Apply(false, false);
    }
}
