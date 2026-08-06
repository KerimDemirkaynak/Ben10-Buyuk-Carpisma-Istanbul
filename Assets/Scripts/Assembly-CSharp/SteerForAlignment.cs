using System;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class SteerForAlignment : SteerForNeighbors
{
	// Token: 0x0600039E RID: 926 RVA: 0x00023AB2 File Offset: 0x00021CB2
	protected override Vector3 CalculateNeighborContribution(Vehicle other)
	{
		return other.transform.forward;
	}
}
