using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class EchoProjectile : MonoBehaviour
{
	// Token: 0x0600008C RID: 140 RVA: 0x00005899 File Offset: 0x00003A99
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.lifeTime);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x000058AC File Offset: 0x00003AAC
	public void Update()
	{
		iTween.MoveUpdate(base.gameObject, new Hashtable
		{
			{
				"position",
				base.transform.position + this.direction
			},
			{
				"orienttopath",
				true
			},
			{
				"time",
				this.time
			}
		});
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00005918 File Offset: 0x00003B18
	public void OnTriggerEnter()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.range, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (Collider collider in array)
			{
				collider.GetComponent<MobHealth>().Damage(this.damage);
			}
		}
		if (this.trail != null)
		{
			this.trail.transform.parent = null;
		}
		if (this.hitParticle != null)
		{
			UnityEngine.Object.Instantiate(this.hitParticle, base.transform.position, Quaternion.identity);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040000F1 RID: 241
	public Vector3 direction;

	// Token: 0x040000F2 RID: 242
	public float time;

	// Token: 0x040000F3 RID: 243
	public int damage = 10;

	// Token: 0x040000F4 RID: 244
	public GameObject trail;

	// Token: 0x040000F5 RID: 245
	public float lifeTime = 10f;

	// Token: 0x040000F6 RID: 246
	public GameObject hitParticle;

	// Token: 0x040000F7 RID: 247
	public float range = 1f;
}
