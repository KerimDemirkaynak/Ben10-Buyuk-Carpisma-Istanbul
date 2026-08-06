using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000069 RID: 105
public class TalesQuadNode
{
	// Token: 0x060001B6 RID: 438 RVA: 0x0000CA59 File Offset: 0x0000AC59
	public TalesQuadNode(Rect rectangle, TalesQuadNode parent)
	{
		this.rect = rectangle;
		this.parent = parent;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000210D File Offset: 0x0000030D
	public TalesQuadNode()
	{
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000CA70 File Offset: 0x0000AC70
	public void Split()
	{
		this.branches = new List<TalesQuadNode>(4)
		{
			new TalesQuadNode(new Rect(this.rect.x, this.rect.y, this.rect.width / 2f, this.rect.height / 2f), this),
			new TalesQuadNode(new Rect(this.rect.x + this.rect.width / 2f, this.rect.y, this.rect.width / 2f, this.rect.height / 2f), this),
			new TalesQuadNode(new Rect(this.rect.x, this.rect.y + this.rect.height / 2f, this.rect.width / 2f, this.rect.height / 2f), this),
			new TalesQuadNode(new Rect(this.rect.x + this.rect.width / 2f, this.rect.y + this.rect.height / 2f, this.rect.width / 2f, this.rect.height / 2f), this)
		};
		using (IEnumerator<TalesQuadNode> enumerator = (from node in this.branches
		where this.leaf != null && node.rect.Contains(new Vector2(this.leaf.position.x, this.leaf.position.z))
		select node).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				TalesQuadNode talesQuadNode = enumerator.Current;
				talesQuadNode.leaf = this.leaf;
				this.leaf = null;
			}
		}
	}

	// Token: 0x0400027F RID: 639
	public List<TalesQuadNode> branches;

	// Token: 0x04000280 RID: 640
	public TalesNode leaf;

	// Token: 0x04000281 RID: 641
	public Rect rect;

	// Token: 0x04000282 RID: 642
	public TalesQuadNode parent;
}
