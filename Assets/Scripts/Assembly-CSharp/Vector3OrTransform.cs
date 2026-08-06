using System;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class Vector3OrTransform
{
	// Token: 0x04000353 RID: 851
	public static readonly string[] choices = new string[]
	{
		"Vector3",
		"Transform"
	};

	// Token: 0x04000354 RID: 852
	public static readonly int vector3Selected = 0;

	// Token: 0x04000355 RID: 853
	public static readonly int transformSelected = 1;

	// Token: 0x04000356 RID: 854
	public int selected;

	// Token: 0x04000357 RID: 855
	public Vector3 vector;

	// Token: 0x04000358 RID: 856
	public Transform transform;
}
