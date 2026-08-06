using System;
using UnityEngine;

// Token: 0x020000A8 RID: 168
public class SteerForTether : Steering
{
	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060003E4 RID: 996 RVA: 0x00024A30 File Offset: 0x00022C30
	// (set) Token: 0x060003E5 RID: 997 RVA: 0x00024A38 File Offset: 0x00022C38
	public float MaximumDistance
	{
		get
		{
			return this._maximumDistance;
		}
		set
		{
			this._maximumDistance = Mathf.Clamp(value, 0f, float.MaxValue);
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060003E6 RID: 998 RVA: 0x00024A50 File Offset: 0x00022C50
	// (set) Token: 0x060003E7 RID: 999 RVA: 0x00024A58 File Offset: 0x00022C58
	public Vector3 TetherPosition
	{
		get
		{
			return this._tetherPosition;
		}
		set
		{
			this._tetherPosition = value;
		}
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00024A64 File Offset: 0x00022C64
	protected override Vector3 CalculateForce()
	{
		Vector3 result = Vector3.zero;
		Vector3 a = this.TetherPosition - base.Vehicle.Position;
		float magnitude = a.magnitude;
		if (magnitude > this._maximumDistance)
		{
			result = a - base.Vehicle.Velocity;
		}
		return result;
	}

	// Token: 0x04000458 RID: 1112
	[SerializeField]
	private float _maximumDistance = 30f;

	// Token: 0x04000459 RID: 1113
	[SerializeField]
	private Vector3 _tetherPosition;
}
