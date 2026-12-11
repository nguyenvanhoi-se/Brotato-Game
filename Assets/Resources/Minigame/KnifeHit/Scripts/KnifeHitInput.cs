using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MiniGames.KnifeHit
{
    [DisallowMultipleComponent]
    public sealed class KnifeHitInput : MonoBehaviour
    {
        private InputAction throwAction;
        private int lastTriggerFrame = -1;

        public event Action ThrowRequested;

        private void Awake()
        {
            throwAction = new InputAction("Knife Hit Throw", InputActionType.Button);
            throwAction.AddBinding("<Mouse>/leftButton");
            throwAction.AddBinding("<Keyboard>/space");
        }

        private void OnEnable()
        {
            if (throwAction == null) return;
            throwAction.performed += OnThrowPerformed;
            throwAction.Enable();
        }

        private void OnDisable()
        {
            if (throwAction == null) return;
            throwAction.performed -= OnThrowPerformed;
            throwAction.Disable();
        }

        private void OnDestroy()
        {
            if (throwAction == null) return;
            throwAction.Dispose();
            throwAction = null;
        }

        private void OnThrowPerformed(InputAction.CallbackContext context)
        {
            int frame = Time.frameCount;
            if (lastTriggerFrame == frame) return;
            lastTriggerFrame = frame;
            ThrowRequested?.Invoke();
        }
    }
}
