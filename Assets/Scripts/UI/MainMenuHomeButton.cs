using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MainMenuHomeButton : Button
{
    private float reboundUntil;

    public bool MotionEnabled { private get; set; }
    public Outline FocusOutline { private get; set; }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        if (eventData.button == PointerEventData.InputButton.Left && IsInteractable())
            reboundUntil = Time.unscaledTime + .22f;
    }

    private void Update()
    {
        var visual = targetGraphic.rectTransform;
        var state = currentSelectionState;
        FocusOutline.enabled = IsInteractable() && EventSystem.current?.currentSelectedGameObject == gameObject;
        bool active = MotionEnabled && IsInteractable();
        bool pressed = active && state == SelectionState.Pressed;
        bool raised = active && (state == SelectionState.Highlighted || state == SelectionState.Selected);
        float rebound = active ? Mathf.Clamp01((reboundUntil - Time.unscaledTime) / .22f) : 0;
        float lift = pressed ? -3f : raised ? 4f : 0f;
        float scale = (pressed ? .98f : raised ? 1.025f : 1f) + Mathf.Sin(rebound * Mathf.PI) * .018f;
        float blend = MotionEnabled ? 1f - Mathf.Exp(-24f * Time.unscaledDeltaTime) : 1f;
        visual.localScale = Vector3.Lerp(visual.localScale, Vector3.one * scale, blend);
        visual.anchoredPosition = Vector2.Lerp(visual.anchoredPosition, Vector2.up * lift, blend);
    }
}
