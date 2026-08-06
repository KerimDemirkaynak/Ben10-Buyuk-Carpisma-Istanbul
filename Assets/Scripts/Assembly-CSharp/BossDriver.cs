using System;
using UnityEngine;
using UnitySteer;

// Token: 0x02000009 RID: 9
public class BossDriver : MonoBehaviour
{
	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600001D RID: 29 RVA: 0x00003186 File Offset: 0x00001386
	// (set) Token: 0x0600001E RID: 30 RVA: 0x0000318E File Offset: 0x0000138E
	public BossDriver.BossState State
	{
		get
		{
			return this._state;
		}
		set
		{
			if (value == this._state)
			{
				return;
			}
			this._state = value;
			if (this.onStateChanged != null)
			{
				this.onStateChanged(value);
			}
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x000031BC File Offset: 0x000013BC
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
		this._sfTarget = base.GetComponent<SteerForTarget>();
		this.State = BossDriver.BossState.Idle;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00003240 File Offset: 0x00001440
	public void Update()
	{
		if (this.State == BossDriver.BossState.Dead)
		{
			return;
		}
		switch (this.State)
		{
		case BossDriver.BossState.Idle:
			this.State = BossDriver.BossState.Walking;
			break;
		case BossDriver.BossState.Walking:
			this._lastSearch += Time.deltaTime;
			if (Physics.Linecast(this._transform.position + this._stepOffset, this._player.transform.position + this._stepOffset, ~(1 << LayerMask.NameToLayer("Mob") | 1 << LayerMask.NameToLayer("Player"))))
			{
				if (this._lastSearch >= this.searchPeriod * 2f)
				{
					Vector3Pathway vec3Pathway = this._area.GetVec3Pathway(this._transform.position, this._player.transform.position);
					if (vec3Pathway != null)
					{
						this._sfpath.Path = vec3Pathway;
						this._sfpath.Weight = 5f;
						this._sfTarget.Target = this._transform;
						this._sfTarget.Weight = 0f;
					}
					else
					{
						Debug.Log("Bad path");
					}
					this._lastSearch = 0f;
				}
			}
			else if (Vector3.Distance(this._transform.position, this._player.transform.position) <= this.closeAttackRange)
			{
				this.State = BossDriver.BossState.Flaming;
				this._sfpath.Weight = 0f;
				this._sfTarget.Weight = 0f;
			}
			else if (Vector3.Distance(this._transform.position, this._player.transform.position) <= this.rangedAttackRange)
			{
				this.State = BossDriver.BossState.MachineGunning;
				this._sfpath.Weight = 0f;
				this._sfTarget.Weight = 0f;
			}
			else
			{
				this._sfpath.Path = null;
				this._sfpath.Weight = 0f;
				this._sfTarget.Weight = 5f;
				this._sfTarget.Target = this._player.transform;
				this._lastSearch = 0f;
			}
			break;
		case BossDriver.BossState.Flaming:
		case BossDriver.BossState.MachineGunning:
			if (Physics.Linecast(this._transform.position + this._stepOffset, this._player.transform.position + this._stepOffset, ~(1 << LayerMask.NameToLayer("Mob") | 1 << LayerMask.NameToLayer("Player"))))
			{
				this.State = BossDriver.BossState.Walking;
			}
			else if (Vector3.Distance(this._transform.position, this._player.transform.position) > this.rangedAttackRange)
			{
				this.State = BossDriver.BossState.Walking;
			}
			else if (Vector3.Distance(this._transform.position, this._player.transform.position) < this.closeAttackRange)
			{
				this.State = BossDriver.BossState.Flaming;
				Vector3 forward = this._player.transform.position - this._transform.position;
				forward.y = 0f;
				base.transform.rotation = Quaternion.LookRotation(forward);
			}
			else if (Vector3.Distance(this._transform.position, this._player.transform.position) < this.rangedAttackRange)
			{
				this.State = BossDriver.BossState.MachineGunning;
				Vector3 forward2 = this._player.transform.position - this._transform.position;
				forward2.y = 0f;
				base.transform.rotation = Quaternion.LookRotation(forward2);
			}
			break;
		}
	}

	// Token: 0x0400004B RID: 75
	public BossDriver.StateChangedFunc onStateChanged;

	// Token: 0x0400004C RID: 76
	public float searchPeriod = 0.5f;

	// Token: 0x0400004D RID: 77
	public float closeAttackRange = 1f;

	// Token: 0x0400004E RID: 78
	public float rangedAttackRange = 5f;

	// Token: 0x0400004F RID: 79
	private Transform _transform;

	// Token: 0x04000050 RID: 80
	private GameObject _player;

	// Token: 0x04000051 RID: 81
	private TalesPathArea _area;

	// Token: 0x04000052 RID: 82
	private float _lastSearch;

	// Token: 0x04000053 RID: 83
	private readonly Vector3 _stepOffset = new Vector3(0f, 0.2f, 0f);

	// Token: 0x04000054 RID: 84
	private SteerForPathSimplified _sfpath;

	// Token: 0x04000055 RID: 85
	private SteerForTarget _sfTarget;

	// Token: 0x04000056 RID: 86
	private BossDriver.BossState _state;

	// Token: 0x0200000A RID: 10
	public enum BossState
	{
		// Token: 0x04000058 RID: 88
		Idle,
		// Token: 0x04000059 RID: 89
		Walking,
		// Token: 0x0400005A RID: 90
		Flaming,
		// Token: 0x0400005B RID: 91
		MachineGunning,
		// Token: 0x0400005C RID: 92
		Dead
	}

	// Token: 0x0200000B RID: 11
	// (Invoke) Token: 0x06000022 RID: 34
	public delegate void StateChangedFunc(BossDriver.BossState state);
}
