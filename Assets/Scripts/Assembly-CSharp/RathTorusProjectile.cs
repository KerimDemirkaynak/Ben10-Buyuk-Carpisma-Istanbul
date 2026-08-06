using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000052 RID: 82
public class RathTorusProjectile : MonoBehaviour
{
	// Token: 0x0600015B RID: 347 RVA: 0x0000A19E File Offset: 0x0000839E
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.lifeTime);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000A1B4 File Offset: 0x000083B4
	public void Update()
	{
		this._timer += Time.deltaTime;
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
		if (this._timer >= this.visualInterval)
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(this.visualPrefab, base.transform.position, base.transform.rotation), 1f);
			this._timer = 0f;
		}
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000A27C File Offset: 0x0000847C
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
		if (this.hitParticle != null)
		{
			UnityEngine.Object.Instantiate(this.hitParticle, base.transform.position, Quaternion.identity);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000213 RID: 531
	public Vector3 direction;

	// Token: 0x04000214 RID: 532
	public float time;

	// Token: 0x04000215 RID: 533
	public int damage = 10;

	// Token: 0x04000216 RID: 534
	public float lifeTime = 10f;

	// Token: 0x04000217 RID: 535
	public GameObject hitParticle;

	// Token: 0x04000218 RID: 536
	public float range = 1f;

	// Token: 0x04000219 RID: 537
	public GameObject visualPrefab;

	// Token: 0x0400021A RID: 538
	public float visualInterval = 0.2f;

	// Token: 0x0400021B RID: 539
	private float _timer;
}
