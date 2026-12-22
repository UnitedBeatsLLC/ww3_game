using UnityEngine;
using UnityEngine.SceneManagement;

// Title screen for Act 1 Outbreak Night (IMGUI, pipeline-agnostic like SurvivalSystem).
// Miller Protocol fiction (v0.2): Ethan slips the overrun street to the Resistance Hideout.
// Editor placement: attach to a persistent GameObject in Act1_Starter.unity,
// enabled only for the menu beat; disable it when the run starts.
// How to Play teaches the 60s loop: WASD move, C crouch, Q whistle, F bottle,
// E papers / B tribute, R retry, Esc pause. Single UI, no Simple/Advanced split.
public class TitleScreen : MonoBehaviour
{
    [Header("Title Flow")]
    public bool showTitle = true;
    public bool showHowTo = false;
    public bool showCredits = false;
    public bool hasSave = false;

    [Header("Target Scene")]
    public string act1SceneName = "Act1_Starter";

    void Awake()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (showTitle && !showHowTo && !showCredits && Input.anyKeyDown)
        {
            // First keypress dismisses the press-any-key beat, menu stays.
            showHowTo = false;
        }
    }

    void OnGUI()
    {
        if (!showTitle)
        {
            return;
        }

        float w = 420f;
        float h = (showHowTo || showCredits) ? 430f : 300f;
        GUILayout.BeginArea(new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h), GUI.skin.box);
        GUILayout.Label("THE MILLER PROTOCOL");
        GUILayout.Label("Outbreak Night — 72 hours. Seen is how the horde learns. Retry < 3s [R].");
        GUILayout.Space(8f);

        if (showHowTo)
        {
            GUILayout.Label("HOW TO PLAY (60s loop)");
            GUILayout.Label("0-10s  [WASD] move out of the alley");
            GUILayout.Label("10-25s [C] crouch past Streetlamp A, watch Light %");
            GUILayout.Label("25-40s [Q] whistle (20m) to lure the pack, slip behind");
            GUILayout.Label("40-55s grab supplies/bottle, read your noise ring");
            GUILayout.Label("55-60s reach Post 4: [E] papers / [B] tribute (2 supplies)");
            GUILayout.Label("[Z] prone (0.5m)  [Shift] sprint (12m, drains stamina)");
            GUILayout.Label("[F] bottle (14m)  [G] scavenge glass  [T] cut fence");
            GUILayout.Label("[1]/[2]/[3] rice/meds/tea  [Esc] pause");
            if (GUILayout.Button("BACK [Esc]"))
            {
                showHowTo = false;
            }
        }
        else if (showCredits)
        {
            // Same single surface, credits as a section (not a hidden mode).
            GUILayout.Label("CREDITS");
            GUILayout.Label("THE MILLER PROTOCOL — a family story at the end of the world.");
            GUILayout.Label("Design + fiction: Miller Protocol v0.2 (Ethan, Logan, Kyle, Agathi).");
            GUILayout.Label("Systems: stealth/survival SIM-parity, zero-GC low-spec budget.");
            GUILayout.Label("Audio: procedural lo-fi 22kHz mono, 8-voice cap.");
            GUILayout.Label("Built in Unity 6 URP Very Low for HD 520.");
            if (GUILayout.Button("BACK [Esc]"))
            {
                showCredits = false;
            }
        }
        else
        {
            GUI.enabled = hasSave;
            if (GUILayout.Button("CONTINUE"))
            {
                BeginRun();
            }
            GUI.enabled = true;
            if (!hasSave) GUILayout.Label("No save yet — NEW ESCAPE starts the run.");
            if (GUILayout.Button("NEW ESCAPE"))
            {
                BeginRun();
            }
            if (GUILayout.Button("HOW TO PLAY"))
            {
                showHowTo = true;
            }
            if (GUILayout.Button("SETTINGS"))
            {
                SettingsMenu.OpenFrom(this);
            }
            if (GUILayout.Button("CREDITS"))
            {
                showCredits = true;
            }
            GUILayout.Label("Press any key. Keyboard first; remap before M5.");
        }

        GUILayout.EndArea();
    }

    void BeginRun()
    {
        showTitle = false;
        showHowTo = false;
        showCredits = false;
        SceneManager.LoadScene(act1SceneName);
    }
}
