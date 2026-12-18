using System.Collections.Generic;
using UnityEngine;

public enum StoneColor
{
    Empty,
    Black,
    White,
}

public class PieceInformation
{
    public int color;
    public Vector2Int coordinate;

}

public class BoardManager
{
    // 盤面の大きさ
    public const int BoardSize = 15;

    // 石の状態
    // public const int Empty = 0;
    // public const int Black = 1;
    // public const int White = 2;

    

    Stack<PieceInformation> MoveHistory = new Stack<PieceInformation>();
    Stack<PieceInformation> TemporaryMoves = new Stack<PieceInformation>();

    // 15×15の盤面データ
    private int[,] Board = new int[BoardSize, BoardSize];

    // 盤面の石の数
    private int StoneNum = 0;

    // ゲーム終了かどうかを示す
    private bool gameover = false;


    private bool IsinBoard(int x, int y)
    {
        if (x >= 0 && x < BoardSize && y >= 0 && y < BoardSize)
            return true;
        return false;
    }

    //指定位置の盤面状況を出力：範囲外なら-1を返す
    public int BoardState(int x, int y)
    {
        if (IsinBoard(x, y))
            return Board[x, y];
        else
            return -1;
    }

    //石を置ければtrue、置けなければfalseを返す(禁じ手判定や手番管理はGameManagerで合成すること)
    public bool Put(int x, int y, int color)
    {
        //探索にPut使用不可
        if (TemporaryMoves.Count > 0)
            return false;

        if (gameover == false && IsinBoard(x, y))
        {
            if ((Board[x, y] == (int)StoneColor.Empty)
                && (color == (int)StoneColor.Black || color == (int)StoneColor.White))
            {
                bool win = WinLoss(x, y, color);

                Board[x, y] = color;
                StoneNum++;
                PieceInformation prefermove = new PieceInformation();
                prefermove.color = color;
                prefermove.coordinate = new Vector2Int(x, y);
                MoveHistory.Push(prefermove);
                if (win || IsDraw())
                    gameover = true;
                return true;
            }
        }
        return false;
    }

    //盤面全体が空きならtrue、石があったらfalse
    public bool IsBoardEmpty()
    {
        return StoneNum == 0;
    }

    //指定マスが空きならtrue、石があったらfalse
    public bool IsSquareEmpty(int x, int y)
    {
        if (BoardState(x, y) == (int)StoneColor.Empty)
            return true;
        return false;
    }

    //指定方向に同じ手番石がいくつ続いているか:置く前も置いた後も判定できる
    private int NumberInLine(int x, int y, int color, int dx, int dy)
    {
        int num;
        int i;

        if (IsinBoard(x, y) && ((Board[x, y] == (int)StoneColor.Empty) || (Board[x, y] == color)))
            num = 1;
        else
            return -1;


        switch ((dx, dy))
        {
            case (1, 0):
                for (i = 1; (x + i < BoardSize) && (Board[x + i, y] == color); i++)
                    num++;
                for (i = 1; (x - i >= 0) && (Board[x - i, y] == color); i++)
                    num++;
                break;

            case (0, 1):
                for (i = 1; (y + i < BoardSize) && (Board[x, y + i] == color); i++)
                    num++;
                for (i = 1; (y - i >= 0) && (Board[x, y - i] == color); i++)
                    num++;
                break;

            case (1, 1):
                for (i = 1; (x + i < BoardSize) && (y + i < BoardSize) && (Board[x + i, y + i] == color); i++)
                    num++;
                for (i = 1; (x - i >= 0) && (y - i >= 0) && (Board[x - i, y - i] == color); i++)
                    num++;
                break;
            case (1, -1):
                for (i = 1; (x + i < BoardSize) && (y - i >= 0) && (Board[x + i, y - i] == color); i++)
                    num++;
                for (i = 1; (x - i >= 0) && (y + i < BoardSize) && (Board[x - i, y + i] == color); i++)
                    num++;
                break;

            default:
                num = -1;
                break;
        }
        return num;
    }

