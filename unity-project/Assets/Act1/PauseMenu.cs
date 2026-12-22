using UnityEngine;

/// <summary>
/// Esc pause overlay for Act 1 (GDD controls: "Esc pause"; M4 presentation).
///
/// Why this shape:
/// - <c>Time.timeScale = 0</c> freezes all deltaTime-scaled simulation (movement,
///   hunger/cold drain, guard FSM) for free — no per-system pause plumbing.
///   BUT Unity keeps calling Update() while paused, so raw Input polling still
///   leaks (eating rice, whistling, stance toggles during pause). We therefore
///   expose a static <see cref="IsPaused"/> gate that PlayerMove/SurvivalSystem
///   check at the top of their input handling — one branch instead of pausing
///   each subsystem separately.
/// - timeScale persists across scene loads, so a [R] retry while paused would
///   reload into a frozen game. OnDestroy/OnDisable unconditionally restore
///   timeScale = 1, which covers retry, scene reloads, and exiting playmode
///   (a leaked timeScale = 0 freezes the whole editor).
/// - IMGUI to match the rest of the HUD (render-pipeline agnostic, 0 B GC per
///   frame; strings are only built while the overlay is visible).
/// Alternative considered: an input-blocking UI Canvas — rejected for now since
/// the project's HUD is deliberately IMGUI-only for the Very Low preset.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    /// <summary>Global input gate; true while the pause overlay is up.</summary>
    public static bool IsPaused { get; private set; }

    private SurvivalSystem survival;

    void Awake()
    {
        survival = GetComponent<SurvivalSystem>();
    }

    void Update()
    {
        // Esc must keep working while paused (this component is NOT gated).
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();

        // Delegate retry to the existing quick-retry path so pause, game-over
        // and capture all converge on one reset routine.
        if (IsPaused && Input.GetKeyDown(KeyCode.R))
        {
            SetPaused(false);
            if (survival != null) survival.SendMessage("RestartLevel", SendMessageOptions.DontRequireReceiver);
        }
    }

    /// <summary>Toggles the pause state (bound to Esc).</summary>
    public void TogglePause()
    {
        SetPaused(!IsPaused);
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        // Unscaled so the toggle works while frozen.
        Time.timeScale = paused ? 0f : 1f;
        // Cursor is hidden in playmode; let the mouse reach the overlay buttons.
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }

    void OnGUI()
    {
        if (!IsPaused) return;

        // Dimmed backdrop — one box, no textures (Very Low budget).
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 300f, h = 150f;
        Rect box = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
        GUI.Box(box, "PAUSED");

        GUI.Label(new Rect(box.x + 20, box.y + 34, w - 40, 20), "The curfew does not stop for you.");
        if (GUI.Button(new Rect(box.x + 20, box.y + 62, w - 40, 26), "[Esc] Resume")) SetPaused(false);
        if (GUI.Button(new Rect(box.x + 20, box.y + 94, w - 40, 26), "[R] Retry from checkpoint"))
        {
            SetPaused(false);
            if (survival != null) survival.SendMessage("RestartLevel", SendMessageOptions.DontRequireReceiver);
        }
    }

    // Safety net: never leave the player (or editor) with a frozen clock,
    // regardless of how this component goes away (retry, reload, playmode exit).
    void OnDisable()
    {
        IsPaused = false;
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
