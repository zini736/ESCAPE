using UnityEngine;

public class GasCanister : MonoBehaviour
{
    [Header("交互设置")]
    public Transform player;
    public float interactRange = 1.5f;

    [Header("房间设置")]
    public GasRoom gasRoom;

    private bool isLeaking = false;

    private void Update()
    {
        if (player == null || gasRoom == null)
            return;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        // 玩家靠近并按下 E
        if (distance <= interactRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            ToggleLeak();
        }
    }

    private void ToggleLeak()
    {
        isLeaking = !isLeaking;

        if (isLeaking)
        {
            gasRoom.StartLeak(gameObject);

            Debug.Log("煤气罐阀门已打开！");
        }
        else
        {
            gasRoom.StopLeak(gameObject);

            Debug.Log("煤气罐阀门已关闭！");
        }
    }
}