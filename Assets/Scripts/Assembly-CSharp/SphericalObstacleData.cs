using System;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class SphericalObstacleData : DetectableObject
{
	// Token: 0x0600039C RID: 924 RVA: 0x00023A7C File Offset: 0x00021C7C
	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position + base.Center, base.Radius);
	}
}