    //勝敗判定（石を置く前）
    public bool WinLoss(int x, int y, int color)
    {
        if (IsinBoard(x, y) && (Board[x, y] == (int)StoneColor.Empty))
        {
            if (color == (int)StoneColor.Black)
            {
                if ((NumberInLine(x, y, color, 1, 0) == 5)
                || (NumberInLine(x, y, color, 0, 1) == 5)
                || (NumberInLine(x, y, color, 1, 1) == 5)
                || (NumberInLine(x, y, color, 1, -1) == 5))
                    return true;
            }
            else if (color == (int)StoneColor.White)
            {
                if ((NumberInLine(x, y, color, 1, 0) >= 5)
                || (NumberInLine(x, y, color, 0, 1) >= 5)
                || (NumberInLine(x, y, color, 1, 1) >= 5)
                || (NumberInLine(x, y, color, 1, -1) >= 5))
                    return true;
            }
        }
        return false;
    }

    //長連判定(true:長連,false:長連なし)
    public bool IsOverline(int x, int y, int color)
    {
        if (IsinBoard(x, y) && (color == (int)StoneColor.Black) && (Board[x, y] == (int)StoneColor.Empty || Board[x, y] == color)
            && ((NumberInLine(x, y, color, 1, 0) >= 6)
            || (NumberInLine(x, y, color, 0, 1) >= 6)
            || (NumberInLine(x, y, color, 1, 1) >= 6)
            || (NumberInLine(x, y, color, 1, -1) >= 6)))
            return true;
        else
            return false;
    }


    //四の形を識別する構造体(四を作っている4つの石の位置)
    private struct FourPattern : System.IEquatable<FourPattern>
    {
        public int a;
        public int b;
        public int c;
        public int d;

