using System;
using System.Collections.Generic;
using System.Linq;
using C5;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class TalesNode
{
	// Token: 0x060001A2 RID: 418 RVA: 0x0000BBC0 File Offset: 0x00009DC0
	public TalesEdge GetEdge(TalesNode to)
	{
		return this.edges.FirstOrDefault((TalesEdge o) => o.To.Equals(to));
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000BBF4 File Offset: 0x00009DF4
	public void AddEdge(TalesEdge newEdge)
	{
		if (this.edges.Any((TalesEdge o) => o.To == newEdge.To && Mathf.Approximately(o.cost, newEdge.cost)))
		{
			return;
		}
		this.edges.Add(newEdge);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000BC3C File Offset: 0x00009E3C
	public void AddEdge(TalesNode to, float cost)
	{
		if (this.edges.Count((TalesEdge o) => o.To == to && Mathf.Approximately(o.cost, cost)) > 0)
		{
			return;
		}
		this.edges.Add(new TalesEdge(this, to, cost));
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000BC98 File Offset: 0x00009E98
	public List<TalesNode> GetNeighbours()
	{
		return new List<TalesNode>(from edge in this.edges
		select edge.To);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000BCC7 File Offset: 0x00009EC7
	public override string ToString()
	{
		return this.position.ToString();
	}

	// Token: 0x0400026D RID: 621
	public List<TalesEdge> edges = new List<TalesEdge>();

	// Token: 0x0400026E RID: 622
	public Vector3 position;

	// Token: 0x0400026F RID: 623
	public float fScore;

	// Token: 0x04000270 RID: 624
	public IPriorityQueueHandle<TalesNode> handle;
}
