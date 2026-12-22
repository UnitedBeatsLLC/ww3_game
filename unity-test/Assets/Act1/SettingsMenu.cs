using UnityEngine;
using System.Collections.Generic;

// Shared settings + settings panel (IMGUI). Single source for tunable UX state:
// quality stays locked to Very Low (perf gate), language toggles EN/KR flavor,
// controls are frozen per direction.md (remap screen required before M5, so the
// table below is display-only until then). Static so Title and Pause share it.
public static class GameSettings
{
    public static bool qualityLockedVeryLow = true;
    public static float masterVolume = 0.8f;
    public static bool koreanFlavor = true;

    public static readonly Dictionary<string, string> Controls = new Dictionary<string, string>
    {
        { "Move", "WASD / Arrows" },
        { "Sprint", "Hold Shift (12m noise)" },
        { "Crouch", "C (2.0m)" },
        { "Prone", "Z (0.5m)" },
        { "Whistle", "Q (20m)" },
        { "Bottle", "F (14m)" },
        { "Scavenge", "G" },
        { "Wire cutters", "T" },
        { "Papers / Bribe", "E / B (2 rice)" },
        { "Rice / Meds / Tea", "1 / 2 / 3" },
        { "Retry", "R (< 3s)" },
        { "Pause", "Esc" },
    };
}

public class SettingsMenu : MonoBehaviour
{
    public static bool IsOpen = false;

    static TitleScreen titleRef;

    // Called by TitleScreen; PauseMenu drives IsOpen directly.
    public static void OpenFrom(TitleScreen title)
    {
        titleRef = title;
        IsOpen = true;
    }

    public static void DrawPanel()
    {
        float w = 380f;
        float h = 380f;
        GUILayout.BeginArea(new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h), GUI.skin.box);
        GUILayout.Label("SETTINGS");
        GUILayout.Space(4f);

        GUILayout.Label("Quality: VERY LOW (locked for 30fps+ on HD 520)");
        GameSettings.qualityLockedVeryLow = true;

        GUILayout.Label("Volume: " + GameSettings.masterVolume.ToString("0.0"));
        GameSettings.masterVolume = GUILayout.HorizontalSlider(GameSettings.masterVolume, 0f, 1f);

        GameSettings.koreanFlavor = GUILayout.Toggle(GameSettings.koreanFlavor, "KR flavor lines");

        GUILayout.Space(6f);
        GUILayout.Label("CONTROLS (frozen; remap before M5)");
        foreach (KeyValuePair<string, string> entry in GameSettings.Controls)
        {
            GUILayout.Label(entry.Key + ": " + entry.Value);
        }

        GUILayout.Space(6f);
        if (GUILayout.Button("CLOSE [Esc]"))
        {
            IsOpen = false;
            titleRef = null;
        }
        GUILayout.EndArea();
    }

    void OnGUI()
    {
        if (IsOpen && titleRef != null)
        {
            DrawPanel();
        }
    }
}
