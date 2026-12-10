
using UnityEngine;

public class BallGimmickTrigger : MonoBehaviour
{
    private BallChase ball;
    private Transform player;
    private bool triggered;

    public void Initialize(
        BallChase target,
        Transform playerTransform)
    {
        ball = target;
        player = playerTransform;

        Debug.Log("トリガー初期化完了");
        Debug.Log("Ball：" + ball);
        Debug.Log("Player：" + player);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("侵入したObject：" + other.name);

        CheckPlayer(other);
    }

    private void OnTriggerStay(Collider other)
    {
        CheckPlayer(other);
    }

    private void CheckPlayer(Collider other)
    {
        if (triggered) return;

        if (ball == null)
        {
            Debug.LogError("Ballが設定されていません");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Playerが設定されていません");
            return;
        }

        // Player本体または子Objectを判定
        bool isPlayer =
            other.transform == player ||
            other.transform.IsChildOf(player);

        if (!isPlayer) return;

        Debug.Log("Playerを検知しました！");

        triggered = true;

        ball.Activate();

        Debug.Log("ボールの起動命令を実行しました！");
    }
}
