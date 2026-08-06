using System;
using UnityEngine;
using UnitySteer;

// Token: 0x0200004A RID: 74
public class RangedDriver : MobDriver
{
	// Token: 0x0600012E RID: 302 RVA: 0x00008DA8 File Offset: 0x00006FA8
	public void Start()
	{
		this._player = GameObject.Find("Player");
		this._transform = base.transform;
		this._area = (UnityEngine.Object.FindObjectOfType(typeof(TalesPathArea)) as TalesPathArea);
		if (this._area == null)
		{
			Debug.LogError("Can't find any path areas, disabling.");
			base.enabled = false;
		}
		this._sfpath = base.GetComponent<SteerForPathSimplified>();
		this._sfpoint = base.GetComponent<SteerForPoint>();
		base.State = MobState.Walk;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00008E2C File Offset: 0x0000702C
	public void Update()
	{
		if (base.State == MobState.Airborne)
		{
			return;
		}
		if (Vector3.Distance(this._transform.position, this._player.transform.position) <= this.attackRange)
		{
			base.State = MobState.Attack;
			this._sfpath.Path = null;
			this._sfpoint.TargetPoint = this._transform.position;
			Vector3 forward = this._player.transform.position - this._transform.position;
			forward.y = 0f;
			base.GetComponent<Rigidbody>().MoveRotation(Quaternion.LookRotation(forward));
		}
		else
		{
			base.State = MobState.Walk;
			this._lastSearch += Time.deltaTime;
			if (this._lastSearch >= this.searchPeriod * 2f)
			{
				if (Physics.Linecast(this._transform.position + this._stepOffset, this._player.transform.position + this._stepOffset, ~(1 << LayerMask.NameToLayer("Mob") | 1 << LayerMask.NameToLayer("Player"))))
				{
					Vector3Pathway vec3Pathway = this._area.GetVec3Pathway(this._transform.position, this._player.transform.position);
					if (vec3Pathway != null)
					{
						this._sfpath.Path = vec3Pathway;
						this._sfpath.Weight = 5f;
						this._sfpoint.TargetPoint = this._transform.position;
						this._sfpoint.Weight = 0f;
					}
					this._lastSearch = 0f;
				}
				else
				{
					this._sfpath.Path = null;
					this._sfpath.Weight = 0f;
					this._sfpoint.Weight = 5f;
					this._sfpoint.TargetPoint = this._player.transform.position;
					this._lastSearch = 0f;
				}
			}
		}
	}

	// Token: 0x06000130 RID: 304 RVA: 0x0000903C File Offset: 0x0000723C
	public void OnCollisionStay(Collision col)
	{
		if (col.gameObject.layer == LayerMask.NameToLayer("Terrain") && base.State == MobState.Airborne)
		{
			base.State = MobState.Walk;
		}
	}

	// Token: 0x040001CD RID: 461
	public float searchPeriod = 0.5f;

	// Token: 0x040001CE RID: 462
	public float attackRange = 1f;

	// Token: 0x040001CF RID: 463
	private Transform _transform;

	// Token: 0x040001D0 RID: 464
	private GameObject _player;

	// Token: 0x040001D1 RID: 465
	private TalesPathArea _area;

	// Token: 0x040001D2 RID: 466
	private float _lastSearch;

	// Token: 0x040001D3 RID: 467
	private readonly Vector3 _stepOffset = new Vector3(0f, 0.2f, 0f);

	// Token: 0x040001D4 RID: 468
	private SteerForPathSimplified _sfpath;

	// Token: 0x040001D5 RID: 469
	private SteerForPoint _sfpoint;
}
