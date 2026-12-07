
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.XR.CoreUtils;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class AimGameManager : MonoBehaviour
{
    public GameObject targetPrefab;
    public Transform targetPositions;
    public GameObject startButton;
    public XROrigin xrOrigin;
    public Transform spawnPoint;
    public ScreenFade screenFade;
    public PlayerMovement playerMovement;
    public GameObject teleportInteractor;

    public GameObject aimHUD;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text resultText;

    public SlidingWall aimBarrier;

    public bool IsCompleted { get; private set; }

    private List<Transform> remainingPositions = new List<Transform>();
    private GameObject currentTarget;
    private int score;
    private float timer;
    private bool gameActive;
    private bool isStarting;
    private Coroutine hideHUDCoroutine;

    void Start()
    {
        aimHUD.SetActive(false);
    }

    public void StartGame()
    {
        if (gameActive || isStarting)
            return;

        if (hideHUDCoroutine != null)
        {
            StopCoroutine(hideHUDCoroutine);
            hideHUDCoroutine = null;
        }

        isStarting = true;

        playerMovement.enabled = false;
        teleportInteractor.GetComponent<XRRayInteractor>().enabled = false;

        startButton.SetActive(false);
        aimHUD.SetActive(false);

        StartCoroutine(StartGameSequence());
    }

    IEnumerator StartGameSequence()
    {
        yield return screenFade.FadeOut(0.5f);

        xrOrigin.MatchOriginUpCameraForward(
            spawnPoint.up, spawnPoint.forward);

        xrOrigin.MoveCameraToWorldLocation(
            spawnPoint.position +
            spawnPoint.up * xrOrigin.CameraInOriginSpaceHeight);

        yield return new WaitForSeconds(0.3f);
        yield return screenFade.FadeIn(1f);

        score = 0;
        timer = 30f;

        remainingPositions.Clear();

        foreach (Transform point in targetPositions)
        {
            remainingPositions.Add(point);
        }

        aimHUD.SetActive(true);

        resultText.text = "";
        timerText.text = "TIME: 30";
        timerText.color = Color.white;
        scoreText.text = "TARGETS: 0/7";

        gameActive = true;
        isStarting = false;

        SpawnTarget();
    }

    void Update()
    {
        if (!gameActive)
            return;

        timer -= Time.deltaTime;

        timerText.text = "TIME: " +
            Mathf.CeilToInt(Mathf.Max(0, timer));

        if (timer <= 10)
            timerText.color = Color.red;
        else
            timerText.color = Color.white;

        if (timer <= 0)
        {
            EndGame(false);
        }
    }

    void SpawnTarget()
    {
        if (remainingPositions.Count == 0)
            return;

        int index = Random.Range(0, remainingPositions.Count);

        Transform point = remainingPositions[index];

        currentTarget = Instantiate(
            targetPrefab, point.position, point.rotation);

        remainingPositions.RemoveAt(index);
    }

    public void TargetHit()
    {
        if (!gameActive)
            return;

        Destroy(currentTarget);

        score++;

        scoreText.text = "TARGETS: " + score + "/7";

        if (score >= 7)
        {
            EndGame(true);
        }
        else
        {
            SpawnTarget();
        }
    }

    void EndGame(bool success)
    {
        gameActive = false;

        playerMovement.enabled = true;
        teleportInteractor.GetComponent<XRRayInteractor>().enabled = true;

        if (currentTarget != null)
        {
            Destroy(currentTarget);
        }

        if (success)
        {
            IsCompleted = true;

            resultText.text = "COMPLETED";
            resultText.color = Color.green;

            if (aimBarrier != null)
            {
                aimBarrier.OpenWall();
            }
        }
        else
        {
            resultText.text = "FAILED";
            resultText.color = Color.red;
        }

        startButton.SetActive(!IsCompleted);

        hideHUDCoroutine = StartCoroutine(HideHUD());
    }

    IEnumerator HideHUD()
    {
        yield return new WaitForSeconds(5f);

        aimHUD.SetActive(false);
        resultText.text = "";

        hideHUDCoroutine = null;
    }
}
