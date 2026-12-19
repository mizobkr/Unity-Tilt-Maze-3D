using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Input")]
    public InputActionReference pauseAction;

    [Header("UI Panels")]
    public GameObject pauseMenuPanel;
    public GameObject levelCompletePanel;
    public GameObject endScreenPanel;

    [Header("HUD Text (TextMeshPro)")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI bestTimeText;

    [Header("Level Complete Popup Text")]
    public TextMeshProUGUI lcTitleText;
    public TextMeshProUGUI lcStatsText;

    [Header("Grand Victory Popup Text (All Levels)")]
    public TextMeshProUGUI victoryStatsText;

    private float currentTime = 0f;
    private int currentLevelFalls = 0;
    private bool isPaused = false;
    private bool levelFinished = false;

    // Stores stats across the 3-level run
    private float[] runTimes = new float[3];
    private int[] runFalls = new int[3];

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        if (pauseAction != null)
        {
            pauseAction.action.Enable();
            pauseAction.action.performed += OnPausePressed;
        }
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (pauseAction != null)
        {
            pauseAction.action.performed -= OnPausePressed;
            pauseAction.action.Disable();
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentTime = 0f;
        currentLevelFalls = 0;
        levelFinished = false;
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (endScreenPanel != null) endScreenPanel.SetActive(false);

        UpdateHUDLabels();
    }

    void Update()
    {
        if (isPaused || levelFinished) return;

        currentTime += Time.deltaTime;
        if (timerText != null)
            timerText.text = "Time: " + currentTime.ToString("F2") + "s";
    }

    public void RegisterFall()
    {
        if (!levelFinished)
            currentLevelFalls++;
    }

    void UpdateHUDLabels()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (levelText != null) levelText.text = sceneName;

        float best = PlayerPrefs.GetFloat("BestTime_" + sceneName, 0f);
        if (bestTimeText != null)
            bestTimeText.text = best > 0f ? "Best: " + best.ToString("F2") + "s" : "Best: --";
    }

    public void LevelCompleted()
    {
        if (levelFinished) return;
        levelFinished = true;
        Time.timeScale = 0f;

        Scene activeScene = SceneManager.GetActiveScene();
        string sceneName = activeScene.name;
        int buildIndex = activeScene.buildIndex;
        int totalScenes = SceneManager.sceneCountInBuildSettings;

        // Save run stats for this level
        if (buildIndex >= 0 && buildIndex < runTimes.Length)
        {
            runTimes[buildIndex] = currentTime;
            runFalls[buildIndex] = currentLevelFalls;
        }

        // Check & save Best Time
        string key = "BestTime_" + sceneName;
        float previousBest = PlayerPrefs.GetFloat(key, float.MaxValue);
        bool isNewRecord = currentTime < previousBest;
        if (isNewRecord)
        {
            PlayerPrefs.SetFloat(key, currentTime);
            PlayerPrefs.Save();
        }
        float displayBest = isNewRecord ? currentTime : previousBest;
        string rank = CalculateRank(currentTime, currentLevelFalls);

        if (buildIndex + 1 < totalScenes)
        {
            // Show Level Complete Popup before next level
            if (lcTitleText != null)
                lcTitleText.text = sceneName.ToUpper() + " CLEARED!";

            if (lcStatsText != null)
            {
                string recordTag = isNewRecord ? "  <color=#FFD43B>[NEW RECORD!]</color>" : "";
                lcStatsText.text =
                    $"Time:  <b>{currentTime:F2}s</b>{recordTag}\n" +
                    $"Best:  <color=#FFD43B><b>{displayBest:F2}s</b></color>\n" +
                    $"Falls:  <b>{currentLevelFalls}</b>\n" +
                    $"Rank:  <color=#00F5FF><b>{rank}</b></color>";
            }

            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(true);
        }
        else
        {
            // Final Level Completed -> Show Grand Victory Popup with all 3 levels
            float totalTime = runTimes[0] + runTimes[1] + runTimes[2];
            int totalFalls = runFalls[0] + runFalls[1] + runFalls[2];
            string overallRank = CalculateRank(totalTime / 3f, totalFalls);

            if (victoryStatsText != null)
            {
                victoryStatsText.text =
                    $"<color=#00F5FF>Level 1:</color>  <b>{runTimes[0]:F2}s</b>  ({runFalls[0]} falls)\n" +
                    $"<color=#00F5FF>Level 2:</color>  <b>{runTimes[1]:F2}s</b>  ({runFalls[1]} falls)\n" +
                    $"<color=#00F5FF>Level 3:</color>  <b>{runTimes[2]:F2}s</b>  ({runFalls[2]} falls)\n" +
                    $"----------------------------------\n" +
                    $"Total Time:  <color=#FFD43B><b>{totalTime:F2}s</b></color>\n" +
                    $"Total Falls:  <b>{totalFalls}</b>\n" +
                    $"Final Rank:  <color=#FFD43B><b>{overallRank}</b></color>";
            }

            if (endScreenPanel != null)
                endScreenPanel.SetActive(true);
        }
    }

    private string CalculateRank(float timeSeconds, int falls)
    {
        if (falls == 0 && timeSeconds <= 18f) return "S (MASTER)";
        if (falls <= 1 && timeSeconds <= 30f) return "A (PRO)";
        if (falls <= 3) return "B (SOLID)";
        return "C (SURVIVOR)";
    }

    // --- BUTTON FUNCTIONS ---

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
    }

    private void OnPausePressed(InputAction.CallbackContext ctx)
    {
        if (levelFinished) return;
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartFromLevel1()
    {
        runTimes = new float[3];
        runFalls = new int[3];
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
    }
}