using UnityEngine;

public class GasCanister : MonoBehaviour
{
    [Header("交互设置")]
    public Transform player;
    public float interactRange = 1.5f;

    [Header("房间设置")]
    public GasRoom gasRoom;

    private bool isLeaking = false;

    public bool IsLeaking { get { return isLeaking; } }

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
            foreach (var other in FindObjectsOfType<GasCanister>())
            {
                if (other == this || !other.isActiveAndEnabled || other.player != player || other.gasRoom == null) continue;
                float d = Vector2.Distance(player.position, other.transform.position);
                if (d <= other.interactRange && (d < distance || (d == distance && other.GetInstanceID() < GetInstanceID()))) return;
            }
            ToggleLeak();
        }
    }

    public void ToggleLeak()
    {
        if (gasRoom == null || !isActiveAndEnabled) return;
        isLeaking = !isLeaking;

        if (isLeaking)
        {
            gasRoom.StartLeak(gameObject);

            NoiseSystem.EmitInteraction(
                transform.position,
                gameObject
            );

            Debug.Log("煤气罐阀门已打开！");
        }
        else
        {
            gasRoom.StopLeak(gameObject);

            NoiseSystem.EmitInteraction(
                transform.position,
                gameObject
            );

            Debug.Log("煤气罐阀门已关闭！");
        }
    }

    public void Interact()
    {
        ToggleLeak();
    }

    public void ForceClose()
    {
        ForceClose(true);
    }

    public void ForceClose(bool notifyRoom)
    {
        if (!isLeaking)
            return;

        isLeaking = false;

        if (notifyRoom && gasRoom != null)
            gasRoom.StopLeak(gameObject);
    }

    private void OnDisable()
    {
        ForceClose(true);
    }
}