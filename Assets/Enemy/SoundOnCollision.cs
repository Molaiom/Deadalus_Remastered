using UnityEngine;

public class SoundOnCollision : MonoBehaviour
{
	[Header("Sound on collision")]
	[SerializeField] protected float collisionForceThreshold = 3f;
	[SerializeField][Range(0, 10)] protected float collisionSoundMultiplier = 1f;
	[SerializeField] protected AudioClip defaultCollisionSound;

	protected virtual void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.GetComponent<SoundOnCollision>())
			return;

		float collisionForce = collision.relativeVelocity.magnitude * collisionSoundMultiplier;
		Debug.Log($"{gameObject.name}, sound strength: {collisionForce}");

		if (collisionForce >= collisionForceThreshold)
		{
			EnemyCharacter.Instance?.onSoundMade(gameObject, collisionForce);
		}
	}
}
