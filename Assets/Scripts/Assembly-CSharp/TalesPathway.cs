using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnitySteer;

// Token: 0x02000076 RID: 118
internal class TalesPathway : Pathway
{
	// Token: 0x060001EC RID: 492 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
	protected override Vector3 GetFirstPoint()
	{
		return (this.path == null) ? Vector3.zero : this.path[0].position;
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000EB03 File Offset: 0x0000CD03
	protected override Vector3 GetLastPoint()
	{
		return (this.path == null) ? Vector3.zero : this.path.Last<TalesNode>().position;
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000EB2A File Offset: 0x0000CD2A
	protected override int GetSegmentCount()
	{
		return this.path.Count - 1;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000EB3C File Offset: 0x0000CD3C
	protected override float GetTotalPathLength()
	{
		float num = 0f;
		for (int i = 1; i < this.path.Count; i++)
		{
			num += Vector3.Distance(this.path[i - 1].position, this.path[i].position);
		}
		return num;
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000EB98 File Offset: 0x0000CD98
	public override Vector3 MapPathDistanceToPoint(float pathDistance)
	{
		float num = pathDistance;
		int num2 = 0;
		while (num >= 0f)
		{
			num -= Vector3.Distance(this.path[num2].position, this.path[num2 + 1].position);
			num2++;
		}
		num += Vector3.Distance(this.path[num2 - 1].position, this.path[num2].position);
		Vector3 normalized = (this.path[num2].position - this.path[num2 - 1].position).normalized;
		return normalized * num;
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000EC50 File Offset: 0x0000CE50
	public override Vector3 MapPointToPath(Vector3 point, ref PathRelativePosition tStruct)
	{
		return base.MapPointToPath(point, ref tStruct);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000EC5A File Offset: 0x0000CE5A
	public override float MapPointToPathDistance(Vector3 point)
	{
		return base.MapPointToPathDistance(point);
	}

	// Token: 0x040002DD RID: 733
	public List<TalesNode> path = new List<TalesNode>();
}
