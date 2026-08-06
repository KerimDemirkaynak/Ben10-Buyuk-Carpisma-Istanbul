using System;
using UnityEngine;

// Token: 0x0200009C RID: 156
public class SteerForCohesion : SteerForNeighbors
{
	// Token: 0x060003A0 RID: 928 RVA: 0x00023ABF File Offset: 0x00021CBF
	protected override Vector3 CalculateNeighborContribution(Vehicle other)
	{
		return other.Position;
	}
}
