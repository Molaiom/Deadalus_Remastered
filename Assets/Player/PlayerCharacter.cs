using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerCharacter : SoundOnCollision
{
	[Header("Movement")]
	[SerializeField] private InputActionAsset InputActions;
	[SerializeField] private float movementSpeed = 3f;
	[SerializeField] private float jumpForce = 10f;
	[Tooltip("How fast the character falls")]
	[SerializeField] private float smoothFallForce = 20f;
	[SerializeField] private float groundCheckOffset = 0.55f;
	[SerializeField] private float groundCheckRadius = 0.3f;
	[SerializeField] private LayerMask groundCheckLayers;

	[Header("Camera attributes")]
	[SerializeField] private Transform cameraTransform;
	[SerializeField] private float cameraSensitivity = 0.2f;
	[SerializeField] private float maxCameraAngle = 70f;

	private InputAction moveInputAction;
	private InputAction lookInputAction;
	private InputAction jumpInputAction;
	private Vector2 moveInputValue;
	private Vector2 lookInputValue;

	private float cameraXAngle = 0f;
	private float cameraYAngle = 0f;
	private bool isGrounded;
	private Rigidbody characterRigidbody;

	private void Awake()
	{
		characterRigidbody = GetComponent<Rigidbody>();
		moveInputAction = InputSystem.actions.FindAction("Move");
		lookInputAction = InputSystem.actions.FindAction("Look");
		jumpInputAction = InputSystem.actions.FindAction("Jump");
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	private void OnEnable()
	{
		InputActions.FindActionMap("Player").Enable();
		cameraXAngle = cameraTransform.localRotation.eulerAngles.x;
		cameraYAngle = transform.rotation.eulerAngles.y;
	}

	private void OnDisable()
	{
		InputActions.FindActionMap("Player").Disable();
	}

	private void FixedUpdate()
	{
		GroundCheck();
		SmoothFall();
		MoveCharacter();
	}

	private void Update()
	{
		moveInputValue = moveInputAction.ReadValue<Vector2>();
		lookInputValue = lookInputAction.ReadValue<Vector2>();
		if (jumpInputAction.WasPressedThisFrame())
			Jump();
	}

	private void LateUpdate()
	{
		RotateCamera();
	}

	#region Movement
	private void MoveCharacter()
	{
		Vector3 moveDirection = Vector3.zero;

		// Move the player
		if (moveInputValue.magnitude > 0)
			moveDirection = (moveInputValue.y * transform.forward + moveInputValue.x * transform.right).normalized;

		// Reduce the player speed to prevent "sliding"
		else if (moveInputValue.magnitude <= 0 && isGrounded)
			moveDirection = -characterRigidbody.linearVelocity;

		moveDirection.y = 0;
		characterRigidbody.AddForce(moveDirection * movementSpeed * Time.deltaTime, ForceMode.VelocityChange);
	}

	private void RotateCamera()
	{
		cameraYAngle += lookInputValue.x * cameraSensitivity;
		cameraXAngle -= lookInputValue.y * cameraSensitivity;
		cameraXAngle = Mathf.Clamp(cameraXAngle, -maxCameraAngle, maxCameraAngle);

		transform.rotation = Quaternion.Euler(transform.rotation.x, cameraYAngle, transform.rotation.z);
		cameraTransform.localRotation = Quaternion.Euler(cameraXAngle, 0, 0);
	}

	private void GroundCheck()
	{
		Vector3 groundCheckPosition = new(transform.position.x, transform.position.y - groundCheckOffset, transform.position.z);

		if (Physics.CheckSphere(groundCheckPosition, groundCheckRadius, groundCheckLayers, QueryTriggerInteraction.Ignore))
			isGrounded = true;
		else
			isGrounded = false;
	}

	private void Jump()
	{
		if (isGrounded)
			characterRigidbody.AddForceAtPosition(new Vector3(0, jumpForce, 0), Vector3.up, ForceMode.Impulse);
	}

	private void SmoothFall()
	{
		// Makes the character fall faster so it doesn't feel "floaty" when jumping
		if (!isGrounded && characterRigidbody.linearVelocity.y < 0)
			characterRigidbody.AddForce(Vector3.down * smoothFallForce, ForceMode.Acceleration);
	}
	#endregion

	#region Gizmos
	private void OnDrawGizmosSelected()
	{
		Vector3 groundCheckPosition = new(transform.position.x, transform.position.y - groundCheckOffset, transform.position.z);
		Gizmos.color = Color.azure;
		Gizmos.DrawWireSphere(groundCheckPosition, groundCheckRadius);
	}
	#endregion
}