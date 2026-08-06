using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class RathProjectile : MonoBehaviour
{
	// Token: 0x06000157 RID: 343 RVA: 0x00009FCF File Offset: 0x000081CF
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.lifeTime);
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00009FE4 File Offset: 0x000081E4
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
			UnityEngine.Object.Instantiate(this.visualPrefab, base.transform.position, Quaternion.Euler(UnityEngine.Random.Range(0f, 20f), UnityEngine.Random.Range(0f, 15f), UnityEngine.Random.Range(0f, 15f)));
			this._timer = 0f;
		}
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000A0C8 File Offset: 0x000082C8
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

	// Token: 0x0400020A RID: 522
	public Vector3 direction;

	// Token: 0x0400020B RID: 523
	public float time;

	// Token: 0x0400020C RID: 524
	public int damage = 10;

	// Token: 0x0400020D RID: 525
	public float lifeTime = 10f;

	// Token: 0x0400020E RID: 526
	public GameObject hitParticle;

	// Token: 0x0400020F RID: 527
	public float range = 1f;

	// Token: 0x04000210 RID: 528
	public GameObject visualPrefab;

	// Token: 0x04000211 RID: 529
	public float visualInterval = 0.2f;

	// Token: 0x04000212 RID: 530
	private float _timer;
}
