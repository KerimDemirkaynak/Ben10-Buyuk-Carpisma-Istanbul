using System;
using UnityEngine;
using UnitySteer;

// Token: 0x0200000F RID: 15
public class BruteDriver : MobDriver
{
	// Token: 0x06000032 RID: 50 RVA: 0x000039F0 File Offset: 0x00001BF0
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

	// Token: 0x06000033 RID: 51 RVA: 0x00003A74 File Offset: 0x00001C74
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

	// Token: 0x0400006E RID: 110
	private readonly Vector3 _stepOffset = new Vector3(0f, 0.2f, 0f);

	// Token: 0x0400006F RID: 111
	private TalesPathArea _area;

	// Token: 0x04000070 RID: 112
	private float _lastSearch;

	// Token: 0x04000071 RID: 113
	private GameObject _player;

	// Token: 0x04000072 RID: 114
	private SteerForPathSimplified _sfpath;

	// Token: 0x04000073 RID: 115
	private SteerForPoint _sfpoint;

	// Token: 0x04000074 RID: 116
	private Transform _transform;

	// Token: 0x04000075 RID: 117
	public float attackRange = 1f;

	// Token: 0x04000076 RID: 118
	public float searchPeriod = 0.5f;
}
