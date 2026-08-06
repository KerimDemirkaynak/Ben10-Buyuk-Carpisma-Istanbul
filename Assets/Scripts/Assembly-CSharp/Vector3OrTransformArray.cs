using System;
using UnityEngine;

// Token: 0x02000082 RID: 130
public class Vector3OrTransformArray
{
	// Token: 0x04000359 RID: 857
	public static readonly string[] choices = new string[]
	{
		"Vector3",
		"Transform",
		"Path"
	};

	// Token: 0x0400035A RID: 858
	public static readonly int vector3Selected = 0;

	// Token: 0x0400035B RID: 859
	public static readonly int transformSelected = 1;

	// Token: 0x0400035C RID: 860
	public static readonly int iTweenPathSelected = 2;

	// Token: 0x0400035D RID: 861
	public int selected;

	// Token: 0x0400035E RID: 862
	public Vector3[] vectorArray;

	// Token: 0x0400035F RID: 863
	public Transform[] transformArray;

	// Token: 0x04000360 RID: 864
	public string pathName;
}
