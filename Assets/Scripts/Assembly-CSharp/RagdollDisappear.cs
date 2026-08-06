using System;
using UnityEngine;

// Token: 0x02000048 RID: 72
public class RagdollDisappear : MonoBehaviour
{
	// Token: 0x06000128 RID: 296 RVA: 0x00008A6C File Offset: 0x00006C6C
	private void Update()
	{
		if (base.GetComponent<Rigidbody>() != null && !base.GetComponent<Rigidbody>().IsSleeping())
		{
			return;
		}
		base.transform.position -= Vector3.up * Time.deltaTime;
		UnityEngine.Object.Destroy(base.gameObject, 3f);
	}
}
