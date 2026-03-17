using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
public class EnemyCharacter : Singleton<EnemyCharacter>
{
	public Action<GameObject, float> onSoundMade;

	[SerializeField] private float movementSpeed = 3f;
	[SerializeField] private float turningSpeed = 1f;
	[SerializeField] private float stoppingDistance = 1f;
	private GameObject target;
	private NavMeshPath path;
	private Rigidbody characterRigidbody;
	private float lastTargetSoundValue = 0f;

	protected override void Awake()
	{
		base.Awake();
		characterRigidbody = GetComponent<Rigidbody>();
		path = new NavMeshPath();
	}

	private void OnEnable()
	{
		onSoundMade += DetectSoundSource;
	}

	private void OnDisable()
	{
		onSoundMade = null;
		lastTargetSoundValue = 0;
	}

	private void FixedUpdate()
	{
		PathfindToTarget();
		MoveCharacter();
	}

	#region Movement
	private void PathfindToTarget()
	{
		if (!target)
			return;

		NavMesh.CalculatePath(transform.position, target.transform.position, NavMesh.AllAreas, path);

		// Debug path
		for (int i = 0; i < path.corners.Length - 1; i++)
			Debug.DrawLine(path.corners[i], path.corners[i + 1], Color.red);
	}

	private void MoveCharacter()
	{
		// If invalid path/target, don't move
		if (path.corners.Length < 1 || !target)
			return;
		
		// If too close to the target, rotate but don't move
		if (Vector3.Distance(transform.position, target.transform.position) <= stoppingDistance)
		{
			RotateCharacter(target.transform.position - transform.position);
			return;
		}

		// Move the character towards target
		Vector3 moveDirection = (path.corners[1] - transform.position);
		moveDirection.y = 0;
		moveDirection.Normalize();

		characterRigidbody.AddForce(moveDirection * movementSpeed * Time.deltaTime, ForceMode.VelocityChange);
		RotateCharacter(moveDirection);
	}

	private void RotateCharacter(Vector3 rotateDirection)
	{
		rotateDirection.y = 0;
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rotateDirection, Vector3.up), turningSpeed * Time.deltaTime);
	}
	#endregion

	#region TargetDetection
	private void DetectSoundSource(GameObject soundSource, float soundStrength)
	{
		if (lastTargetSoundValue < soundStrength)
		{
			target = soundSource;
			lastTargetSoundValue = soundStrength;
		}
	}
	#endregion
}
