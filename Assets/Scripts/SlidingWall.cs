
using UnityEngine;
using System.Collections;

public class SlidingWall : MonoBehaviour
{
    public float slideDistance = 3.5f;
    public float slideDuration = 3f;

    private bool isOpening = false;

    public void OpenWall()
    {
        if (isOpening)
            return;

        isOpening = true;
        StartCoroutine(SlideDown());
    }

    IEnumerator SlideDown()
    {
        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.down * slideDistance;

        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f, 1f, elapsed / slideDuration);

            transform.position = Vector3.Lerp(
                startPosition, endPosition, t);

            yield return null;
        }

        transform.position = endPosition;
        gameObject.SetActive(false);
    }
}
