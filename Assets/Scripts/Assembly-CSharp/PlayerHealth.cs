using System;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class PlayerHealth : HealthBase
{
	// Token: 0x0600011E RID: 286 RVA: 0x00008828 File Offset: 0x00006A28
	public void Start()
	{
		this._animator = base.GetComponent<CharacterAnimatorBase>();
		this._continue = (UnityEngine.Object.FindObjectOfType(typeof(GUIBonusContinue)) as GUIBonusContinue);
		this._bonus = PlayerPrefs.GetInt("bonus", 0);
		base.CurrentHealth = this.maxHealth;
		this.deathAnimation.wrapMode = WrapMode.ClampForever;

		base.GetComponent<Animation>()[this.deathAnimation.name].layer = 3;
		foreach (AnimationClip animationClip in this.hitAnimation)
		{
			base.GetComponent<Animation>()[animationClip.name].layer = 1;
		}
	}

	// Token: 0x0600011F RID: 287 RVA: 0x000088D8 File Offset: 0x00006AD8
	public override void Hit(int amount)
	{
		if (this._dead)
		{
			return;
		}
		base.CurrentHealth -= amount;
		base.GetComponent<Animation>().CrossFade(this.hitAnimation[UnityEngine.Random.Range(0, this.hitAnimation.Length)].name);
		if (base.CurrentHealth <= 0)
		{
			this.Die();
		}
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00008938 File Offset: 0x00006B38
	private void Die()
	{
		this._dead = true;
		this._animator.enabled = false;
		base.GetComponent<TalesMoveController>().enabled = false;
		base.GetComponent<Animation>().Play(this.deathAnimation.name);
		base.Invoke((this._bonus-- <= 0) ? "EnableGui" : "EnableContinue", this.deathAnimation.length + 1f);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x000089B8 File Offset: 0x00006BB8
	public void EnableGui()
	{
		this.gui.enabled = true;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x000089C6 File Offset: 0x00006BC6
	public void EnableContinue()
	{
		this._continue.enabled = true;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x000089D4 File Offset: 0x00006BD4
	public override void ReEnable()
	{
		this._dead = false;
		base.CurrentHealth = this.maxHealth;
		this._animator.enabled = true;
		base.GetComponent<TalesMoveController>().enabled = true;
		base.GetComponent<Animation>().Stop(this.deathAnimation.name);
	}

	// Token: 0x040001B9 RID: 441
	private CharacterAnimatorBase _animator;

	// Token: 0x040001BA RID: 442
	public AnimationClip deathAnimation;

	// Token: 0x040001BB RID: 443
	public OyunBittiGUI gui;

	// Token: 0x040001BC RID: 444
	public AnimationClip[] hitAnimation;

	// Token: 0x040001BD RID: 445
	private GUIBonusContinue _continue;

	// Token: 0x040001BE RID: 446
	private bool _dead;

	// Token: 0x040001BF RID: 447
	private int _bonus;
}
