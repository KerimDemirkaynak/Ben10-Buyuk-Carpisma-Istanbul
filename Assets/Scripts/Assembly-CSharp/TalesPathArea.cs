using System;
using System.Collections.Generic;
using System.Linq;
using C5;
using UnityEngine;
using UnitySteer;

// Token: 0x02000068 RID: 104
public class TalesPathArea : MonoBehaviour
{
	// Token: 0x060001AF RID: 431 RVA: 0x0000BD88 File Offset: 0x00009F88
	public void Start()
	{
		this.GenerateNodes();
		this.tree = new TalesQuadTree();
		this.tree.Init(new Rect(base.transform.position.x - this.size.x / 2f, base.transform.position.z - this.size.z / 2f, this.size.x, this.size.z));
		foreach (TalesNode node in this.nodes)
		{
			this.tree.AddNode(node);
		}
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000BE74 File Offset: 0x0000A074
	public Vector3Pathway GetVec3Pathway(Vector3 start, Vector3 end)
	{
		TalesAstarPath talesAstarPath = this.GetPath(start, end);
		if (talesAstarPath != null && talesAstarPath.path.Count > 1)
		{
			List<Vector3> list = (from talesNode in talesAstarPath.path
			select talesNode.position).ToList<Vector3>();
			ArrayList<Vector3> arrayList = new ArrayList<Vector3>();
			foreach (Vector3 item in list)
			{
				arrayList.Add(item);
			}
			return new Vector3Pathway(arrayList, 1f, false);
		}
		return null;
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000BF40 File Offset: 0x0000A140
	public TalesAstarPath GetPath(Vector3 start, Vector3 end)
	{
		return TalesAstar.Calculate(ref this.nodes, this.tree.GetNearestNode(start), this.tree.GetNearestNode(end));
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000BF68 File Offset: 0x0000A168
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireCube(base.transform.position, this.size);
		if (this.nodes != null && this.nodes.Count > 0)
		{
			foreach (TalesNode talesNode in this.nodes)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawCube(talesNode.position, Vector3.one * 0.1f);
				foreach (TalesEdge talesEdge in talesNode.edges)
				{
					Gizmos.color = Color.red;
					Gizmos.DrawLine(talesEdge.From.position, talesEdge.To.position);
				}
			}
		}
		if (this.path != null)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawCube(this.path.path[0].position, Vector3.one * 0.2f);
			for (int i = 1; i < this.path.path.Count - 1; i++)
			{
				Gizmos.DrawCube(this.path.path[i].position, Vector3.one * 0.2f);
				Gizmos.DrawLine(this.path.path[i].position, this.path.path[i + 1].position);
			}
			Gizmos.DrawCube(this.path.path[this.path.path.Count - 1].position, Vector3.one * 0.2f);
		}
		if (this.tree != null)
		{
			TalesPathArea.DrawRectGizmos(this.tree.root);
		}
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
	private static void DrawRectGizmos(TalesQuadNode root)
	{
		Gizmos.color = Color.cyan;
		if (root.branches == null)
		{
			Gizmos.DrawWireCube(new Vector3(root.rect.x + root.rect.width / 2f, 0f, root.rect.y + root.rect.height / 2f), new Vector3(root.rect.width, 0f, root.rect.height));
		}
		else
		{
			foreach (TalesQuadNode root2 in root.branches)
			{
				TalesPathArea.DrawRectGizmos(root2);
			}
		}
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000C2A0 File Offset: 0x0000A4A0
	public void GenerateNodes()
	{
		this.nodes.Clear();
		int num = Mathf.FloorToInt(this.size.x / this.generatedNodeDensity);
		int num2 = Mathf.FloorToInt(this.size.z / this.generatedNodeDensity);
		TalesNode[,] array = new TalesNode[num, num2];
		float num3 = base.transform.position.x + this.generatedNodeDensity / 2f;
		float y = base.transform.position.y;
		float num4 = base.transform.position.z + this.generatedNodeDensity / 2f;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Ray ray = new Ray(new Vector3(num3 - this.size.x / 2f + this.generatedNodeDensity * (float)i, y + this.size.y / 4f, num4 - this.size.z / 2f + this.generatedNodeDensity * (float)j), Vector3.down);
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, this.size.y, this.nodeGeneratorMask))
				{
					if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("Terrain") && !Physics.CheckSphere(raycastHit.point, this.nodeSpace, this.nodeSpaceMask))
					{
						TalesNode talesNode = new TalesNode
						{
							position = raycastHit.point
						};
						array[i, j] = talesNode;
					}
				}
				else
				{
					array[i, j] = null;
				}
			}
		}
		for (int k = 0; k < num; k++)
		{
			for (int l = 0; l < num2; l++)
			{
				if (array[k, l] != null)
				{
					if (k - 1 >= 0 && l - 1 >= 0 && array[k - 1, l - 1] != null && !Physics.Linecast(array[k, l].position, array[k - 1, l - 1].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k - 1, l - 1], Vector3.Distance(array[k - 1, l - 1].position, array[k, l].position));
					}
					if (k >= 0 && l - 1 >= 0 && array[k, l - 1] != null && !Physics.Linecast(array[k, l].position, array[k, l - 1].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k, l - 1], Vector3.Distance(array[k, l - 1].position, array[k, l].position));
					}
					if (k - 1 >= 0 && l >= 0 && array[k - 1, l] != null && !Physics.Linecast(array[k, l].position, array[k - 1, l].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k - 1, l], Vector3.Distance(array[k - 1, l].position, array[k, l].position));
					}
					if (k + 1 >= 0 && l - 1 >= 0 && k + 1 < num && array[k + 1, l - 1] != null && !Physics.Linecast(array[k, l].position, array[k + 1, l - 1].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k + 1, l - 1], Vector3.Distance(array[k + 1, l - 1].position, array[k, l].position));
					}
					if (k - 1 >= 0 && l + 1 >= 0 && l + 1 < num2 && array[k - 1, l + 1] != null && !Physics.Linecast(array[k, l].position, array[k - 1, l + 1].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k - 1, l + 1], Vector3.Distance(array[k - 1, l + 1].position, array[k, l].position));
					}
					if (k + 1 >= 0 && l >= 0 && k + 1 < num && array[k + 1, l] != null && !Physics.Linecast(array[k, l].position, array[k + 1, l].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k + 1, l], Vector3.Distance(array[k + 1, l].position, array[k, l].position));
					}
					if (k >= 0 && l + 1 >= 0 && l + 1 < num2 && array[k, l + 1] != null && !Physics.Linecast(array[k, l].position, array[k, l + 1].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k, l + 1], Vector3.Distance(array[k, l + 1].position, array[k, l].position));
					}
					if (k + 1 >= 0 && l + 1 >= 0 && k + 1 < num && l + 1 < num2 && array[k + 1, l + 1] != null && !Physics.Linecast(array[k, l].position, array[k + 1, l + 1].position, 1 << LayerMask.NameToLayer("Props")))
					{
						array[k, l].AddEdge(array[k + 1, l + 1], Vector3.Distance(array[k + 1, l + 1].position, array[k, l].position));
					}
				}
			}
		}
		TalesNode[,] array2 = array;
		int length = array2.GetLength(0);
		int length2 = array2.GetLength(1);
		for (int m = 0; m < length; m++)
		{
			for (int n = 0; n < length2; n++)
			{
				TalesNode talesNode2 = array2[m, n];
				if (talesNode2 != null)
				{
					this.nodes.Add(talesNode2);
				}
			}
		}
	}

	// Token: 0x04000276 RID: 630
	public float generatedNodeDensity = 1f;

	// Token: 0x04000277 RID: 631
	public float nodeSpace = 1f;

	// Token: 0x04000278 RID: 632
	public List<TalesNode> nodes = new List<TalesNode>();

	// Token: 0x04000279 RID: 633
	public TalesAstarPath path;

	// Token: 0x0400027A RID: 634
	public Vector3 size = Vector3.one;

	// Token: 0x0400027B RID: 635
	public TalesQuadTree tree;

	// Token: 0x0400027C RID: 636
	public LayerMask nodeGeneratorMask;

	// Token: 0x0400027D RID: 637
	public LayerMask nodeSpaceMask;
}
