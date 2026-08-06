using System;
using UnityEngine;

// Token: 0x020000AF RID: 175
public class RandomizePosition : MonoBehaviour
{
	// Token: 0x0600042F RID: 1071 RVA: 0x0002537C File Offset: 0x0002357C
	private void Start()
	{
		Vector3 a = UnityEngine.Random.insideUnitSphere * this.Radius;
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		if (this.IsPlanar)
		{
			a.y = 0f;
			insideUnitSphere.x = 0f;
			insideUnitSphere.z = 0f;
		}
		base.transform.position += a * this.Radius;
		base.transform.rotation = Quaternion.Euler(insideUnitSphere * 360f);
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x04000477 RID: 1143
	public float Radius = 3f;

	// Token: 0x04000478 RID: 1144
	public bool IsPlanar;
}
