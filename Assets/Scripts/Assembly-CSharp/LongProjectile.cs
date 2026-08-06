using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200004D RID: 77
public class LongProjectile : MonoBehaviour
{
	// Token: 0x0600013C RID: 316 RVA: 0x000093C8 File Offset: 0x000075C8
	public void Start()
	{
		iTween.MoveTo(base.gameObject, new Hashtable
		{
			{
				"position",
				base.transform.position + base.transform.forward * this.range
			},
			{
				"time",
				this.sweepTime
			},
			{
				"easetype",
				iTween.EaseType.linear
			}
		});
		UnityEngine.Object.Destroy(base.gameObject, this.sweepTime);
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00009458 File Offset: 0x00007658
	public void Update()
	{
		this._timer += Time.deltaTime;
		if (this._timer < this.interval)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.radius, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (Collider collider in array)
			{
				collider.GetComponent<MobHealth>().Damage(this.damage);
			}
			UnityEngine.Object.Instantiate(this.hitParticle, base.transform.position, Quaternion.identity);
		}
		this._timer = 0f;
	}

	// Token: 0x040001E6 RID: 486
	public int damage;

	// Token: 0x040001E7 RID: 487
	public float sweepTime;

	// Token: 0x040001E8 RID: 488
	public float interval = 0.5f;

	// Token: 0x040001E9 RID: 489
	public float range = 5f;

	// Token: 0x040001EA RID: 490
	public float radius = 2f;

	// Token: 0x040001EB RID: 491
	public GameObject hitParticle;

	// Token: 0x040001EC RID: 492
	private float _timer;
}
