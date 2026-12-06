
using UnityEngine;
using TMPro;
using System.Collections;

public class MazeGameManager : MonoBehaviour
{
    public SlidingWall mazeGate;
    public GameObject startButton;
    public AimGameManager aimGameManager;

    public BoxCollider finishZone;
    public Transform playerCamera;

    public GameObject aimHUD;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text resultText;

    public bool IsStarted { get; private set; }
    public bool IsCompleted { get; private set; }

    public void StartMaze()
    {
        if (IsStarted)
            return;

        if (!aimGameManager.IsCompleted)
            return;

        IsStarted = true;

        startButton.SetActive(false);

        mazeGate.OpenWall();
    }

    void Update()
    {
        if (!IsStarted || IsCompleted)
            return;

        Vector3 localPosition = finishZone.transform
            .InverseTransformPoint(playerCamera.position);

        localPosition -= finishZone.center;

        Vector3 halfSize = finishZone.size / 2f;

        if (Mathf.Abs(localPosition.x) <= halfSize.x &&
            Mathf.Abs(localPosition.y) <= halfSize.y &&
            Mathf.Abs(localPosition.z) <= halfSize.z)
        {
            CompleteMaze();
        }
    }

    void CompleteMaze()
    {
        IsCompleted = true;

        timerText.text = "";
        scoreText.text = "";

        resultText.text = "MAZE COMPLETED";
        resultText.color = Color.green;

        aimHUD.SetActive(true);

        StartCoroutine(HideResult());
    }

    IEnumerator HideResult()
    {
        yield return new WaitForSeconds(4f);

        aimHUD.SetActive(false);
        resultText.text = "";
    }
}
