using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public bool GameStarted = false;

    [Header("Player")]
    public Transform player;
    public Rigidbody playerRb;
    public PlayerBoxController playerController;
    public ThirdPersonCamera playerCamera;

    [Header("Fade UI")]
    public CanvasGroup menuCanvasGroup;
    public CanvasGroup shiftCanvasGroup;
    public float fadeDuration = 0.6f;

    [Header("Menu")]
    public GameObject menuCanvas;
    public TMP_Text startButtonText;

    [Header("Tracking Label")]
    public TMP_Text[] trackingLabels;

    [Header("Round Display")]
    public TMP_Text[] roundLabels;

    [Header("Starting Semi Spawn Points")]
    public Transform[] semiStarts;

    [Header("Delivery Truck Targets")]
    public Transform[] deliveryTrucks;

    [Header("Round Settings")]
    public int currentRound = 1;

    public float startingBeltSpeed = 2f;
    public float beltSpeedIncrease = 2f;

    public float startingSpawnTime = 4f;
    public float spawnSpeedMultiplier = 1.5f;

    public float startingMoveTorque = 50f;
    public float moveTorqueIncrease = 10f;

    public float startingMaxSpeed = 2f;
    public float maxSpeedIncrease = 0.3f;

    [Header("Current Round Info")]
    public int targetTruckIndex;
    public int currentSemiIndex;

    private int lastTruckIndex = -1;
    private int lastSemiIndex = -1;

    [Header("Death Sequence")]
    public float deathDelay = 3f;
    private bool isDying = false;

    [Header("Death Fade")]
    public CanvasGroup fadeCanvasGroup;
    public AudioSource musicSource;
    public float fadeDeathDuration = 1f;

    public float CurrentBeltSpeed { get; private set; }
    public float CurrentSpawnTime { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        currentRound = 1;
        PrepareRound();

        SetRoundLabelsVisible(false);

        if (menuCanvasGroup != null)
            menuCanvasGroup.alpha = 1f;

        if (shiftCanvasGroup != null)
        {
            shiftCanvasGroup.alpha = 0f;
            shiftCanvasGroup.gameObject.SetActive(false);
        }
    }

    void PrepareRound()
    {
        ChooseRandomSemi();
        ChooseRandomTruck();
        UpdateRoundValues();
        UpdateTrackingLabels();
        UpdateRoundLabels();

        Debug.Log("Round " + currentRound + " Target: " + GenerateTrackingLabel(targetTruckIndex));
    }

    IEnumerator FadeCanvas(CanvasGroup group, float startAlpha, float endAlpha)
    {
        float timer = 0f;

        group.alpha = startAlpha;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeDuration;

            group.alpha = Mathf.Lerp(startAlpha, endAlpha, t);

            yield return null;
        }

        group.alpha = endAlpha;
    }

    IEnumerator StartGameFade()
    {
        if (shiftCanvasGroup != null)
        {
            shiftCanvasGroup.gameObject.SetActive(true);
            shiftCanvasGroup.alpha = 0f;
        }

        if (menuCanvasGroup != null)
            yield return StartCoroutine(FadeCanvas(menuCanvasGroup, 1f, 0f));

        if (menuCanvas != null)
            menuCanvas.SetActive(false);

        if (shiftCanvasGroup != null)
            yield return StartCoroutine(FadeCanvas(shiftCanvasGroup, 0f, 1f));
    }

    IEnumerator DeathSequence()
    {
        isDying = true;
        GameStarted = false;

        ClearAllPackages();

        // fade out while player lies there
        yield return StartCoroutine(FadeDeathEffects(1f, 0.1f));

        yield return new WaitForSeconds(1f);

        currentRound = 1;
        PrepareRound();
        ResetPlayerToCurrentSemi();

        if (playerCamera != null)
        {
            playerCamera.isGameStarted = false;
            playerCamera.isTransitioning = false;
        }

        if (menuCanvas != null)
            menuCanvas.SetActive(true);

        if (startButtonText != null)
            startButtonText.text = "TRY AGAIN";

        EventSystem.current.SetSelectedGameObject(null);

        if (menuCanvasGroup != null)
            menuCanvasGroup.alpha = 1f;

        if (shiftCanvasGroup != null)
        {
            shiftCanvasGroup.alpha = 0f;
            shiftCanvasGroup.gameObject.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // fade back in to title
        yield return StartCoroutine(FadeDeathEffects(0f, 1f));

        isDying = false;
    }

    IEnumerator FadeDeathEffects(float targetAlpha, float targetVolume)
    {
        float startAlpha = fadeCanvasGroup != null ? fadeCanvasGroup.alpha : 0f;
        float startVolume = musicSource != null ? musicSource.volume : 1f;

        float timer = 0f;

        while (timer < fadeDeathDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeDeathDuration;

            if (fadeCanvasGroup != null)
                fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            if (musicSource != null)
                musicSource.volume = Mathf.Lerp(startVolume, targetVolume, t);

            yield return null;
        }

        if (fadeCanvasGroup != null)
            fadeCanvasGroup.alpha = targetAlpha;

        if (musicSource != null)
            musicSource.volume = targetVolume;
    }

    public void StartGame()
    {
        GameStarted = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerCamera != null)
            playerCamera.StartCameraTransition();

        StartCoroutine(StartGameFade());

        Debug.Log("Game Started");
    }

    public void PlayerDied()
    {
        if (isDying) return;

        StartCoroutine(DeathSequence());
    }

    void FailRun()
    {
        GameStarted = false;
        currentRound = 1;

        ClearAllPackages();
        PrepareRound();
        ResetPlayerToCurrentSemi();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playerCamera != null)
        {
            playerCamera.isGameStarted = false;
            playerCamera.isTransitioning = false;
        }

        if (menuCanvasGroup != null)
            menuCanvasGroup.alpha = 1f;

        if (shiftCanvasGroup != null)
        {
            shiftCanvasGroup.alpha = 0f;
            shiftCanvasGroup.gameObject.SetActive(false);
        }

        if (menuCanvas != null)
            menuCanvas.SetActive(true);

        if (startButtonText != null)
            startButtonText.text = "TRY AGAIN";

        EventSystem.current.SetSelectedGameObject(null);

        SetRoundLabelsVisible(false);
    }

    void UpdateRoundValues()
    {
        CurrentBeltSpeed =
            startingBeltSpeed + ((currentRound - 1) * beltSpeedIncrease);

        CurrentSpawnTime =
            startingSpawnTime / Mathf.Pow(spawnSpeedMultiplier, currentRound - 1);

        if (playerController != null)
        {
            playerController.moveTorque =
                startingMoveTorque + ((currentRound - 1) * moveTorqueIncrease);

            playerController.maxSpeed =
                startingMaxSpeed + ((currentRound - 1) * maxSpeedIncrease);
        }
    }

    void ChooseRandomSemi()
    {
        if (semiStarts.Length == 0) return;

        do
        {
            currentSemiIndex = Random.Range(0, semiStarts.Length);
        }
        while (currentSemiIndex == lastSemiIndex && semiStarts.Length > 1);

        lastSemiIndex = currentSemiIndex;
    }

    void ChooseRandomTruck()
    {
        if (deliveryTrucks.Length == 0) return;

        do
        {
            targetTruckIndex = Random.Range(0, deliveryTrucks.Length);
        }
        while (targetTruckIndex == lastTruckIndex && deliveryTrucks.Length > 1);

        lastTruckIndex = targetTruckIndex;
    }

    void ResetPlayerToCurrentSemi()
    {
        if (semiStarts.Length == 0) return;

        player.position = semiStarts[currentSemiIndex].position;
        player.rotation = semiStarts[currentSemiIndex].rotation;

        if (playerRb != null)
        {
            playerRb.velocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
            playerRb.Sleep();
        }
    }

    void ClearAllPackages()
    {
        GameObject[] packages = GameObject.FindGameObjectsWithTag("Package");

        foreach (GameObject package in packages)
        {
            Destroy(package);
        }
    }

    void UpdateTrackingLabels()
    {
        string label = GenerateTrackingLabel(targetTruckIndex);

        foreach (TMP_Text trackingLabel in trackingLabels)
        {
            if (trackingLabel != null)
                trackingLabel.text = label;
        }
    }

    void UpdateRoundLabels()
    {
        string text = "SHIFT " + currentRound;

        foreach (TMP_Text label in roundLabels)
        {
            if (label != null)
                label.text = text;
        }
    }

    void SetRoundLabelsVisible(bool visible)
    {
        foreach (TMP_Text label in roundLabels)
        {
            if (label != null)
                label.gameObject.SetActive(visible);
        }
    }

    string GenerateTrackingLabel(int index)
    {
        char zone = index < 10 ? 'A' : 'B';
        int number = index % 10;

        return zone + number.ToString();
    }

    public void PlayerReachedTruck(int truckIndex)
    {
        if (!GameStarted) return;

        if (truckIndex == targetTruckIndex)
        {
            Debug.Log("Correct Truck!");

            currentRound++;
            PrepareRound();
            ResetPlayerToCurrentSemi();
        }
        else
        {
            Debug.Log("Wrong Truck! Resetting to Round 1.");
            FailRun();
        }
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}