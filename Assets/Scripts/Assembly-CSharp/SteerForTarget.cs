using System;
using UnityEngine;

// Token: 0x020000A7 RID: 167
public class SteerForTarget : Steering
{
	// Token: 0x060003E2 RID: 994 RVA: 0x000249E0 File Offset: 0x00022BE0
	protected override Vector3 CalculateForce()
	{
		return (!this.Target) ? Vector3.zero : base.Vehicle.GetSeekVector(this.Target.position);
	}

	// Token: 0x04000457 RID: 1111
	public Transform Target;
}
