using System;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class EchoHealth : HealthBase
{
	// Token: 0x06000085 RID: 133 RVA: 0x00005658 File Offset: 0x00003858
	public void Start()
	{
		this._continue = (UnityEngine.Object.FindObjectOfType(typeof(GUIBonusContinue)) as GUIBonusContinue);
		this._bonus = PlayerPrefs.GetInt("bonus", 0);
		this._animator = base.GetComponent<EchoAnimator>();
		this._gui = (UnityEngine.Object.FindObjectOfType(typeof(OyunBittiGUI)) as OyunBittiGUI);
		base.CurrentHealth = this.maxHealth;
		foreach (AnimationClip animationClip in this.hitAnimation)
		{
			base.GetComponent<Animation>()[animationClip.name].layer = 3;
		}
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000056F8 File Offset: 0x000038F8
	public override void Hit(int amount)
	{
		if (this._dead)
		{
			return;
		}
		base.CurrentHealth -= amount;
		if (this.hitAnimation != null && this.hitAnimation.Length > 0)
		{
			base.GetComponent<Animation>().CrossFade(this.hitAnimation[UnityEngine.Random.Range(0, this.hitAnimation.Length)].name);
		}
		if (base.CurrentHealth <= 0)
		{
			this.Die();
		}
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00005770 File Offset: 0x00003970
	public override void ReEnable()
	{
		this._dead = false;
		base.CurrentHealth = this.maxHealth;
		this._animator.enabled = true;
		base.GetComponent<TalesMoveController>().enabled = true;
		base.GetComponent<Animation>().Stop(this.deathAnimation.name);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000057C0 File Offset: 0x000039C0
	private void Die()
	{
		this._dead = true;
		this._animator.enabled = false;
		base.GetComponent<TalesMoveController>().enabled = false;
		base.GetComponent<Animation>().Play(this.deathAnimation.name);
		base.Invoke((this._bonus-- <= 0) ? "EnableGui" : "EnableContinue", this.deathAnimation.length + 1f);
		base.GetComponent<TalesFreeMovementMotor>().shouldStop = true;
	}

	// Token: 0x06000089 RID: 137 RVA: 0x0000584C File Offset: 0x00003A4C
	public void EnableGui()
	{
		this._gui.enabled = true;
	}

	// Token: 0x0600008A RID: 138 RVA: 0x0000585A File Offset: 0x00003A5A
	public void EnableContinue()
	{
		this._continue.enabled = true;
	}

	// Token: 0x040000EA RID: 234
	public AnimationClip[] hitAnimation;

	// Token: 0x040000EB RID: 235
	public AnimationClip deathAnimation;

	// Token: 0x040000EC RID: 236
	private EchoAnimator _animator;

	// Token: 0x040000ED RID: 237
	private OyunBittiGUI _gui;

	// Token: 0x040000EE RID: 238
	private GUIBonusContinue _continue;

	// Token: 0x040000EF RID: 239
	private bool _dead;

	// Token: 0x040000F0 RID: 240
	private int _bonus;
}
