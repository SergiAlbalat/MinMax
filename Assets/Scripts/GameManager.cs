using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public enum States
{
    CanMove,
    CantMove
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public BoxCollider2D collider;
    public GameObject token1, token2;
    public int Size = 3;
    public int[,] Matrix;
    [SerializeField] private States state = States.CanMove;
    public Camera camera;
    void Start()
    {
        Instance = this;
        Matrix = new int[Size, Size];
        Calculs.CalculateDistances(collider, Size);
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                Matrix[i, j] = 0; // 0: desocupat, 1: fitxa jugador 1, -1: fitxa IA;
            }
        }
    }
    private void Update()
    {
        if (state == States.CanMove)
        {
            Vector3 m = Mouse.current.position.ReadValue();
            m.z = 10f;
            Vector3 mousepos = camera.ScreenToWorldPoint(m);
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (Calculs.CheckIfValidClick((Vector2)mousepos, Matrix))
                {
                    state = States.CantMove;
                    if(Calculs.EvaluateWin(Matrix)==2)
                        StartCoroutine(WaitingABit());
                }
            }
        }
    }
    private IEnumerator WaitingABit()
    {
        yield return new WaitForSeconds(1f);
        AIMoveMinimax();
    }
    public void RandomAI()
    {
        int x;
        int y;
        do
        {
            x = Random.Range(0, Size);
            y = Random.Range(0, Size);
        } while (Matrix[x, y] != 0);
        DoMove(x, y, -1);
        state = States.CanMove;
    }
    public void DoMove(int x, int y, int team)
    {
        Matrix[x, y] = team;
        if (team == 1)
            Instantiate(token1, Calculs.CalculatePoint(x, y), Quaternion.identity);
        else
            Instantiate(token2, Calculs.CalculatePoint(x, y), Quaternion.identity);
        int result = Calculs.EvaluateWin(Matrix);
        switch (result)
        {
            case 0:
                Debug.Log("Draw");
                break;
            case 1:
                Debug.Log("You Win");
                break;
            case -1:
                Debug.Log("You Lose");
                break;
            case 2:
                if(state == States.CantMove)
                    state = States.CanMove;
                break;
        }
    }
    private (int score, int x, int y) Minimax(int[,] board, int depth, bool isMaximizingPlayer, int alpha, int beta)
    {
        int eval = Calculs.EvaluateWin(board);
        if (eval == 1) return (10 - depth, -1, -1);
        if (eval == -1) return (-10 + depth, -1, -1);
        if (eval == 0) return (0, -1, -1);

        int bestX = -1, bestY = -1;

        if (isMaximizingPlayer)
        {
            int bestScore = int.MinValue;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (board[i, j] == 0)
                    {
                        board[i, j] = 1;
                        var (score, _, _) = Minimax(board, depth + 1, false, alpha, beta);
                        board[i, j] = 0;
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestX = i; bestY = j;
                        }
                        alpha = Mathf.Max(alpha, bestScore);
                        if (beta <= alpha) return (bestScore, bestX, bestY);
                    }
                }
            }
            return (bestScore, bestX, bestY);
        }
        else 
        {
            int bestScore = int.MaxValue;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (board[i, j] == 0)
                    {
                        board[i, j] = -1;
                        var (score, _, _) = Minimax(board, depth + 1, true, alpha, beta);
                        board[i, j] = 0;
                        if (score < bestScore)
                        {
                            bestScore = score;
                            bestX = i; bestY = j;
                        }
                        beta = Mathf.Min(beta, bestScore);
                        if (beta <= alpha) return (bestScore, bestX, bestY); 
                    }
                }
            }
            return (bestScore, bestX, bestY);
        }
    }

    public void AIMoveMinimax()
    {
        var (score, x, y) = Minimax(Matrix, 0, false, int.MinValue, int.MaxValue);
        if (x == -1 || y == -1)
        {
            RandomAI();
            return;
        }
        DoMove(x, y, -1);
        state = States.CanMove;
    }

}
