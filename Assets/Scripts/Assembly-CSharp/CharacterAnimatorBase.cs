using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200001C RID: 28
public abstract class CharacterAnimatorBase : MonoBehaviour
{
	// Token: 0x0600005E RID: 94 RVA: 0x0000466C File Offset: 0x0000286C
	public void Start()
	{
		this._body = base.GetComponent<Rigidbody>();
		this._motor = base.GetComponent<TalesFreeMovementMotor>();
		base.GetComponent<Animation>()[this.comboWide.name].layer = 2;
		base.GetComponent<Animation>()[this.comboLong.name].layer = 2;
		base.GetComponent<Animation>()[this.comboFront.name].layer = 2;
		this.ResetComboArray();
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000046EC File Offset: 0x000028EC
	public void Update()
	{
		if (base.GetComponent<Animation>().IsPlaying(this.comboFront.name) || base.GetComponent<Animation>().IsPlaying(this.comboLong.name) || base.GetComponent<Animation>().IsPlaying(this.comboWide.name))
		{
			this._motor.slowed = true;
			return;
		}
		this._motor.slowed = (base.GetComponent<Animation>().IsPlaying(this.punch.name) || base.GetComponent<Animation>().IsPlaying(this.kick.name) || base.GetComponent<Animation>().IsPlaying(this.ranged.name));
		if (Input.GetKeyUp(KeyCode.Mouse0) || Input.GetKeyUp(KeyCode.JoystickButton3))
		{
			this._desiredAttack = AttackType.Punch;
		}
		else if (Input.GetKeyUp(KeyCode.Mouse1) || Input.GetKeyUp(KeyCode.JoystickButton2))
		{
			this._desiredAttack = AttackType.Kick;
		}
		else if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.JoystickButton1))
		{
			this._desiredAttack = AttackType.Ranged;
		}
		if (this._desiredAttack != AttackType.None)
		{
			if (!base.GetComponent<Animation>().IsPlaying(this.punch.name) && !base.GetComponent<Animation>().IsPlaying(this.kick.name) && !base.GetComponent<Animation>().IsPlaying(this.ranged.name))
			{
				this.PlayAttackType(this._desiredAttack);
			}
		}
		else if (!base.GetComponent<Animation>().IsPlaying(this.punch.name) && !base.GetComponent<Animation>().IsPlaying(this.kick.name) && !base.GetComponent<Animation>().IsPlaying(this.ranged.name))
		{
			base.GetComponent<Animation>()[this.walk.name].speed = this._body.velocity.magnitude * this.runAnimationSpeed;
			base.GetComponent<Animation>().CrossFade((this._body.velocity.magnitude > 0.2f) ? this.walk.name : this.idle.name);
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00004960 File Offset: 0x00002B60
	private void ResetComboArray()
	{
		for (int i = 0; i < this._comboArray.Length; i++)
		{
			this._comboArray[i] = AttackType.None;
		}
		this._comboIdx = 0;
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00004998 File Offset: 0x00002B98
	private bool AddComboAttack(AttackType type)
	{
		this._comboArray[this._comboIdx++] = type;
		bool result = false;
		if (this._comboIdx >= this._comboArray.Length)
		{
			IEnumerable<AttackType> comboArray = this._comboArray;
			AttackType[] array = new AttackType[3];
			array[1] = AttackType.Kick;
			if (comboArray.SequenceEqual(array))
			{
				base.GetComponent<Animation>().CrossFade(this.comboFront.name);
				result = true;
			}
			else if (this._comboArray.SequenceEqual(new AttackType[]
			{
				AttackType.Kick,
				AttackType.Punch,
				AttackType.Kick
			}))
			{
				base.GetComponent<Animation>().CrossFade(this.comboLong.name);
				result = true;
			}
			else if (this._comboArray.SequenceEqual(new AttackType[]
			{
				AttackType.Punch,
				AttackType.Ranged,
				AttackType.Ranged
			}))
			{
				base.GetComponent<Animation>().CrossFade(this.comboWide.name);
				result = true;
			}
			this.ReturnToIdle();
		}
		return result;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00004A84 File Offset: 0x00002C84
	public void DidAttackStep(AttackType sender)
	{
		if (this.AddComboAttack(sender))
		{
			return;
		}
		if (this._desiredAttack == AttackType.None)
		{
			this.ReturnToIdle();
			return;
		}
		switch (sender)
		{
		case AttackType.Punch:
			if (this._desiredAttack != AttackType.Punch)
			{
				this.PlayAttackType(this._desiredAttack);
			}
			break;
		case AttackType.Kick:
			if (this._desiredAttack != AttackType.Kick)
			{
				this.PlayAttackType(this._desiredAttack);
			}
			break;
		case AttackType.Ranged:
			if (this._desiredAttack != AttackType.Ranged)
			{
				this.PlayAttackType(this._desiredAttack);
			}
			break;
		}
		this._desiredAttack = AttackType.None;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00004B38 File Offset: 0x00002D38
	private void PlayAttackType(AttackType type)
	{
		switch (type)
		{
		case AttackType.Punch:
			base.GetComponent<Animation>().CrossFade(this.punch.name, 0.1f);
			break;
		case AttackType.Kick:
			base.GetComponent<Animation>().CrossFade(this.kick.name, 0.1f);
			break;
		case AttackType.Ranged:
			base.GetComponent<Animation>().CrossFade(this.ranged.name, 0.1f);
			break;
		}
		this._desiredAttack = AttackType.None;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00004BC8 File Offset: 0x00002DC8
	private void ReturnToIdle()
	{
		base.GetComponent<Animation>().CrossFade((this._body.velocity.magnitude > 0.2f) ? this.walk.name : this.idle.name, 0.2f);
		this.ResetComboArray();
	}

	// Token: 0x040000B0 RID: 176
	public AnimationClip idle;

	// Token: 0x040000B1 RID: 177
	public AnimationClip walk;

	// Token: 0x040000B2 RID: 178
	public AnimationClip punch;

	// Token: 0x040000B3 RID: 179
	public AnimationClip kick;

	// Token: 0x040000B4 RID: 180
	public AnimationClip ranged;

	// Token: 0x040000B5 RID: 181
	public AnimationClip comboWide;

	// Token: 0x040000B6 RID: 182
	public AnimationClip comboFront;

	// Token: 0x040000B7 RID: 183
	public AnimationClip comboLong;

	// Token: 0x040000B8 RID: 184
	public GameObject hitParticle;

	// Token: 0x040000B9 RID: 185
	public float runAnimationSpeed = 0.1f;

	// Token: 0x040000BA RID: 186
	public Transform leftHand;

	// Token: 0x040000BB RID: 187
	public Transform rightHand;

	// Token: 0x040000BC RID: 188
	public float punchRadius = 0.5f;

	// Token: 0x040000BD RID: 189
	public int punchDamage = 5;

	// Token: 0x040000BE RID: 190
	public Transform leftToe;

	// Token: 0x040000BF RID: 191
	public Transform rightToe;

	// Token: 0x040000C0 RID: 192
	public float kickRadius = 0.5f;

	// Token: 0x040000C1 RID: 193
	public int kickDamage = 10;

	// Token: 0x040000C2 RID: 194
	public GameObject projectilePrefab;

	// Token: 0x040000C3 RID: 195
	public AudioClip[] punchSounds;

	// Token: 0x040000C4 RID: 196
	private Rigidbody _body;

	// Token: 0x040000C5 RID: 197
	private AttackType _desiredAttack = AttackType.None;

	// Token: 0x040000C6 RID: 198
	private readonly AttackType[] _comboArray = new AttackType[3];

	// Token: 0x040000C7 RID: 199
	private int _comboIdx;

	// Token: 0x040000C8 RID: 200
	private TalesFreeMovementMotor _motor;
}
