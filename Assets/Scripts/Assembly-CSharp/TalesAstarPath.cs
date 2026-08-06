using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x02000061 RID: 97
public class TalesAstarPath
{
	// Token: 0x06000195 RID: 405 RVA: 0x0000B7E7 File Offset: 0x000099E7
	public TalesAstarPath()
	{
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000B7FA File Offset: 0x000099FA
	public TalesAstarPath(TalesNode node)
	{
		this.path.Add(node);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000B819 File Offset: 0x00009A19
	public TalesAstarPath(IEnumerable<TalesNode> nodes)
	{
		this.path.AddRange(nodes);
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000B838 File Offset: 0x00009A38
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (TalesNode value in this.path)
		{
			stringBuilder.Append(value).Append(" ");
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0400025F RID: 607
	public List<TalesNode> path = new List<TalesNode>();
}
