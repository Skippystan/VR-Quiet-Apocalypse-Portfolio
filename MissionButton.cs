using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MissionButton : MonoBehaviour
{
    [Header("Assignments")]
    // 1. Drag your Spaceship (the one with the Animator) here
    public Animator shipAnimator;

    // 2. Drag your JoyStick_01 object here
    public Transform joystickMesh;

    [Header("Settings")]
    public float pressDistance = 0.02f; // How far down the button moves visually

    private AudioSource buttonSound;
    private Vector3 originalPos;
    private bool isPressed = false;

    void Start()
    {
        buttonSound = GetComponent<AudioSource>();
        if (joystickMesh) originalPos = joystickMesh.localPosition;

        // Connect to the VR system
        var interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (interactable != null) interactable.selectEntered.AddListener(OnPress);
    }

    void OnPress(SelectEnterEventArgs args)
    {
        if (isPressed) return;
        isPressed = true;

        // --- 1. Play Click Sound ---
        if (buttonSound) buttonSound.Play();

        // --- 2. Animate Button Down (Visual) ---
        if (joystickMesh)
        {
            joystickMesh.localPosition = originalPos - new Vector3(0, pressDistance, 0);
        }

        // --- 3. Trigger the Ship Animation ---
        if (shipAnimator)
        {
            shipAnimator.SetTrigger("Fly");

            AudioSource shipAudio = shipAnimator.GetComponent<AudioSource>();
            if (shipAudio) shipAudio.Play();
        }
    }
}