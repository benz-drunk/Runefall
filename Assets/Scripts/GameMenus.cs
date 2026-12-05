using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameMenus : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject deathPanel;

    [Header("Pause menu buttons")]
    public Button resumeButton;
    public Button pauseRestartButton;
    public Button pauseQuitButton;

    [Header("Death screen buttons")]
    public Button deathRestartButton;
    public Button deathStatsButton;
    public Button deathQuitButton;

    [Header("Death screen stats")]
    public TMP_Text deathStatsText;
    public float deathPanelDelay = 1.5f;

    [Header("Confirm screen")]
    public GameObject confirmPanel;
    public TMP_Text confirmText;
    public Button confirmYesButton;
    public Button confirmNoButton;

    [Header("Confirm messages (edit these here)")]
    [TextArea(1, 3)] public string restartMessage = "Restart? Your progress this run will be lost.";
    [TextArea(1, 3)] public string quitMessage = "Quit the game?";

    GameObject player;
    Health playerHealth;
    bool paused;
    bool dead;
    Action pendingAction;

    // Things switched off while a menu is open, so they can be switched back on afterwards
    readonly List<Behaviour> frozen = new List<Behaviour>();

    void Start()
    {
        Time.timeScale = 1f;

        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerHealth = player.GetComponent<Health>();

        if (pausePanel != null) pausePanel.SetActive(false);
        if (deathPanel != null) deathPanel.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
        if (deathStatsText != null) deathStatsText.gameObject.SetActive(false);

        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(AskRestart);
        if (pauseQuitButton != null) pauseQuitButton.onClick.AddListener(AskQuit);
        if (deathRestartButton != null) deathRestartButton.onClick.AddListener(AskRestart);
        if (deathStatsButton != null) deathStatsButton.onClick.AddListener(ToggleStats);
        if (deathQuitButton != null) deathQuitButton.onClick.AddListener(AskQuit);

        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(ConfirmYes);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(HideConfirm);
    }

    void Update()
    {
        // The player died: hide the HUD and show the death screen once
        if (!dead && playerHealth != null && playerHealth.IsDead)
        {
            dead = true;

            // Hide the temporary on-screen bars
            PlayerHUD hud = player.GetComponent<PlayerHUD>();
            if (hud != null) hud.visible = false;

            HideConfirm();
            if (paused) Resume();
            StartCoroutine(ShowDeathScreen());
            return;
        }

        Keyboard kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        // Esc closes the confirm screen first
        if (confirmPanel != null && confirmPanel.activeSelf)
        {
            HideConfirm();
            return;
        }

        if (dead) return;

        if (paused) Resume();
        else Pause();
    }

    void Pause()
    {
        paused = true;
        Freeze();
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        Unfreeze();
    }

    IEnumerator ShowDeathScreen()
    {
        // Real-time wait, so it works even if the game is slowed or stopped
        yield return new WaitForSecondsRealtime(deathPanelDelay);

        Freeze();
        Time.timeScale = 0f;

        if (deathStatsText != null && player != null)
        {
            string text = "";

            Experience xp = player.GetComponent<Experience>();
            if (xp != null) text += "Level " + xp.level;

            Wallet wallet = player.GetComponent<Wallet>();
            if (wallet != null) text += (text == "" ? "" : "   |   ") + "Gold " + wallet.gold;

            deathStatsText.text = text;
            deathStatsText.gameObject.SetActive(false);   // hidden until the Stats button is clicked
        }

        if (deathPanel != null) deathPanel.SetActive(true);
    }

    // Shows or hides the stats line on the death screen
    void ToggleStats()
    {
        if (deathStatsText == null) return;
        deathStatsText.gameObject.SetActive(!deathStatsText.gameObject.activeSelf);
    }

    // ---- Confirmation ----

    void AskRestart()
    {
        ShowConfirm(restartMessage, Restart);
    }

    void AskQuit()
    {
        ShowConfirm(quitMessage, QuitGame);
    }

    void ShowConfirm(string message, Action action)
    {
        // If there's no confirm screen set up, just do the action
        if (confirmPanel == null)
        {
            action();
            return;
        }

        pendingAction = action;
        if (confirmText != null) confirmText.text = message;
        confirmPanel.SetActive(true);
    }

    void ConfirmYes()
    {
        Action action = pendingAction;
        HideConfirm();
        if (action != null) action();
    }

    void HideConfirm()
    {
        pendingAction = null;
        if (confirmPanel != null) confirmPanel.SetActive(false);
    }

    // ---- Actions ----

    public void Restart()
    {
        Time.timeScale = 1f;

        int index = SceneManager.GetActiveScene().buildIndex;
        if (index < 0)
        {
            Debug.LogError("This scene isn't in the build list. Go to File > Build Profiles > Scene List and click Add Open Scenes.");
            return;
        }

        SceneManager.LoadScene(index);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Switches off player and camera controls while a menu is open
    void Freeze()
    {
        frozen.Clear();

        if (player != null)
        {
            AddToFreeze(player.GetComponent<PlayerMovement>());
            AddToFreeze(player.GetComponent<PlayerCombat>());
            AddToFreeze(player.GetComponent<PlayerLoadout>());
        }

        AddToFreeze(FindFirstObjectByType<HoldToRotate>());
        AddToFreeze(FindFirstObjectByType<CameraZoom>());
    }

    void AddToFreeze(Behaviour b)
    {
        if (b != null && b.enabled)
        {
            b.enabled = false;
            frozen.Add(b);
        }
    }

    void Unfreeze()
    {
        foreach (Behaviour b in frozen)
        {
            if (b != null) b.enabled = true;
        }
        frozen.Clear();
    }

    void OnDestroy()
    {
        // Never leave the game frozen when this scene is unloaded
        Time.timeScale = 1f;
    }
}