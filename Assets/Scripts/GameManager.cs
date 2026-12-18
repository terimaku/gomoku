
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject whiteprefab;
    [SerializeField] private GameObject blackprefab;
    [SerializeField] private UIManager uimanager;
    private BoardManager boardmanager = new BoardManager();

    private List<GameObject> Stones = new();
    private GameObject stone;

    private int playercolor;
    private int turn;
    private bool isGameFinished = false;
    private bool isCPUturn;
    private Vector2Int Position;
    private int gameMode;
    private int firstPlayer;

    void Start()
    {
        gameMode = PlayerPrefs.GetInt("GameMode", 0);
        firstPlayer = PlayerPrefs.GetInt("FirstPlayer", 0);

        playercolor = 1;
        ResetGame();

        UpdateCPUTurn();

        if (gameMode == 0)
        {
            Debug.Log("プレイヤー同士の対戦");
        }
        else if (gameMode == 1)
        {
            Debug.Log("CPUとの対戦");
        }
    }

    void Update()
    {   
        if(Input.GetKeyDown(KeyCode.R))
        {
            ResetGame();
            uimanager.DeleteWinner();
            isGameFinished = false;
            return;
        }

        if(isGameFinished)//ゲーム終了後は操作を受け付けない
        {
            return;
        }

        if (isCPUturn)
        {
            return;
        }

        if ((turn % 2) == 0)
        {
            if (playercolor == 1) PlayerTurn(playercolor);
            else PlayerTurn(3 - playercolor);
        }
        else
        {
            if (playercolor == 2) PlayerTurn(playercolor);
            else PlayerTurn(3 - playercolor);
        }
    }

    private void PlayerTurn(int color)
    {
        if (!isCPUturn)
        {
            // マウス左クリック
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePos = Input.mousePosition;

                // マウス座標を盤面の座標に変換
                Position = uimanager.TransPos(mousePos);

                // GameManagerに座標を渡す
                PlaceStone(Position.x, Position.y, color);
                uimanager.ShowTurn(turn);
                uimanager.ShowPlayer(turn % 2);
            }
        }
    }

    // UIManagerから呼び出される
    public void PlaceStone(int x, int y,int color)
    {
        if (Position.x < 0 || Position.y < 0)
        {
            return;
        }

        if (isGameFinished)//ゲーム終了後は石を置けない
        {
            return;
        }


        Debug.Log($"X: {x}, Y: {y}");

        // ゲームの進行処理
        int result = main(x, y, color);

        switch (result)
        {
            // 配置失敗
            case 0:
                Debug.Log("この場所には石を置けません。");
                uimanager.DeleteForbidden();
                return;

            // 勝利
            case 1:
                //Debug.Log(playerturn == 0 ? "1Pの勝利" : "2Pの勝利");
                uimanager.ShowWinner(turn % 2);
                isGameFinished = true;
                uimanager.DeleteForbidden();
                break;

            // ゲーム続行
            case 2:
                uimanager.DeleteForbidden();
                break;

            // 引き分け
            case 3:
                Debug.Log("引き分けです");
                isGameFinished = true;
                uimanager.DeleteForbidden();
                break;

            // 禁じ手
            case 4:
                Debug.Log("禁じ手です。");
                uimanager.Forbidden();
                return;
        }

        // 石の生成
        switch (color)
        {
            case 1:
                stone = Instantiate(
                    blackprefab,
                    new Vector3(x - 7, y - 7, 0),
                    Quaternion.identity
                );
                Stones.Add(stone);
                break;

            case 2:
                stone = Instantiate(
                    whiteprefab,
                    new Vector3(x - 7, y - 7, 0),
                    Quaternion.identity
                );
                Stones.Add(stone);
                break;
        }

        Debug.Log($"メインの返り値:{result}");

        // 手番交代
        turn++;
        UpdateCPUTurn();
    }

    // ゲーム進行のメイン処理
    // 0:配置失敗 1:勝利 2:続行 3:引き分け 4:禁じ手
    private int main(int x, int y, int color)
    {
        // ゲーム終了・範囲外・石がある・色が不正
        if (isGameFinished
            || boardmanager.BoardState(x, y) != (int)StoneColor.Empty
            || (color != 1 && color != 2))
        {
            return 0;
        }

        // 禁じ手判定（石を置く前）
        if (boardmanager.ForbiddenMove(x, y, color))
        {
            return 4;
        }

        // 勝敗判定（石を置く前）
        bool win = boardmanager.WinLoss(x, y, color);

        // 実際に石を配置
        if (!boardmanager.Put(x, y, color))
        {
            return 0;
        }

        // 勝利
        if (win)
        {
            return 1;
        }

        // 引き分け
        if (boardmanager.IsGameOver())
        {
            return 3;
        }

        // ゲーム続行
        return 2;
    }
    
    public void UpdateCPUTurn()
    {
        if (gameMode == 0)
        {
            isCPUturn = false;
        }
        else
        {
            isCPUturn = (turn % 2) != firstPlayer;
        }
    }
// ゲームのリセット
public void ResetGame()
    {
        turn = 0;

        boardmanager.ResetBoard();
        uimanager.DeleteForbidden();

        foreach (GameObject stone in Stones)
        {
            Destroy(stone);
        }

        Stones.Clear();

        uimanager.ShowTurn(turn);
        uimanager.ShowPlayer(turn % 2);
        uimanager.DeleteWinner();

        isGameFinished = false;

        Debug.Log("ゲームをリセットしました");
    }
}
