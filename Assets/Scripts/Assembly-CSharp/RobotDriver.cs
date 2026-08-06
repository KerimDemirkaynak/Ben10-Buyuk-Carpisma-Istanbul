using System;
using UnityEngine;
using UnitySteer;

// Token: 0x02000055 RID: 85
public class RobotDriver : MobDriver
{
	// Token: 0x06000169 RID: 361 RVA: 0x0000A5F4 File Offset: 0x000087F4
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

	// Token: 0x0600016A RID: 362 RVA: 0x0000A678 File Offset: 0x00008878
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
			if (base.GetComponent<Rigidbody>() != null)
			{
				base.GetComponent<Rigidbody>().MoveRotation(Quaternion.LookRotation(forward));
			}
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
						this._lastSearch = -this._lastSearch;
					}
					else
					{
						Debug.Log("Bad path");
						this._sfpath.Path = null;
						this._sfpath.Weight = 0f;
						this._sfpoint.Weight = 5f;
						this._sfpoint.TargetPoint = this._player.transform.position;
						this._lastSearch = 0f;
					}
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

	// Token: 0x0600016B RID: 363 RVA: 0x0000A8FC File Offset: 0x00008AFC
	public void OnCollisionStay(Collision col)
	{
		if (col.gameObject.layer == LayerMask.NameToLayer("Terrain") && base.State == MobState.Airborne)
		{
			base.State = MobState.Walk;
		}
	}

	// Token: 0x04000228 RID: 552
	private readonly Vector3 _stepOffset = new Vector3(0f, 0.2f, 0f);

	// Token: 0x04000229 RID: 553
	private TalesPathArea _area;

	// Token: 0x0400022A RID: 554
	private float _lastSearch;

	// Token: 0x0400022B RID: 555
	private GameObject _player;

	// Token: 0x0400022C RID: 556
	private SteerForPathSimplified _sfpath;

	// Token: 0x0400022D RID: 557
	private SteerForPoint _sfpoint;

	// Token: 0x0400022E RID: 558
	private Transform _transform;

	// Token: 0x0400022F RID: 559
	public float attackRange = 1f;

	// Token: 0x04000230 RID: 560
	public float searchPeriod = 0.5f;
}
