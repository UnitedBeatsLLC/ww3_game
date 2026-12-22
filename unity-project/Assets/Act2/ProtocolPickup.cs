using UnityEngine;

/// <summary>
/// One of the three Miller Protocol pickups (Blue Serum / Z-Core / Black Bag).
/// Distance pickup (no triggers/physics) gated on the pause state, matching the
/// project's sqrMagnitude convention. On pickup it hands state to
/// <see cref="MillerProtocol"/> and hides itself (SetActive(false) keeps the
/// object in the scene for the hierarchy audit but out of the run).
/// </summary>
public class ProtocolPickup : MonoBehaviour
{
    public enum ProtocolItem { BlueSerum, ZCore, BlackBag }

    public ProtocolItem item = ProtocolItem.BlueSerum;
    public string displayName = "Blue Serum";
    public float pickupRadius = 2.5f;

    private Transform player;
    private SurvivalSystem survival;

    void Start()
    {
        var p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        survival = GetComponentInParent<SurvivalSystem>();
        if (survival == null) survival = FindFirstObjectByType<SurvivalSystem>();
    }

    void Update()
    {
        if (PauseMenu.IsPaused) return;
        if (MillerProtocol.Instance == null) return;
        if (player == null)
        {
            var p = GameObject.FindWithTag("Player");
            if (p == null) return;
            player = p.transform;
        }
        // No post-mortem looting: keep run state consistent for the HUD.
        if (survival != null && (survival.isGameOver || survival.isGameWon)) return;

        if ((transform.position - player.position).sqrMagnitude <= pickupRadius * pickupRadius)
        {
            MillerProtocol.Instance.Collect(item);
            Debug.Log($"[ProtocolPickup] Picked up {displayName}.");
            gameObject.SetActive(false);
        }
    }
}
