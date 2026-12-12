using UnityEngine;

/// <summary>
/// Public lighter API. Use() ignites a gas room through its threshold
/// gate; no keyboard key is registered here.
/// </summary>
[DisallowMultipleComponent]
public class Lighter : MonoBehaviour
{
    public float igniteRange = 1.5f;
    public GasRoom targetRoom;
    public bool emitNoise = true;

    public bool Use()
    {
        GasRoom room = targetRoom;

        if (room == null)
            room = FindRoomInRange();

        bool ignited = room != null && room.TryIgnite();

        if (emitNoise)
        {
            NoiseSystem.EmitInteraction(
                transform.position,
                gameObject
            );
        }

        return ignited;
    }

    private GasRoom FindRoomInRange()
    {
        GasRoom[] rooms = FindObjectsOfType<GasRoom>();
        GasRoom best = null;
        float bestDistance = Mathf.Max(0.01f, igniteRange);

        for (int i = 0; i < rooms.Length; i++)
        {
            GasRoom room = rooms[i];

            if (room == null)
                continue;

            Vector2 closest = room.RoomBounds.ClosestPoint(
                transform.position
            );

            float distance = Vector2.Distance(
                transform.position,
                closest
            );

            if (distance <= bestDistance)
            {
                bestDistance = distance;
                best = room;
            }
        }

        return best;
    }
}
