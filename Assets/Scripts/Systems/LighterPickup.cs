using UnityEngine;

/// <summary>
/// Pickup for the player's lighter. Works by distance; no trigger or tag
/// is required. The prompt and visual are optional child objects.
/// </summary>
[DisallowMultipleComponent]
public class LighterPickup : MonoBehaviour
{
    public float pickupRadius = 1.5f;
    public GameObject prompt;
    public GameObject visual;

    private const float SearchInterval = 1f;
    private const float GasSearchInterval = 0.5f;

    private Lighter playerLighter;
    private GasCanister[] gasCanisters;
    private float nextPlayerSearchTime;
    private float nextGasSearchTime;
    private bool wasInRange;
    private bool acquired;
    private bool promptVisible;

    private void Awake()
    {
        playerLighter = FindObjectOfType<Lighter>();

        if (prompt != null && prompt != gameObject)
            prompt.SetActive(false);
    }

    private void OnDisable()
    {
        ShowPrompt(false);
    }

    private void Update()
    {
        if (acquired)
            return;

        Lighter lighter = GetPlayerLighter();

        if (lighter == null)
        {
            ShowPrompt(false);
            return;
        }

        float radius = Mathf.Max(0.01f, pickupRadius);
        float distance = Vector2.Distance(
            transform.position,
            lighter.transform.position
        );

        if (distance > radius)
        {
            wasInRange = false;
            ShowPrompt(false);
            return;
        }

        if (!wasInRange)
        {
            wasInRange = true;
            RefreshGasCanisters();
        }

        bool eligible = lighter.CanAcquire() &&
                        !HasGasCompetition(lighter);

        ShowPrompt(eligible);

        if (!eligible || !Input.GetKeyDown(KeyCode.E))
            return;

        // Gas has priority for the same E press.
        if (HasGasCompetition(lighter, true))
        {
            ShowPrompt(false);
            return;
        }

        if (!lighter.TryAcquire())
        {
            ShowPrompt(false);
            return;
        }

        acquired = true;
        ShowPrompt(false);

        if (visual != null && visual != gameObject)
            visual.SetActive(false);

        gameObject.SetActive(false);
    }

    private Lighter GetPlayerLighter()
    {
        if (playerLighter != null)
            return playerLighter;

        if (Time.unscaledTime < nextPlayerSearchTime)
            return null;

        playerLighter = FindObjectOfType<Lighter>();
        nextPlayerSearchTime = Time.unscaledTime + SearchInterval;

        return playerLighter;
    }

    private bool HasGasCompetition(Lighter lighter, bool forceRefresh = false)
    {
        if (forceRefresh ||
            gasCanisters == null ||
            Time.unscaledTime >= nextGasSearchTime)
        {
            RefreshGasCanisters();
        }

        Transform player = lighter.transform;

        for (int i = 0; i < gasCanisters.Length; i++)
        {
            GasCanister canister = gasCanisters[i];

            if (canister == null ||
                !canister.isActiveAndEnabled ||
                canister.player != player ||
                canister.gasRoom == null)
                continue;

            float distance = Vector2.Distance(
                player.position,
                canister.transform.position
            );

            if (distance <= canister.interactRange)
                return true;
        }

        return false;
    }

    private void RefreshGasCanisters()
    {
        gasCanisters = FindObjectsOfType<GasCanister>(true);
        nextGasSearchTime = Time.unscaledTime + GasSearchInterval;
    }

    private void ShowPrompt(bool show)
    {
        if (prompt == null || prompt == gameObject)
            return;

        if (promptVisible == show && prompt.activeSelf == show)
            return;

        promptVisible = show;
        prompt.SetActive(show);
    }
}
