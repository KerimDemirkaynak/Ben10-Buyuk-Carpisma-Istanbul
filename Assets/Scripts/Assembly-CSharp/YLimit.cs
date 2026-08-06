using System;
using UnityEngine;

// Token: 0x0200007E RID: 126
public class YLimit : MonoBehaviour
{
	// Token: 0x0600021F RID: 543 RVA: 0x00010B46 File Offset: 0x0000ED46
	public void OnTriggerEnter(Collider col)
	{
		UnityEngine.Object.Destroy(col.gameObject);
	}
}
