using System;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class MuzzleFire : MonoBehaviour
{
	// Token: 0x06000100 RID: 256 RVA: 0x00007AD9 File Offset: 0x00005CD9
	private void Update()
	{
		base.transform.localEulerAngles = new Vector3(0f, 0f, UnityEngine.Random.Range(0f, 90f));
	}
}
