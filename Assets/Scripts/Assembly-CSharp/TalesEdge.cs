using System;

// Token: 0x02000063 RID: 99
public class TalesEdge
{
	// Token: 0x0600019D RID: 413 RVA: 0x0000BB5C File Offset: 0x00009D5C
	public TalesEdge(TalesNode from, TalesNode to, float cost)
	{
		this.cost = cost;
		this._from = from;
		this._to = to;
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000BB79 File Offset: 0x00009D79
	public TalesEdge()
	{
		this.cost = 0f;
		this._from = null;
		this._to = null;
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x0600019F RID: 415 RVA: 0x0000BB9A File Offset: 0x00009D9A
	public TalesNode To
	{
		get
		{
			return this._to;
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000BBA2 File Offset: 0x00009DA2
	public TalesNode From
	{
		get
		{
			return this._from;
		}
	}

	// Token: 0x0400026A RID: 618
	public float cost;

	// Token: 0x0400026B RID: 619
	private readonly TalesNode _from;

	// Token: 0x0400026C RID: 620
	private readonly TalesNode _to;
}
