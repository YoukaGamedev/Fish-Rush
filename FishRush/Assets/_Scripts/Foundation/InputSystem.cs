using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputSystem : MonoSingleton<InputSystem>, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
	public enum SwipeDirection { Up, Down, Right, Left }

	private Camera mainCamera;
	private Vector3 startTouchPosition;
	private Vector3 endTouchPosition;

	public Camera MainCamera
	{
		get
		{
			if (mainCamera == null)
			{
				mainCamera = Camera.main;
			}

			return mainCamera;
		}
	}

	private bool IsCameraIncluded => MainCamera != null;

	public event Action OnTouch;
	public event Action OnRelease;
	public event Action<SwipeDirection> OnSwipe;
	public event Action<Vector2> OnDragAction;

	protected override void Awake()
    {
        base.Awake();
		mainCamera = Camera.main;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (IsCameraIncluded)
        {
			OnTouch?.Invoke();
			GetSwipePoints(ref startTouchPosition);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (IsCameraIncluded)
        {
			OnRelease?.Invoke();
			GetSwipePoints(ref endTouchPosition);
			Swipe();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (IsCameraIncluded)
        {
			OnDragAction?.Invoke(eventData.delta);
		}
	}

	private void GetSwipePoints(ref Vector3 point)
	{
		point = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, mainCamera.nearClipPlane));
	}

	public void Swipe()
	{
		var delta = endTouchPosition - startTouchPosition;
		var absDelta = delta.Abs();

		if (delta.x > 0 && absDelta.x > absDelta.y) OnSwipe?.Invoke(SwipeDirection.Right);
		if (delta.x < 0 && absDelta.x > absDelta.y) OnSwipe?.Invoke(SwipeDirection.Left);
		if (delta.y > 0 && absDelta.x < absDelta.y) OnSwipe?.Invoke(SwipeDirection.Up);
		if (delta.y < 0 && absDelta.x < absDelta.y) OnSwipe?.Invoke(SwipeDirection.Down);
	}
}