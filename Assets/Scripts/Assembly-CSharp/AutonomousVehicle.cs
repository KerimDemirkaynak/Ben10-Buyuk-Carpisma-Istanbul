using System;
using UnityEngine;
using UnitySteer;

// Token: 0x02000094 RID: 148
public class AutonomousVehicle : Vehicle
{
	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000361 RID: 865 RVA: 0x00023187 File Offset: 0x00021387
	// (set) Token: 0x06000362 RID: 866 RVA: 0x0002318F File Offset: 0x0002138F
	public float AccelerationSmoothRate
	{
		get
		{
			return this._accelerationSmoothRate;
		}
		set
		{
			this._accelerationSmoothRate = value;
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000363 RID: 867 RVA: 0x00023198 File Offset: 0x00021398
	public Vector3 LastRawForce
	{
		get
		{
			return this._lastRawForce;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000364 RID: 868 RVA: 0x000231A0 File Offset: 0x000213A0
	public Vector3 LastAppliedVelocity
	{
		get
		{
			return this._lastAppliedVelocity;
		}
	}

	// Token: 0x06000365 RID: 869 RVA: 0x000231A8 File Offset: 0x000213A8
	private void Start()
	{
		this._rigidbody = base.GetComponent<Rigidbody>();
		this._characterController = base.GetComponent<CharacterController>();
		if (base.HasInertia)
		{
			Debug.LogError("AutonomousVehicle should not have HasInertia set to TRUE. See the release notes of UnitySteer 2.1 for details.");
		}
	}

	// Token: 0x06000366 RID: 870 RVA: 0x000231D8 File Offset: 0x000213D8
	private void FixedUpdate()
	{
		Vector3 vector = Vector3.zero;
		foreach (Steering steering in base.Steerings)
		{
			if (steering.enabled)
			{
				vector += steering.WeighedForce;
			}
		}
		if (base.CanMove)
		{
			this.ApplySteeringForce(vector, Time.fixedDeltaTime);
		}
		else
		{
			base.Speed = 0f;
		}
	}

	// Token: 0x06000367 RID: 871 RVA: 0x0002324C File Offset: 0x0002144C
	private void ApplySteeringForce(Vector3 force, float elapsedTime)
	{
		if (base.MaxForce == 0f || base.MaxSpeed == 0f || elapsedTime == 0f)
		{
			return;
		}
		if (base.IsPlanar)
		{
			force.y = 0f;
		}
		this._lastRawForce = force;
		Vector3 a = Vector3.ClampMagnitude(force, base.MaxForce);
		Vector3 vector = a / base.Mass;
		if (vector.sqrMagnitude == 0f)
		{
			base.Speed = 0f;
		}
		Vector3 vector2 = base.Velocity;
		if (this._accelerationSmoothRate > 0f)
		{
			this._smoothedAcceleration = OpenSteerUtility.blendIntoAccumulator(this._accelerationSmoothRate, vector, this._smoothedAcceleration);
		}
		else
		{
			this._smoothedAcceleration = vector;
		}
		vector2 += this._smoothedAcceleration * elapsedTime;
		vector2 = Vector3.ClampMagnitude(vector2, base.MaxSpeed);
		this._lastAppliedVelocity = vector2;
		base.Speed = vector2.magnitude;
		Vector3 vector3 = vector2 * elapsedTime;
		if (this._characterController != null)
		{
			this._characterController.Move(vector3);
		}
		else if (this._rigidbody == null || this._rigidbody.isKinematic)
		{
			base.transform.position += vector3;
		}
		else
		{
			this._rigidbody.MovePosition(this._rigidbody.position + vector3);
		}
		this.RegenerateLocalSpace(vector2);
	}

	// Token: 0x04000425 RID: 1061
	private Vector3 _smoothedAcceleration;

	// Token: 0x04000426 RID: 1062
	private Rigidbody _rigidbody;

	// Token: 0x04000427 RID: 1063
	private CharacterController _characterController;

	// Token: 0x04000428 RID: 1064
	[SerializeField]
	private float _accelerationSmoothRate = 0.4f;

	// Token: 0x04000429 RID: 1065
	private Vector3 _lastRawForce = Vector3.zero;

	// Token: 0x0400042A RID: 1066
	private Vector3 _lastAppliedVelocity = Vector3.zero;
}
