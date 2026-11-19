using UnityEngine;

public class BoardGenerator : MonoBehaviour
{
    public GameObject cellPrefab;
    public Sprite lightCell;
    public Sprite darkCell;
    public float cellSize = 1f;

    void Start()
    {
        GenerateBoard();
    }

    void GenerateBoard()
    {

        float half = cellSize * 4f;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                GameObject cell = Instantiate(cellPrefab, transform);
                float px = x * cellSize - half + cellSize * 0.5f;
                float py = y * cellSize - half + cellSize * 0.5f;

                cell.transform.position = new Vector3(px, py, 0);
                cell.name = $"Cell_{x}_{y}";

                var sr = cell.GetComponent<SpriteRenderer>();
                sr.sprite = (x + y) % 2 == 0 ? lightCell : darkCell;
            }
        }
    }
}