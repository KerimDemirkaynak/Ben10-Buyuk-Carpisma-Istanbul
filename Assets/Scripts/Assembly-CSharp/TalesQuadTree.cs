using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200006A RID: 106
public class TalesQuadTree
{
	// Token: 0x060001BB RID: 443 RVA: 0x0000CCBB File Offset: 0x0000AEBB
	public void Init(Rect rect)
	{
		this.root = new TalesQuadNode(rect, null);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000CCCC File Offset: 0x0000AECC
	public void AddNode(TalesNode node)
	{
		TalesQuadNode talesQuadNode = this.root;
		while (talesQuadNode.branches != null)
		{
			using (IEnumerator<TalesQuadNode> enumerator = (from quadNode in talesQuadNode.branches
			where quadNode.rect.Contains(new Vector2(node.position.x, node.position.z))
			select quadNode).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					TalesQuadNode talesQuadNode2 = enumerator.Current;
					talesQuadNode = talesQuadNode2;
				}
			}
		}
		if (talesQuadNode.leaf == null)
		{
			talesQuadNode.leaf = node;
		}
		else
		{
			while (talesQuadNode.leaf != null)
			{
				talesQuadNode.Split();
				using (IEnumerator<TalesQuadNode> enumerator2 = (from quadNode in talesQuadNode.branches
				where quadNode.rect.Contains(new Vector2(node.position.x, node.position.z))
				select quadNode).GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						TalesQuadNode talesQuadNode3 = enumerator2.Current;
						talesQuadNode = talesQuadNode3;
					}
				}
			}
			talesQuadNode.leaf = node;
		}
	}

	// Token: 0x060001BD RID: 445 RVA: 0x0000CE10 File Offset: 0x0000B010
	public TalesNode GetNearestNode(Vector3 position)
	{
		Vector2 vec2 = new Vector2(position.x, position.z);
		if (!this.root.rect.Contains(vec2))
		{
			return null;
		}
		TalesQuadNode talesQuadNode = this.root;
		while (talesQuadNode.branches != null)
		{
			using (IEnumerator<TalesQuadNode> enumerator = (from quadNode in talesQuadNode.branches
			where quadNode.rect.Contains(vec2)
			select quadNode).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					TalesQuadNode talesQuadNode2 = enumerator.Current;
					talesQuadNode = talesQuadNode2;
				}
			}
		}
		return talesQuadNode.leaf ?? this.FindFirstNode(talesQuadNode.parent);
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
	public TalesNode FindFirstNode(TalesQuadNode node)
	{
		if (node.leaf != null)
		{
			return node.leaf;
		}
		TalesNode result2;
		if (node.branches == null)
		{
			result2 = null;
		}
		else
		{
			result2 = node.branches.Select(new Func<TalesQuadNode, TalesNode>(this.FindFirstNode)).FirstOrDefault((TalesNode result) => result != null);
		}
		return result2;
	}

	// Token: 0x04000283 RID: 643
	public TalesQuadNode root;
}
