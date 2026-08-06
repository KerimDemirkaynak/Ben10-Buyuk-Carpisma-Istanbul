using System;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class DemobotDriver : MobDriver
{
	// Token: 0x06000050 RID: 80 RVA: 0x000042F5 File Offset: 0x000024F5
	public void Start()
	{
		this._player = GameObject.Find("Player");
		this._transform = base.transform;
		this._sfpoint = base.GetComponent<SteerForPoint>();
		base.State = MobState.Idle;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00004328 File Offset: 0x00002528
	public void Update()
	{
		if (base.State == MobState.Airborne)
		{
			return;
		}
		if (Vector3.Distance(this._transform.position, this._player.transform.position) <= this.attackRange)
		{
			this.Explode();
		}
		else
		{
			this._lastSearch += Time.deltaTime;
			if (Vector3.Distance(this._transform.position, this._player.transform.position) < this.searchRange && this._lastSearch >= this.searchPeriod * 2f)
			{
				if (Physics.Linecast(this._transform.position + this._stepOffset, this._player.transform.position + this._stepOffset, ~(1 << LayerMask.NameToLayer("Mob") | 1 << LayerMask.NameToLayer("Player"))))
				{
					base.State = MobState.Idle;
					this._lastSearch = 0f;
				}
				else
				{
					base.State = MobState.Walk;
					this._sfpoint.TargetPoint = this._player.transform.position;
					this._lastSearch = 0f;
				}
			}
		}
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0000446C File Offset: 0x0000266C
	private void Explode()
	{
		UnityEngine.Object.Instantiate(this.explosion, base.transform.position, base.transform.rotation);
		Collider[] array = Physics.OverlapSphere(this._transform.position, this.explosionRadius, 1 << LayerMask.NameToLayer("Player"));
		if (array != null)
		{
			this._player.GetComponent<HealthBase>().Hit(this.damage);
		}
		Camera.main.GetComponent<AudioSource>().PlayOneShot(this.explosionSound);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00004500 File Offset: 0x00002700
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, this.searchRange);
	}

	// Token: 0x0400009B RID: 155
	public float searchPeriod = 0.5f;

	// Token: 0x0400009C RID: 156
	public float attackRange = 0.5f;

	// Token: 0x0400009D RID: 157
	public GameObject explosion;

	// Token: 0x0400009E RID: 158
	public float explosionRadius = 3f;

	// Token: 0x0400009F RID: 159
	public int damage = 10;

	// Token: 0x040000A0 RID: 160
	public float searchRange = 10f;

	// Token: 0x040000A1 RID: 161
	public AudioClip explosionSound;

	// Token: 0x040000A2 RID: 162
	private Transform _transform;

	// Token: 0x040000A3 RID: 163
	private GameObject _player;

	// Token: 0x040000A4 RID: 164
	private SteerForPoint _sfpoint;

	// Token: 0x040000A5 RID: 165
	private float _lastSearch;

	// Token: 0x040000A6 RID: 166
	private readonly Vector3 _stepOffset = new Vector3(0f, 0.2f, 0f);
}
