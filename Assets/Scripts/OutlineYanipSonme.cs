using UnityEngine;
using System.Collections;

public class OutlineYanipSonme : MonoBehaviour
{
    private Outline outline;

    private void Awake()
    {
        outline = GetComponent<Outline>();
    }

    private void Start()
    {
        StartCoroutine(YanipSonme());
    }

    public void YerlesinceSondur()
    {
        StopAllCoroutines();
        outline.enabled = false;
    }

    private IEnumerator YanipSonme()
    {
        while (true)
        {
            outline.enabled = true;
            yield return new WaitForSeconds(0.5f);

            outline.enabled = false;
            yield return new WaitForSeconds(0.5f);
        }
    }
}