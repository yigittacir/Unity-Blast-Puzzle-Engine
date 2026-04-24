using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class ColorSprites
{
    public string colorName;
    public Sprite defaultSprite, spriteA, spriteB, spriteC;
}

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Board Ayarları (Case M ve N)")]
    [Range(2, 10)] public int M = 10; //Satır sayısı
    [Range(2, 10)] public int N = 8; //Sütun sayısı
    [Range(1, 6)] public int K = 6; //Renk sayısı

    [Header("Oyun Kuralları")]
    public int minMatchCount = 2; // Minimum eşleşme sayısı

    [Header("İkon Limitleri")]
    public int A = 4; public int B = 7; public int C = 9; // İkon değişim limitleri

    [Header("Animasyon ve Hız")]
    public float fallSpeed = 10f; // Düşme hızı

    [Header("UI ve Efektler")]
    public TMPro.TextMeshProUGUI scoreText;
    public TMPro.TextMeshProUGUI alertText;
    public GameObject explosionPrefab;

    public List<ColorSprites> colorDatabase;
    public GameObject blockPrefab;

    private Block[,] board;
    private bool isProcessing = false;
    private int currentScore = 0;

    void Awake() { Instance = this; }
    void Start()
    {
        GenerateBoard();
        if (alertText != null) alertText.gameObject.SetActive(false);
        UpdateScoreUI();
    }

    void GenerateBoard()
    {
        board = new Block[N, M];
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++) { SpawnBlock(x, y, false); }
        }
        UpdateAllIcons();
        CheckDeadlock();
    }

    void SpawnBlock(int x, int y, bool fromTop)
    {
        float startY = fromTop ? M + 1 : y;
        GameObject newBlock = Instantiate(blockPrefab, new Vector3(x, startY, 0), Quaternion.identity, transform);
        Block script = newBlock.GetComponent<Block>();
        script.colorType = Random.Range(0, K);
        board[x, y] = script;
    }

    public void OnBlockClick(Block clickedBlock)
    {
        if (isProcessing) return;

        int startX = -1, startY = -1;
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                if (board[x, y] == clickedBlock) { startX = x; startY = y; break; }
            }
        }

        if (startX == -1) return;

        List<Block> group = GetGroup(startX, startY);
        if (group.Count >= minMatchCount)
        {
            foreach (Block b in group) { PopBlock(b); }
            StartCoroutine(HandleBoardUpdate());
        }
    }

    void PopBlock(Block b)
    {
        currentScore += 10;
        UpdateScoreUI();

        if (explosionPrefab != null)
        {
            // Efekti oluştur
            GameObject effect = Instantiate(explosionPrefab, b.transform.position, Quaternion.identity);
        }

        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                if (board[x, y] == b) { board[x, y] = null; break; }
            }
        }
        Destroy(b.gameObject);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + currentScore;
    }

    IEnumerator HandleBoardUpdate()
    {
        isProcessing = true;
        // Yerçekimi
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                if (board[x, y] == null)
                {
                    for (int nextY = y + 1; nextY < M; nextY++)
                    {
                        if (board[x, nextY] != null)
                        {
                            board[x, y] = board[x, nextY];
                            board[x, nextY] = null;
                            break;
                        }
                    }
                }
            }
        }
        // Doldurma
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                if (board[x, y] == null) SpawnBlock(x, y, true);
            }
        }
        // Animasyon
        bool stillMoving = true;
        while (stillMoving)
        {
            stillMoving = false;
            for (int x = 0; x < N; x++)
            {
                for (int y = 0; y < M; y++)
                {
                    if (board[x, y] != null)
                    {
                        Vector3 target = new Vector3(x, y, 0);
                        if (Vector3.Distance(board[x, y].transform.position, target) > 0.01f)
                        {
                            board[x, y].transform.position = Vector3.MoveTowards(board[x, y].transform.position, target, Time.deltaTime * fallSpeed);
                            stillMoving = true;
                        }
                        else { board[x, y].transform.position = target; }
                    }
                }
            }
            yield return null;
        }
        UpdateAllIcons();
        CheckDeadlock();
        isProcessing = false;
    }

    public List<Block> GetGroup(int startX, int startY)
    {
        List<Block> group = new List<Block>();
        if (board[startX, startY] == null) return group;

        int color = board[startX, startY].colorType;
        Queue<Vector2Int> checkQueue = new Queue<Vector2Int>();
        checkQueue.Enqueue(new Vector2Int(startX, startY));
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        while (checkQueue.Count > 0)
        {
            Vector2Int curr = checkQueue.Dequeue();
            if (visited.Contains(curr)) continue;
            visited.Add(curr);
            group.Add(board[curr.x, curr.y]);

            int[] dx = { 1, -1, 0, 0 }, dy = { 0, 0, 1, -1 };
            for (int i = 0; i < 4; i++)
            {
                int nx = curr.x + dx[i], ny = curr.y + dy[i];
                if (nx >= 0 && nx < N && ny >= 0 && ny < M && board[nx, ny] != null)
                {
                    if (board[nx, ny].colorType == color && !visited.Contains(new Vector2Int(nx, ny)))
                        checkQueue.Enqueue(new Vector2Int(nx, ny));
                }
            }
        }
        return group;
    }

    public void UpdateAllIcons()
    {
        HashSet<Block> checkedOnes = new HashSet<Block>();
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                if (board[x, y] == null || checkedOnes.Contains(board[x, y])) continue;
                List<Block> group = GetGroup(x, y);
                Sprite target;
                int cType = board[x, y].colorType;
                if (group.Count >= C) target = colorDatabase[cType].spriteC;
                else if (group.Count >= B) target = colorDatabase[cType].spriteB;
                else if (group.Count >= A) target = colorDatabase[cType].spriteA;
                else target = colorDatabase[cType].defaultSprite;

                foreach (Block b in group) { b.UpdateVisual(target); checkedOnes.Add(b); }
            }
        }
    }

    void CheckDeadlock()
    {
        int bestMatch = 0;
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++)
            {
                if (board[x, y] == null) continue;
                int size = GetGroup(x, y).Count;
                if (size > bestMatch) bestMatch = size;
                if (size >= minMatchCount) return;
            }
        }
        StartCoroutine(ShuffleRoutine());
    }

    IEnumerator ShuffleRoutine()
    {
        isProcessing = true;
        if (alertText != null) alertText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        if (alertText != null) alertText.gameObject.SetActive(false);

        List<int> colors = new List<int>();
        foreach (Block b in board) colors.Add(b.colorType);

        for (int i = 0; i < colors.Count; i++)
        {
            int temp = colors[i], rnd = Random.Range(i, colors.Count);
            colors[i] = colors[rnd]; colors[rnd] = temp;
        }

        int idx = 0;
        for (int x = 0; x < N; x++)
        {
            for (int y = 0; y < M; y++) { board[x, y].colorType = colors[idx++]; }
        }

        UpdateAllIcons();
        CheckDeadlock();
        isProcessing = false;
    }
}