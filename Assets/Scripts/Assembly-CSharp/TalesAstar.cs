using System;
using System.Collections.Generic;
using C5;
using UnityEngine;

// Token: 0x0200005F RID: 95
internal class TalesAstar
{
	// Token: 0x06000191 RID: 401 RVA: 0x0000B4B4 File Offset: 0x000096B4
	public static TalesAstarPath Calculate(ref List<TalesNode> nodes, TalesNode start, TalesNode end)
	{
		if (start == null || end == null || nodes == null)
		{
			return null;
		}
		System.Collections.Generic.HashSet<TalesNode> hashSet = new System.Collections.Generic.HashSet<TalesNode>();
		Dictionary<TalesNode, float> dictionary = new Dictionary<TalesNode, float>(nodes.Count)
		{
			{
				start,
				0f
			}
		};
		Dictionary<TalesNode, float> dictionary2 = new Dictionary<TalesNode, float>(nodes.Count)
		{
			{
				start,
				Vector3.Distance(start.position, end.position)
			}
		};
		Dictionary<TalesNode, TalesNode> dictionary3 = new Dictionary<TalesNode, TalesNode>();
		start.fScore = dictionary2[start];
		start.handle = null;
		IntervalHeap<TalesNode> intervalHeap = new IntervalHeap<TalesNode>(new TalesAstar.TalesNodeComparer());
		intervalHeap.Add(ref start.handle, start);
		while (intervalHeap.Count > 0)
		{
			TalesNode talesNode = intervalHeap.FindMin();
			if (talesNode == end)
			{
				return TalesAstar.ReconstuctPath(ref dictionary3, talesNode);
			}
			intervalHeap.DeleteMin();
			hashSet.Add(talesNode);
			foreach (TalesEdge talesEdge in talesNode.edges)
			{
				if (talesEdge.To != null)
				{
					if (!hashSet.Contains(talesEdge.To))
					{
						float num = dictionary[talesNode] + talesEdge.cost;
						bool flag = false;
						TalesNode talesNode2;
						if (!intervalHeap.Find(talesEdge.To.handle, out talesNode2))
						{
							talesEdge.To.handle = null;
							intervalHeap.Add(ref talesEdge.To.handle, talesEdge.To);
							flag = true;
						}
						else if (num < dictionary[talesEdge.To])
						{
							flag = true;
						}
						if (flag)
						{
							try
							{
								dictionary3[talesEdge.To] = talesNode;
								dictionary[talesEdge.To] = num;
								dictionary2[talesEdge.To] = Vector3.Distance(talesEdge.To.position, end.position);
								intervalHeap.Delete(talesEdge.To.handle);
								talesEdge.To.fScore = dictionary[talesEdge.To] + dictionary2[talesEdge.To];
								talesEdge.To.handle = null;
								intervalHeap.Add(ref talesEdge.To.handle, talesEdge.To);
							}
							catch (KeyNotFoundException)
							{
							}
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000B75C File Offset: 0x0000995C
	private static TalesAstarPath ReconstuctPath(ref Dictionary<TalesNode, TalesNode> cameFrom, TalesNode current)
	{
		if (cameFrom.ContainsKey(current) && cameFrom[current] != null)
		{
			TalesAstarPath talesAstarPath = TalesAstar.ReconstuctPath(ref cameFrom, cameFrom[current]);
			talesAstarPath.path.Add(current);
			return talesAstarPath;
		}
		return new TalesAstarPath(current);
	}

	// Token: 0x02000060 RID: 96
	private class TalesNodeComparer : IComparer<TalesNode>
	{
		// Token: 0x06000194 RID: 404 RVA: 0x0000B7A8 File Offset: 0x000099A8
		public int Compare(TalesNode x, TalesNode y)
		{
			if (Math.Abs(x.fScore - y.fScore) < 1E-45f)
			{
				return 0;
			}
			if (x.fScore > y.fScore)
			{
				return 1;
			}
			return -1;
		}
	}
}
