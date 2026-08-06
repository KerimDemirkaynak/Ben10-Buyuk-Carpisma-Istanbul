using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class HumunProjectile : MonoBehaviour
{
	// Token: 0x060000D1 RID: 209 RVA: 0x00006F5A File Offset: 0x0000515A
	public void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.lifeTime);
		this._transform = base.transform;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00006F7C File Offset: 0x0000517C
	public void Update()
	{
		iTween.MoveUpdate(base.gameObject, new Hashtable
		{
			{
				"position",
				this._transform.position + this._transform.forward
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

	// Token: 0x060000D3 RID: 211 RVA: 0x00006FF0 File Offset: 0x000051F0
	public void OnTriggerEnter()
	{
		Collider[] array = Physics.OverlapSphere(this._transform.position, this.range, 1 << LayerMask.NameToLayer("Mob"));
		if (array != null && array.Length > 0)
		{
			foreach (Collider collider in array)
			{
				collider.GetComponent<MobHealth>().Damage(this.damage);
			}
		}
		if (this.explosion)
		{
			UnityEngine.Object.Instantiate(this.explosion, base.transform.position, Quaternion.identity);
		}
		this.DetachEmitters();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0000709C File Offset: 0x0000529C
	private void DetachEmitters()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			//if (child.particleEmitter)
			{
				child.parent = null;
				//child.particleEmitter.emit = false;
				//child.GetComponent<ParticleAnimator>().autodestruct = true;
			}
		}
	}

	// Token: 0x0400014A RID: 330
	public float time = 0.1f;

	// Token: 0x0400014B RID: 331
	public int damage = 10;

	// Token: 0x0400014C RID: 332
	public float lifeTime = 10f;

	// Token: 0x0400014D RID: 333
	public GameObject explosion;

	// Token: 0x0400014E RID: 334
	public float range = 1f;

	// Token: 0x0400014F RID: 335
	private Transform _transform;
}
