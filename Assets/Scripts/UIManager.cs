
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject boardRect;
    [SerializeField] private GameManager gamemanager;
    [SerializeField] private TextMeshProUGUI winnertext;
    [SerializeField] private TextMeshProUGUI playerturntext;
    [SerializeField] private TextMeshProUGUI turntext;
    [SerializeField] private TextMeshProUGUI forbiddentext;

    // マウス座標を盤面の整数座標に変換
    public Vector2Int TransPos(Vector3 mousePos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        Vector3 localPos =
            boardRect.transform.InverseTransformPoint(worldPos);

        SpriteRenderer sr = boardRect.GetComponent<SpriteRenderer>();

        Bounds bounds = sr.sprite.bounds;

        float cellWidth = bounds.size.x / 15f;
        float cellHeight = bounds.size.y / 15f;

        int x = Mathf.FloorToInt(
            (localPos.x - bounds.min.x) / cellWidth
        );

        int y = Mathf.FloorToInt(
            (localPos.y - bounds.min.y) / cellHeight
        );

        if (x < 0 || x >= 15 || y < 0 || y >= 15)
        {
            return new Vector2Int(-1, -1);
        }

        return new Vector2Int(x, y);
    }

    public void ShowPlayer(int turn)
    {
        if (turn == 0)
        {
            playerturntext.text = "先攻";
        }
        else if (turn == 1)
        {
            playerturntext.text = "後攻";
        }
    }

    public void ShowWinner(int winner)
    {
        if (winner == 0)
        {
            winnertext.text = "先行 の 勝ち";
        }
        else if (winner == 1)
        {
            winnertext.text = "後攻 の 勝ち";
        }

        winnertext.gameObject.SetActive(true);
    }

    public void ShowTurn(int turn)
    {
        turntext.text = turn + "TURN";
    }

    public void DeleteWinner()
    {
        winnertext.gameObject.SetActive(false);
    }

    public void Forbidden()
    {
        forbiddentext.gameObject.SetActive(true);
    }

    public void DeleteForbidden()
    {
        forbiddentext.gameObject.SetActive(false);
    }
}
