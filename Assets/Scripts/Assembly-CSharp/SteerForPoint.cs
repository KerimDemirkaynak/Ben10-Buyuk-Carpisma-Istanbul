using System;
using UnityEngine;

// Token: 0x020000A1 RID: 161
public class SteerForPoint : Steering
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060003C7 RID: 967 RVA: 0x000241A8 File Offset: 0x000223A8
	// (set) Token: 0x060003C8 RID: 968 RVA: 0x000241B0 File Offset: 0x000223B0
	public Vector3 TargetPoint
	{
		get
		{
			return this._targetPoint;
		}
		set
		{
			this._targetPoint = value;
			base.ReportedArrival = false;
		}
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x000241C0 File Offset: 0x000223C0
	private void Awake()
	{
		if (this.TargetPoint == Vector3.zero)
		{
			this.TargetPoint = base.transform.position;
		}
	}

	// Token: 0x060003CA RID: 970 RVA: 0x000241F3 File Offset: 0x000223F3
	protected override Vector3 CalculateForce()
	{
		return base.Vehicle.GetSeekVector(this.TargetPoint, false);
	}

	// Token: 0x0400044E RID: 1102
	private Vector3 _targetPoint = Vector3.zero;
}
