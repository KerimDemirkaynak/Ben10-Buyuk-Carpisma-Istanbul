using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class RobotController : MonoBehaviour
{
	// Token: 0x17000018 RID: 24
	// (get) Token: 0x0600015F RID: 351 RVA: 0x0000A34A File Offset: 0x0000854A
	// (set) Token: 0x06000160 RID: 352 RVA: 0x0000A354 File Offset: 0x00008554
	public MobState State
	{
		get
		{
			return this._state;
		}
		private set
		{
			if (this._state == value)
			{
				return;
			}
			this._state = value;
			if (this.onStateChanged != null)
			{
				this.onStateChanged(this._state);
			}
		}
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0000A394 File Offset: 0x00008594
	private void Start()
	{
		this._rigidbody = base.GetComponent<Rigidbody>();
		base.GetComponent<Animation>()[this.run.name].speed = this.hiz;
		this._player = GameObject.Find("Player");
		this._transform = base.transform;
		if (this._player != null)
		{
			this.State = MobState.Walk;
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000A404 File Offset: 0x00008604
	private void FixedUpdate()
	{
		switch (this.State)
		{
		case MobState.Walk:
			if (this._gidisVektoru.magnitude > 0f)
			{
				this._rigidbody.MoveRotation(Quaternion.RotateTowards(this._transform.rotation, Quaternion.LookRotation(this._gidisVektoru), 5f));
				this._rigidbody.MovePosition(this._transform.position + this._gidisVektoru * this.hiz * Time.deltaTime);
				base.GetComponent<Animation>().CrossFade(this.run.name);
			}
			if (Vector3.Distance(this._transform.position, this._player.transform.position) <= this.saldiriMesafesi)
			{
				this.State = MobState.Attack;
			}
			break;
		case MobState.Attack:
			if (Vector3.Distance(this._transform.position, this._player.transform.position) > this.saldiriMesafesi)
			{
				this.State = MobState.Walk;
			}
			this._rigidbody.MoveRotation(Quaternion.RotateTowards(this._transform.rotation, Quaternion.LookRotation(this._gidisVektoru), 5f));
			base.GetComponent<Animation>().Play(this.attack.name);
			break;
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000A574 File Offset: 0x00008774
	public void GoTo(Vector3 point)
	{
		this._gidisVektoru = (point - base.transform.position).normalized;
		this._gidisVektoru.y = 0f;
	}

	// Token: 0x0400021C RID: 540
	public RobotController.OnStateChangedFunc onStateChanged;

	// Token: 0x0400021D RID: 541
	public float hiz = 1f;

	// Token: 0x0400021E RID: 542
	public float saldiriMesafesi = 1f;

	// Token: 0x0400021F RID: 543
	public AnimationClip idle;

	// Token: 0x04000220 RID: 544
	public AnimationClip run;

	// Token: 0x04000221 RID: 545
	public AnimationClip attack;

	// Token: 0x04000222 RID: 546
	private Vector3 _gidisVektoru = Vector3.zero;

	// Token: 0x04000223 RID: 547
	private Rigidbody _rigidbody;

	// Token: 0x04000224 RID: 548
	private TalesNode _target;

	// Token: 0x04000225 RID: 549
	private MobState _state;

	// Token: 0x04000226 RID: 550
	private GameObject _player;

	// Token: 0x04000227 RID: 551
	private Transform _transform;

	// Token: 0x02000054 RID: 84
	// (Invoke) Token: 0x06000165 RID: 357
	public delegate void OnStateChangedFunc(MobState state);
}
