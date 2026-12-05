
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SekilYuvasi : XRSocketInteractor
{
    [SerializeField]
    private XRGrabInteractable kabulEdilenSekil;


    private static int yerlestirilenSekilSayisi = 0;
    private bool yuvaSayildi = false;
    public XRGrabInteractable KabulEdilenSekil
    {
        get => kabulEdilenSekil;
        set => kabulEdilenSekil = value;
    }

    private void Start()
    {
        selectEntered.AddListener(SekilYerlestirildi);
    }

    private void OnDestroy()
    {
        selectEntered.RemoveListener(SekilYerlestirildi);
    }

    private bool SekilDogruMu(IXRInteractable gelenSekil)
    {
        return kabulEdilenSekil != null &&
               gelenSekil != null &&
               gelenSekil.transform == kabulEdilenSekil.transform;
    }

    public override bool CanHover(IXRHoverInteractable gelenSekil)
    {
        return SekilDogruMu(gelenSekil) &&
               base.CanHover(gelenSekil);
    }

    public override bool CanSelect(IXRSelectInteractable gelenSekil)
    {
        return SekilDogruMu(gelenSekil) &&
               base.CanSelect(gelenSekil);
    }

    private void SekilYerlestirildi(SelectEnterEventArgs olay)
    {
        if (olay.interactableObject.transform != kabulEdilenSekil.transform)
            return;

        OutlineYanipSonme outline =
            olay.interactableObject.transform.GetComponent<OutlineYanipSonme>();

        if (yuvaSayildi)
            return;

        yuvaSayildi = true;
        yerlestirilenSekilSayisi++;

        if (outline != null)
        {
            outline.YerlesinceSondur();
        }


        if (yerlestirilenSekilSayisi == 5)
        {
            StartCoroutine(SahneGecisBekleme());            
        }
    }

    private IEnumerator SahneGecisBekleme()
    {
        yield return new WaitForSeconds(10F);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Sahne3");
    }
}
