using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(100)]
public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler<OnTapActionEventArgs> OnTapAction;
    public class OnTapActionEventArgs : EventArgs
    {
        public Vector2 screenPosition;
    }

    public event EventHandler OnPauseAction;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        bool isTapped = pointer != null && pointer.press.wasPressedThisFrame;
        if (isTapped && !EventSystem.current.IsPointerOverGameObject())
        {
            OnTapAction?.Invoke(this, new OnTapActionEventArgs { screenPosition = pointer.position.ReadValue() });
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            OnPauseAction?.Invoke(this, EventArgs.Empty);
        }
    }
}
