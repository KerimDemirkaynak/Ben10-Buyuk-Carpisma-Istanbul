using System;
using UnityEngine;

// Token: 0x020000A3 RID: 163
public class SteerForSeparation : SteerForNeighbors
{
	// Token: 0x060003D2 RID: 978 RVA: 0x000244C0 File Offset: 0x000226C0
	protected override Vector3 CalculateNeighborContribution(Vehicle other)
	{
		Vector3 vector = other.Position - base.Vehicle.Position;
		float num = Vector3.Dot(vector, vector);
		return vector / -num;
	}
}
