using UnityEngine;

/// <summary>
/// Logan's radio guidance — bottom-center IMGUI toast with a simple fade.
/// One message at a time by design: the radio is a narrative drip, not a log.
/// Radio click respects the ProceduralAudio 8-voice budget (dropped when saturated)
/// and uses one cached clip so messages stay zero-GC.
/// </summary>
public class LoganRadio : MonoBehaviour
{
    public float displaySeconds = 6f;
    public float fadeSeconds = 1f;

    private string message = "";
    private float timer = 0f;
    static AudioClip cachedClick; // shared synth, not per-message

    /// <summary>Queue a new radio line (replaces any visible line).</summary>
    public void ShowMessage(string msg)
    {
        message = msg;
        timer = displaySeconds;
        Debug.Log("[LoganRadio] " + msg);
        try
        {
            if (cachedClick == null) cachedClick = ProceduralAudio.CreateRadioClickClip();
            Vector3 at = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            ProceduralAudio.PlayClipAtPoint(cachedClick, at, 0.5f * GameSettings.masterVolume);
        }
        catch (System.Exception ex)
        {
            // Audio must never break narrative/automation (headless playmode has no listener).
            Debug.LogWarning("[LoganRadio] radio click skipped: " + ex.Message);
        }
    }

    void Update()
    {
        if (PauseMenu.IsPaused) return;
        if (timer > 0f) timer -= Time.deltaTime;
    }

    void OnGUI()
    {
        if (PauseMenu.IsPaused) return; // keep pause panel legible; timer stays frozen in Update
        if (timer <= 0f || string.IsNullOrEmpty(message)) return;

        // Fade only the last second; full opacity otherwise.
        float alpha = Mathf.Clamp01(timer / fadeSeconds);
        GUI.color = new Color(1f, 1f, 1f, alpha);

        float w = Mathf.Min(620f, Screen.width - 40f);
        Rect box = new Rect((Screen.width - w) / 2f, Screen.height - 86f, w, 46f);
        GUI.Box(box, "LOGAN (radio)");
        GUI.Label(new Rect(box.x + 12, box.y + 20, w - 24, 22), message);

        GUI.color = Color.white;
    }
}
