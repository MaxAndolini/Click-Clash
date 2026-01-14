using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInputMove : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Camera mainCamera;

    [SerializeField] private PlayerMotor2D motor;

    [Header("Input System")] [Tooltip("Left = 0, Right = 1, Middle = 2")] [SerializeField]
    private int mouseButton;

    private void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (motor == null) motor = GetComponent<PlayerMotor2D>();
    }

    private void Reset()
    {
        mainCamera = Camera.main;
        motor = GetComponent<PlayerMotor2D>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (!WasMouseButtonPressedThisFrame(mouseButton)) return;

        if (mainCamera == null) mainCamera = Camera.main;

        var screenPos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
        var world = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        world.z = 0f;

        var target = ArenaBounds2D.Clamp(world);
        motor.SetTarget(target);
    }

    private static bool WasMouseButtonPressedThisFrame(int buttonIndex)
    {
        if (Mouse.current == null) return false;

        return buttonIndex switch
        {
            0 => Mouse.current.leftButton.wasPressedThisFrame,
            1 => Mouse.current.rightButton.wasPressedThisFrame,
            2 => Mouse.current.middleButton.wasPressedThisFrame,
            _ => Mouse.current.leftButton.wasPressedThisFrame
        };
    }
}