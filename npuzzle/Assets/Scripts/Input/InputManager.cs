using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
	public static event EventHandler<Vector2> OnClick;

	private InputActions actions;

	private void Awake()
	{
		actions = new InputActions();
	}

	private void OnEnable()
	{
		actions.Enable();
	}

	private void OnDisable()
	{
		actions.Disable();
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		;
	}

	// Update is called once per frame
	void Update()
	{
		if (actions.Player.Interact.WasPressedThisFrame())
		{
			OnClick?.Invoke(this, Mouse.current.position.value);
		}
	}
}