        public FourPattern(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

        //HashSet,Dictionary が実際に使う比較
        public bool Equals(FourPattern other)
        {
            return a == other.a && b == other.b && c == other.c && d == other.d;
        }

        //objectのEquals の差し替え。他のコードがobjectとして比べる時用(今回使われないが安全のため)
        public override bool Equals(object obj)
        {
            return obj is FourPattern other && Equals(other);
        }

        //ハッシュ値
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = a;
                hash = hash * 31 + b;
                hash = hash * 31 + c;
                hash = hash * 31 + d;
                return hash;
            }
        }
    }

    //座標を1つの整数にする
    private int Position(int x, int y)
    {
        return x * BoardSize + y;
    }

    //4つの石の位置を小さい順に並べてFourPatternにする
    private FourPattern SortFour(int a, int b, int c, int d)
    {
        if (a > b) Swap(ref a, ref b);
        if (c > d) Swap(ref c, ref d);
        if (a > c) Swap(ref a, ref c);
        if (b > d) Swap(ref b, ref d);
        if (b > c) Swap(ref b, ref c);

        return new FourPattern(a, b, c, d);
    }

    private void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    //勝ち位置(x,y)を含む五のうち、(DX,DY)を含むものから、勝ち位置以外の4つの石を取り出す
    private bool GetFourPattern(int x, int y, int dx, int dy, int DX, int DY, out FourPattern pattern)
    {
        pattern = default;

        for (int i = -4; i <= 0; i++)
        {
            int count = 0;
            bool containsTarget = false;
            int[] positions = new int[4];

            for (int j = 0; j < 5; j++)
            {
                int px = x + (i + j) * dx;
                int py = y + (i + j) * dy;

                if (!IsinBoard(px, py) || (Board[px, py] != (int)StoneColor.Black))
                    break;

                if (px == DX && py == DY)
                    containsTarget = true;

                // 勝ち位置は4つの石に含めない
                if (px != x || py != y)
                {
                    if (count >= 4)
                        break;

                    positions[count++] = Position(px, py);
                }
            }

            if (count == 4 && containsTarget)
            {
                pattern = SortFour(positions[0], positions[1], positions[2], positions[3]);
                return true;
            }
        }

        return false;
    }


    //指定座標に置いたら指定方向に四がいくつ作れるか(dx,dyを1,0 0,1 1,1 1,-1で方向指定)
    private int CountFour(int x, int y, int color, int dx, int dy)
    {
        if (!IsinBoard(x, y) || (Board[x, y] != (int)StoneColor.Empty) || (color != (int)StoneColor.Black))
            return 0;

        // 同じ四を重複して数えないための記録
        HashSet<FourPattern> patterns = new HashSet<FourPattern>();

        // 候補手を仮置き
        Board[x, y] = color;

        try
        {
            for (int i = -4; i <= 4; i++)
            {
                int tx = x + i * dx;
                int ty = y + i * dy;

                if (!IsinBoard(tx, ty) || (Board[tx, ty] != (int)StoneColor.Empty))
                    continue;

                // 五を作れるか調べる
                Board[tx, ty] = color;

                try
                {
                    if (NumberInLine(tx, ty, color, dx, dy) == 5)
                    {
                        if (GetFourPattern(tx, ty, dx, dy, x, y, out FourPattern pattern))
                            patterns.Add(pattern);
                    }
                }
                finally
                {
                    // 五を調べるための仮置きを解除
                    Board[tx, ty] = (int)StoneColor.Empty;
                }
            }
        }
        finally
        {
            // 候補手の仮置きを解除
            Board[x, y] = (int)StoneColor.Empty;
        }

        return patterns.Count;
    }

    //達四(勝ち位置が2つある四)ができるか
    //x,y:置く場所  DX,DY:四に含めたい石
    private bool IsOpenFour(int x, int y, int color, int dx, int dy, int DX, int DY)
    {
        if (!IsinBoard(x, y) || (Board[x, y] != (int)StoneColor.Empty) || (color != (int)StoneColor.Black))
            return false;

        // 四ごとの勝ち位置の数を記録
        Dictionary<FourPattern, int> patterns = new Dictionary<FourPattern, int>();

        Board[x, y] = color;

        try
        {
            for (int i = -4; i <= 4; i++)
            {
                int tx = x + i * dx;
                int ty = y + i * dy;

                if (!IsinBoard(tx, ty) || (Board[tx, ty] != (int)StoneColor.Empty))
                    continue;

                Board[tx, ty] = color;

                try
                {
                    if (NumberInLine(tx, ty, color, dx, dy) == 5)
                    {
                        if (GetFourPattern(tx, ty, dx, dy, DX, DY, out FourPattern pattern))
                        {
                            if (patterns.ContainsKey(pattern))
                                patterns[pattern]++;
                            else
                                patterns.Add(pattern, 1);
                        }
                    }
                }
                finally
                {
                    Board[tx, ty] = (int)StoneColor.Empty;
                }
            }
        }
        finally
        {
            Board[x, y] = (int)StoneColor.Empty;
        }

        foreach (int count in patterns.Values)
        {
            if (count >= 2)
                return true;
        }

        return false;
    }

    //四四判定関数
    private bool IsDoubleFour(int x, int y, int color)
    {
        int FourNum = 0;
        FourNum += CountFour(x, y, color, 1, 0);
        FourNum += CountFour(x, y, color, 0, 1);
        FourNum += CountFour(x, y, color, 1, 1);
        FourNum += CountFour(x, y, color, 1, -1);

        if (FourNum >= 2)
            return true;
        else
            return false;
    }

    //指定座標に置いたら指定方向に三ができるか(dx,dyを1,0 0,1 1,1 1,-1で方向指定)
    private bool CountThree(int x, int y, int color, int dx, int dy)
    {
        if (!IsinBoard(x, y) || (Board[x, y] != (int)StoneColor.Empty) || (color != (int)StoneColor.Black))
            return false;

        Board[x, y] = color;

        try
        {
            for (int i = -3; i <= 3; i++)
            {
                int tx = x + i * dx;
                int ty = y + i * dy;

                if (!IsinBoard(tx, ty) || (Board[tx, ty] != (int)StoneColor.Empty))
                    continue;

                //拡張手が同時に五を作るなら除外
                if (WinLoss(tx, ty, color))
                    continue;

                //長連・四四になる拡張手なら除外
                if (IsOverline(tx, ty, color))
                    return false;

                if (IsOpenFour(tx, ty, color, dx, dy, x, y)
                    && !IsDoubleFour(tx, ty, color)
                    && !IsDoubleThree(tx, ty, color))
                    return true;

                //if (IsOverline(tx, ty, color))
                //    return false; // この拡張先は長連になるのでスキップ（三にならない）

                //// tx,tyに置いたとき、x,yを含む達四ができるか
                //// 禁じ手の再帰判定は重いので、必ずこの判定を先にする
                //if (IsOpenFour(tx, ty, color, dx, dy, x, y))
                //    return true;

                //if (IsDoubleFour(tx, ty, color))
                //    return false;

                //if (IsDoubleThree(tx, ty, color))
                //    return false;
            }
        }
        finally
        {
            Board[x, y] = (int)StoneColor.Empty;
        }

        return false;
    }

    //三三判定関数
    private bool IsDoubleThree(int x, int y, int color)
    {
        int ThreeNum = 0;
        if (CountThree(x, y, color, 1, 0)) ThreeNum++;
        if (CountThree(x, y, color, 0, 1)) ThreeNum++;
        if (CountThree(x, y, color, 1, 1)) ThreeNum++;
        if (CountThree(x, y, color, 1, -1)) ThreeNum++;

        if (ThreeNum >= 2)
            return true;
        else
            return false;
    }

    //禁じ手判定（石を置く前）
    public bool ForbiddenMove(int x, int y, int color)
    {
        if (!IsinBoard(x, y) || (Board[x, y] != (int)StoneColor.Empty) || (color != (int)StoneColor.Black))
            return false;

        // 五ができるなら禁じ手ではない
        if (WinLoss(x, y, color))
            return false;

        if (IsOverline(x, y, color)
            || IsDoubleFour(x, y, color)
            || IsDoubleThree(x, y, color))
            return true;

        return false;
    }

    //ゲーム終了判定
    public bool IsGameOver()
    {
        return gameover;
    }

    //引き分け判定（石をおいた後）
    private bool IsDraw()
    {
        return (StoneNum >= BoardSize * BoardSize);
    }

    //1手戻る
    public bool DoOver()
    {
        //探索にDoOver使用不可
        if (TemporaryMoves.Count > 0)
            return false;

        if (MoveHistory.Count <= 0)
            return false;

        PieceInformation lastmove = MoveHistory.Peek();

        int x = lastmove.coordinate.x;
        int y = lastmove.coordinate.y;

        if (!IsinBoard(x, y) || Board[x, y] != lastmove.color)
            return false;

        MoveHistory.Pop();
        Board[x, y] = (int)StoneColor.Empty;
        StoneNum--;

        if (gameover)
            gameover = false;

        return true;
    }

    //盤面を最初の状態に戻す
    public void ResetBoard()
    {
        System.Array.Clear(Board, 0, Board.Length);
        StoneNum = 0;
        gameover = false;
        MoveHistory.Clear();
        TemporaryMoves.Clear();
    }

    //盤面をコピーしたインスタンスを作る
    public BoardManager CopyBoard()
    {
        BoardManager copy = new BoardManager();

        //盤面をコピー
        for (int x = 0; x < BoardSize; x++)
        {
            for (int y = 0; y < BoardSize; y++)
            {
                copy.Board[x, y] = Board[x, y];
            }
        }

        //石の数とゲーム終了状態をコピー
        copy.StoneNum = StoneNum;
        copy.gameover = gameover;

        //着手履歴をコピー
        PieceInformation[] moves = MoveHistory.ToArray();

        for (int i = moves.Length - 1; i >= 0; i--)
        {
            PieceInformation CopyMove = new PieceInformation();

            CopyMove.color = moves[i].color;
            CopyMove.coordinate = moves[i].coordinate;

            copy.MoveHistory.Push(CopyMove);
        }

        // 探索用の着手履歴をコピー
        PieceInformation[] temporaryMoves = TemporaryMoves.ToArray();

        for (int i = temporaryMoves.Length - 1; i >= 0; i--)
        {
            PieceInformation TempCopyMove = new PieceInformation();

            TempCopyMove.color = temporaryMoves[i].color;
            TempCopyMove.coordinate = temporaryMoves[i].coordinate;

            copy.TemporaryMoves.Push(TempCopyMove);
        }

        return copy;
    }

    public bool TemporaryPut(int x, int y, int color)
    {
        // 座標と色の確認
        if (!IsinBoard(x, y)
            || !IsSquareEmpty(x, y)
            || (color != (int)StoneColor.Black && color != (int)StoneColor.White))
        {
            return false;
        }

        // 盤面に仮置き
        Board[x, y] = color;
        StoneNum++;

        // 探索用の履歴に追加
        TemporaryMoves.Push(new PieceInformation
        {
            color = color,
            coordinate = new Vector2Int(x, y)
        });

        return true;
    }

    public bool UndoTemporaryPut()
    {
        // 取り消す石が存在しない場合
        if (TemporaryMoves.Count == 0)
            return false;

        // 最後に仮置きした石を取得
        PieceInformation move = TemporaryMoves.Pop();

        // 盤面から石を取り除く
        int x = move.coordinate.x;
        int y = move.coordinate.y;

        Board[x, y] = (int)StoneColor.Empty;
        StoneNum--;

        return true;
    }

}