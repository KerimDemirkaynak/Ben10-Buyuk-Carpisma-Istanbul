using System;
using UnityEngine;

// Token: 0x020000A4 RID: 164
public class SteerForSpeed : Steering
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060003D4 RID: 980 RVA: 0x00024509 File Offset: 0x00022709
	// (set) Token: 0x060003D5 RID: 981 RVA: 0x00024511 File Offset: 0x00022711
	public float TargetSpeed
	{
		get
		{
			return this._targetSpeed;
		}
		set
		{
			this._targetSpeed = value;
		}
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0002451A File Offset: 0x0002271A
	protected override Vector3 CalculateForce()
	{
		return base.Vehicle.GetTargetSpeedVector(this.TargetSpeed);
	}

	// Token: 0x04000451 RID: 1105
	[SerializeField]
	private float _targetSpeed = 5f;
}
