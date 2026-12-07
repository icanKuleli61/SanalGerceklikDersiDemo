
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Attachment;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

public class NesneMesafeSistemi : MonoBehaviour
{
    private InteractionAttachController attachController;

    private void Awake()
    {
        attachController = GetComponent<InteractionAttachController>();
    }

    private void Start()
    {
        attachController.manipulationInput.inputSourceMode =  XRInputValueReader.InputSourceMode.ManualValue;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        float mesafe = 0f;


        if (Keyboard.current.zKey.isPressed)
            mesafe = -1f;

        if (Keyboard.current.xKey.isPressed)
            mesafe = 1f;



        attachController.manipulationInput.manualValue = new Vector2(0f, mesafe);
    }
}
