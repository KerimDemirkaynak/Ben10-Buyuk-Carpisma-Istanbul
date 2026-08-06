using System;
using UnityEngine;

// Token: 0x020000AB RID: 171
public class Vehicle : DetectableObject
{
	// Token: 0x17000061 RID: 97
	// (get) Token: 0x060003FE RID: 1022 RVA: 0x00024D15 File Offset: 0x00022F15
	// (set) Token: 0x060003FF RID: 1023 RVA: 0x00024D1D File Offset: 0x00022F1D
	public bool CanMove
	{
		get
		{
			return this._canMove;
		}
		set
		{
			this._canMove = value;
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000400 RID: 1024 RVA: 0x00024D26 File Offset: 0x00022F26
	// (set) Token: 0x06000401 RID: 1025 RVA: 0x00024D2E File Offset: 0x00022F2E
	public bool HasInertia
	{
		get
		{
			return this._hasInertia;
		}
		set
		{
			this._hasInertia = value;
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x00024D37 File Offset: 0x00022F37
	// (set) Token: 0x06000403 RID: 1027 RVA: 0x00024D3F File Offset: 0x00022F3F
	public bool IsPlanar
	{
		get
		{
			return this._isPlanar;
		}
		set
		{
			this._isPlanar = value;
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000404 RID: 1028 RVA: 0x00024D48 File Offset: 0x00022F48
	// (set) Token: 0x06000405 RID: 1029 RVA: 0x00024D88 File Offset: 0x00022F88
	public float Mass
	{
		get
		{
			return (!(base.GetComponent<Rigidbody>() != null) || this._overrideRigidbodyMass) ? this._internalMass : base.GetComponent<Rigidbody>().mass;
		}
		set
		{
			if (base.GetComponent<Rigidbody>() != null && !this._overrideRigidbodyMass)
			{
				base.GetComponent<Rigidbody>().mass = value;
			}
			else
			{
				this._internalMass = value;
			}
		}
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000406 RID: 1030 RVA: 0x00024DC9 File Offset: 0x00022FC9
	// (set) Token: 0x06000407 RID: 1031 RVA: 0x00024DD1 File Offset: 0x00022FD1
	public float MaxForce
	{
		get
		{
			return this._maxForce;
		}
		set
		{
			this._maxForce = Mathf.Clamp(value, 0f, float.MaxValue);
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000408 RID: 1032 RVA: 0x00024DE9 File Offset: 0x00022FE9
	// (set) Token: 0x06000409 RID: 1033 RVA: 0x00024DF1 File Offset: 0x00022FF1
	public float MaxSpeed
	{
		get
		{
			return this._maxSpeed;
		}
		set
		{
			this._maxSpeed = Mathf.Clamp(value, 0f, float.MaxValue);
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x0600040A RID: 1034 RVA: 0x00024E09 File Offset: 0x00023009
	// (set) Token: 0x0600040B RID: 1035 RVA: 0x00024E11 File Offset: 0x00023011
	public bool OverrideRigidbodyMass
	{
		get
		{
			return this._overrideRigidbodyMass;
		}
		set
		{
			this._overrideRigidbodyMass = value;
		}
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x0600040C RID: 1036 RVA: 0x00024E1A File Offset: 0x0002301A
	public Radar Radar
	{
		get
		{
			if (this._radar == null)
			{
				this._radar = base.GetComponent<Radar>();
			}
			return this._radar;
		}
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x0600040D RID: 1037 RVA: 0x00024E3F File Offset: 0x0002303F
	// (set) Token: 0x0600040E RID: 1038 RVA: 0x00024E47 File Offset: 0x00023047
	public float ArrivalRadius
	{
		get
		{
			return this._arrivalRadius;
		}
		set
		{
			this._arrivalRadius = Mathf.Clamp(value, 0.01f, float.MaxValue);
			this.RecalculateScaledValues();
		}
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x0600040F RID: 1039 RVA: 0x00024E65 File Offset: 0x00023065
	public float SquaredArrivalRadius
	{
		get
		{
			return this._squaredArrivalRadius;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000410 RID: 1040 RVA: 0x00024E6D File Offset: 0x0002306D
	// (set) Token: 0x06000411 RID: 1041 RVA: 0x00024E75 File Offset: 0x00023075
	public float Speed
	{
		get
		{
			return this._speed;
		}
		set
		{
			this._speed = Mathf.Clamp(value, 0f, this.MaxSpeed);
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000412 RID: 1042 RVA: 0x00024E8E File Offset: 0x0002308E
	// (set) Token: 0x06000413 RID: 1043 RVA: 0x00024E96 File Offset: 0x00023096
	public float SpeedFactorOnTurn
	{
		get
		{
			return this._speedFactorOnTurn;
		}
		set
		{
			this._speedFactorOnTurn = Mathf.Max(0f, value);
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000414 RID: 1044 RVA: 0x00024EA9 File Offset: 0x000230A9
	public Steering[] Steerings
	{
		get
		{
			return this._steerings;
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x06000415 RID: 1045 RVA: 0x00024EB1 File Offset: 0x000230B1
	public Vector3 Velocity
	{
		get
		{
			return this._transform.forward * this._speed;
		}
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00024EC9 File Offset: 0x000230C9
	protected override void Awake()
	{
		base.Awake();
		this._steerings = base.GetComponents<Steering>();
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00024EE0 File Offset: 0x000230E0
	protected virtual void RegenerateLocalSpace(Vector3 newVelocity)
	{
		if (this.Speed > 0f && newVelocity.sqrMagnitude > Vehicle.MIN_FORCE_THRESHOLD)
		{
			Vector3 forward = (this.SpeedFactorOnTurn == 0f) ? newVelocity : (newVelocity / (this.Speed * this.SpeedFactorOnTurn));
			forward.y = ((!this.IsPlanar) ? forward.y : this._transform.forward.y);
			this._transform.forward = forward;
		}
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00024F75 File Offset: 0x00023175
	protected virtual Vector3 AdjustRawSteeringForce(Vector3 force)
	{
		return force;
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00024F78 File Offset: 0x00023178
	protected override void RecalculateScaledValues()
	{
		base.RecalculateScaledValues();
		this._squaredArrivalRadius = this._arrivalRadius * this._arrivalRadius;
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x00024F93 File Offset: 0x00023193
	public override Vector3 PredictFuturePosition(float predictionTime)
	{
		return this._transform.position + this.Velocity * predictionTime;
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00024FB4 File Offset: 0x000231B4
	public bool IsInNeighborhood(Vehicle other, float minDistance, float maxDistance, float cosMaxAngle)
	{
		if (other == this)
		{
			return false;
		}
		Vector3 a = other.Position - base.Position;
		float sqrMagnitude = a.sqrMagnitude;
		if (sqrMagnitude < minDistance * minDistance)
		{
			return true;
		}
		if (sqrMagnitude > maxDistance * maxDistance)
		{
			return false;
		}
		Vector3 rhs = a / Mathf.Sqrt(sqrMagnitude);
		float num = Vector3.Dot(this._transform.forward, rhs);
		return num > cosMaxAngle;
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x00025024 File Offset: 0x00023224
	public Vector3 GetSeekVector(Vector3 target, bool considerVelocity)
	{
		Vector3 vector = Vector3.zero;
		if (this.IsPlanar)
		{
			target.y = base.Position.y;
		}
		float sqrMagnitude = (base.Position - target).sqrMagnitude;
		if (sqrMagnitude > this.SquaredArrivalRadius)
		{
			vector = target - base.Position;
			if (considerVelocity)
			{
				vector -= this.Velocity;
			}
		}
		return vector;
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00025099 File Offset: 0x00023299
	public Vector3 GetSeekVector(Vector3 target)
	{
		return this.GetSeekVector(target, true);
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x000250A4 File Offset: 0x000232A4
	public Vector3 GetTargetSpeedVector(float targetSpeed)
	{
		float maxForce = this.MaxForce;
		float value = targetSpeed - this.Speed;
		return this._transform.forward * Mathf.Clamp(value, -maxForce, maxForce);
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x000250DC File Offset: 0x000232DC
	public float DistanceFromPerimeter(Vehicle other)
	{
		return (base.Position - other.Position).magnitude - base.ScaledRadius - other.ScaledRadius;
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x00025110 File Offset: 0x00023310
	public void ResetOrientation()
	{
		this._transform.up = Vector3.up;
		this._transform.forward = Vector3.forward;
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00025140 File Offset: 0x00023340
	public float PredictNearestApproachTime(Vehicle other)
	{
		Vector3 velocity = this.Velocity;
		Vector3 velocity2 = other.Velocity;
		Vector3 a = velocity2 - velocity;
		float magnitude = a.magnitude;
		if (magnitude == 0f)
		{
			return 0f;
		}
		Vector3 lhs = a / magnitude;
		Vector3 rhs = base.Position - other.Position;
		float num = Vector3.Dot(lhs, rhs);
		return num / magnitude;
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x000251A8 File Offset: 0x000233A8
	public float ComputeNearestApproachPositions(Vehicle other, float time, ref Vector3 ourPosition, ref Vector3 hisPosition)
	{
		return this.ComputeNearestApproachPositions(other, time, ref ourPosition, ref hisPosition, this.Speed, this._transform.forward);
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x000251D4 File Offset: 0x000233D4
	public float ComputeNearestApproachPositions(Vehicle other, float time, ref Vector3 ourPosition, ref Vector3 hisPosition, float ourSpeed, Vector3 ourForward)
	{
		Vector3 b = ourForward * ourSpeed * time;
		Vector3 b2 = other._transform.forward * other.Speed * time;
		ourPosition = base.Position + b;
		hisPosition = other.Position + b2;
		return Vector3.Distance(ourPosition, hisPosition);
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x00025248 File Offset: 0x00023448
	protected override void OnDrawGizmos()
	{
		if (this._drawGizmos)
		{
			base.OnDrawGizmos();
			Gizmos.color = Color.grey;
			Gizmos.DrawWireSphere(base.Position, this._arrivalRadius);
		}
	}

	// Token: 0x04000466 RID: 1126
	private static float MIN_FORCE_THRESHOLD = 0.01f;

	// Token: 0x04000467 RID: 1127
	private Steering[] _steerings;

	// Token: 0x04000468 RID: 1128
	private float _squaredArrivalRadius;

	// Token: 0x04000469 RID: 1129
	[SerializeField]
	private float _speedFactorOnTurn = 1f;

	// Token: 0x0400046A RID: 1130
	[SerializeField]
	private bool _hasInertia;

	// Token: 0x0400046B RID: 1131
	[SerializeField]
	private float _internalMass = 1f;

	// Token: 0x0400046C RID: 1132
	[SerializeField]
	private bool _overrideRigidbodyMass;

	// Token: 0x0400046D RID: 1133
	[SerializeField]
	private bool _isPlanar;

	// Token: 0x0400046E RID: 1134
	[SerializeField]
	private float _arrivalRadius = 1f;

	// Token: 0x0400046F RID: 1135
	private float _speed;

	// Token: 0x04000470 RID: 1136
	[SerializeField]
	private float _maxSpeed = 1f;

	// Token: 0x04000471 RID: 1137
	[SerializeField]
	private float _maxForce = 10f;

	// Token: 0x04000472 RID: 1138
	[SerializeField]
	private bool _canMove = true;

	// Token: 0x04000473 RID: 1139
	private Radar _radar;
}
