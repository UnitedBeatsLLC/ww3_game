using UnityEngine;

/// <summary>
/// Act 2 mission manager — THE MILLER PROTOCOL.
///
/// Structure (see docs/GAME_DESIGN.md v0.2): three collectibles, one per
/// faction/loop, all required to stabilize Kyle Miller:
///   1. Blue Serum  — Resistance lab route
///   2. Z-Core      — Alpha zombie hunt route
///   3. Black Bag   — Underground Police bribe route
/// Kyle's infection is the global clock: collect and deliver all three to his
/// hideout before it runs out or the run fails ("Kyle turned").
///
/// Why this shape: the protocol state is a single small manager so Act 2's
/// HUD, pickups, delivery and fail states all read from one source of truth.
/// Pickup/delivery interactions are distance checks (sqrMagnitude) to match
/// the project's zero-sqrt convention and avoid Rigidbody/trigger overhead.
/// </summary>
public class MillerProtocol : MonoBehaviour
{
    public static MillerProtocol Instance { get; private set; }

    [Header("The Three Things")]
    public bool hasBlueSerum = false;
    public bool hasZCore = false;
    public bool hasBlackBag = false;

    [Header("Kyle's Infection Clock")]
    public float kyleInfectionMinutes = 20f;
    public float infectionClock = 0f;   // seconds remaining

    [Header("Delivery")]
    public Transform kyleLocation;
    public float deliveryRadius = 3f;

    private SurvivalSystem survival;
    private LoganRadio radio;
    private bool completed = false;
    private bool failed = false;
    private string failReason = "";
    private bool warnedMissingKyle = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[MillerProtocol] Duplicate manager destroyed; keeping first Instance.");
            Destroy(this);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        infectionClock = kyleInfectionMinutes * 60f;
        survival = FindFirstObjectByType<SurvivalSystem>();
        radio = FindFirstObjectByType<LoganRadio>();

        if (kyleLocation == null)
        {
            Debug.LogWarning("[MillerProtocol] kyleLocation is not assigned; delivery cannot complete until it is set.");
        }

        if (radio != null)
        {
            radio.ShowMessage("Logan: \"Ethan — three things save Kyle. Blue Serum from the lab, " +
                              "the Z-Core from the Alpha, the Black Bag from the police. Move.\"");
        }
    }

    void Update()
    {
        if (completed || failed) return;
        // Re-acquire after scene attach order changes; missing refs are a wiring bug, not a silent skip.
        if (survival == null) survival = FindFirstObjectByType<SurvivalSystem>();
        if (radio == null) radio = FindFirstObjectByType<LoganRadio>();
        if (survival != null && (survival.isGameOver || survival.isGameWon)) return;
        if (PauseMenu.IsPaused) return;

        // Global fail clock — Kyle's infection waits for no one.
        infectionClock -= Time.deltaTime;
        if (infectionClock <= 0f)
        {
            infectionClock = 0f;
            Fail("KYLE TURNED BEFORE THE PROTOCOL COMPLETED");
            return;
        }

        // Delivery: standing at Kyle's hideout with all three wins the act.
        if (HasAllThree())
        {
            if (kyleLocation == null || survival == null)
            {
                if (!warnedMissingKyle)
                {
                    warnedMissingKyle = true;
                    Debug.LogWarning("[MillerProtocol] All three items held but delivery is unconfigured (kyleLocation/survival missing).");
                }
                return;
            }
            Vector3 player = survival.transform.position;
            if ((kyleLocation.position - player).sqrMagnitude <= deliveryRadius * deliveryRadius)
            {
                Complete();
            }
        }
    }

    public bool HasAllThree()
    {
        return hasBlueSerum && hasZCore && hasBlackBag;
    }

    /// <summary>Called by ProtocolPickup when the player grabs an item.</summary>
    public void Collect(ProtocolPickup.ProtocolItem item)
    {
        switch (item)
        {
            case ProtocolPickup.ProtocolItem.BlueSerum:
                hasBlueSerum = true;
                if (radio != null) radio.ShowMessage("Logan: \"Serum secured. The chemists say it holds — now the Z-Core.\"");
                break;
            case ProtocolPickup.ProtocolItem.ZCore:
                hasZCore = true;
                if (radio != null) radio.ShowMessage("Logan: \"You took the Alpha's gland. I've seen everything. One left.\"");
                break;
            case ProtocolPickup.ProtocolItem.BlackBag:
                hasBlackBag = true;
                if (radio != null) radio.ShowMessage("Logan: \"Black Bag in hand. Get to Kyle — ALL of it, now.\"");
                break;
        }
        Debug.Log($"[MillerProtocol] Collected {item}. Remaining: {CountRemaining()}.");
    }

    public int CountRemaining()
    {
        return (hasBlueSerum ? 0 : 1) + (hasZCore ? 0 : 1) + (hasBlackBag ? 0 : 1);
    }

    private void Complete()
    {
        completed = true;
        Debug.Log("[MillerProtocol] THE MILLER PROTOCOL COMPLETE — Kyle stabilized.");
        if (radio != null) radio.ShowMessage("Logan: \"The vitals are holding... you did it, Ethan. You actually did it.\"");
        if (survival != null) survival.TriggerVictory("Kyle's Hideout");
        else Debug.LogWarning("[MillerProtocol] Victory with no SurvivalSystem; HUD/record not updated.");
    }

    private void Fail(string reason)
    {
        // Latched: one visible fail even when SurvivalSystem is missing (miswired scene still reads as failed).
        failed = true;
        failReason = reason;
        infectionClock = 0f;
        if (survival != null)
        {
            survival.isGameOver = true;
            survival.gameOverReason = reason;
        }
        else Debug.LogWarning("[MillerProtocol] " + reason + " (no SurvivalSystem to record it).");
        if (radio != null) radio.ShowMessage("Logan: \"" + reason + "\"");
        Debug.Log("[MillerProtocol] " + reason);
    }

    // Protocol HUD — separate panel so the survival monitor stays untouched
    // (and Act 1 keeps its exact look when this scene is not loaded).
    void OnGUI()
    {
        float w = 260f, h = 128f;
        Rect box = new Rect(Screen.width - w - 10f, 10f, w, h);
        GUI.Box(box, "THE MILLER PROTOCOL");

        float mins = Mathf.Floor(infectionClock / 60f);
        float secs = infectionClock % 60f;
        GUI.Label(new Rect(box.x + 12, box.y + 24, w - 24, 18),
            $"Kyle's infection clock: {mins:F0}:{secs:00}");
        GUI.Label(new Rect(box.x + 12, box.y + 44, w - 24, 18),
            ItemLine(hasBlueSerum, "Blue Serum (Resistance)"));
        GUI.Label(new Rect(box.x + 12, box.y + 62, w - 24, 18),
            ItemLine(hasZCore, "Z-Core (The Alpha)"));
        GUI.Label(new Rect(box.x + 12, box.y + 80, w - 24, 18),
            ItemLine(hasBlackBag, "Black Bag (Police)"));

        string prompt = failed
            ? failReason
            : HasAllThree()
                ? "DELIVER TO KYLE!"
                : $"{CountRemaining()} item(s) left — then reach Kyle.";
        GUI.Label(new Rect(box.x + 12, box.y + 102, w - 24, 18), prompt);
    }

    private static string ItemLine(bool has, string label)
    {
        return (has ? "[X] " : "[ ] ") + label;
    }
}
