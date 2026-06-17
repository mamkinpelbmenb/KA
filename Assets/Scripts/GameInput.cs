using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;
using System;

public class GameInput : Singleton<GameInput> {

    PlayerInputActions playerInputActions;

    public event EventHandler OnPlayerAttack;
    public event EventHandler OnPlayerDash;
    public event EventHandler<OnInventoryKeyboardEventArgs> OnInventoryKeyboard;
    public class OnInventoryKeyboardEventArgs : EventArgs {
        public int pressedKeyboardKey;
    }

    protected override void Awake() {
        base.Awake();

        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();

        playerInputActions.Combat.Attack.started += PlayerAttack_performed;
        playerInputActions.Player.Dash.performed += PlayerDash_performed;

        playerInputActions.Inventory.Keyboard.performed += InventoryKeyboard_performed;
    }

    private void InventoryKeyboard_performed(InputAction.CallbackContext obj) {
        OnInventoryKeyboard?.Invoke(this, new OnInventoryKeyboardEventArgs {
            pressedKeyboardKey = (int)obj.ReadValue<float>()
        });
    }

    private void PlayerDash_performed(InputAction.CallbackContext obj) {
        OnPlayerDash?.Invoke(this, EventArgs.Empty);
    }

    private void PlayerAttack_performed(InputAction.CallbackContext obj) {
        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    private void OnDestroy() {
        playerInputActions.Dispose();
    }

    [HideInInspector] public Joystick movementJoystick; // подключим из Player

    public Vector2 GetMovementVector()
    {
        // Если есть джойстик и он используется — берём его
        if (movementJoystick != null && movementJoystick.Direction().magnitude > 0.1f)
        {
            return movementJoystick.Direction();
        }
        // Иначе — клавиатура/геймпад
        return playerInputActions.Player.Move.ReadValue<Vector2>();
    }

    public Vector3 GetMousePosition()
    {
        // На мобилке мышь недоступна — возвращаем позицию персонажа + направление джойстика
        if (movementJoystick != null)
        {
            Vector3 playerPos = Camera.main.WorldToScreenPoint(Player.Instance.transform.position);
            Vector2 dir = movementJoystick.Direction();
            return playerPos + new Vector3(dir.x, dir.y, 0) * 100f;
        }
        return Mouse.current.position.ReadValue();
    }

    public void DisableMovement() {
        playerInputActions.Disable(); 
    }

}
