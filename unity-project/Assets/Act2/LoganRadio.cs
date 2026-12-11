using UnityEngine;

/// <summary>
/// Logan's radio guidance — bottom-center IMGUI toast with a simple fade.
/// One message at a time by design: the radio is a narrative drip, not a log.
/// Audio hook deliberately omitted for now (ProceduralAudio voice budget);
/// the toast + Debug.Log line cover both player and automation.
/// </summary>
public class LoganRadio : MonoBehaviour
{
    public float displaySeconds = 6f;
    public float fadeSeconds = 1f;

    private string message = "";
    private float timer = 0f;

    /// <summary>Queue a new radio line (replaces any visible line).</summary>
    public void ShowMessage(string msg)
    {
        message = msg;
        timer = displaySeconds;
        Debug.Log("[LoganRadio] " + msg);
    }

    void Update()
    {
        if (PauseMenu.IsPaused) return;
        if (timer > 0f) timer -= Time.deltaTime;
    }

    void OnGUI()
    {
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
