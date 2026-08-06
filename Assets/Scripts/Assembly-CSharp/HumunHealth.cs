using System;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class HumunHealth : HealthBase
{
	// Token: 0x060000BE RID: 190 RVA: 0x00006A8C File Offset: 0x00004C8C
	public void Start()
	{
		this._animator = base.GetComponent<HumunAnimator>();
		this._gui = (UnityEngine.Object.FindObjectOfType(typeof(OyunBittiGUI)) as OyunBittiGUI);
		this._continue = (UnityEngine.Object.FindObjectOfType(typeof(GUIBonusContinue)) as GUIBonusContinue);
		base.CurrentHealth = this.maxHealth;
		foreach (AnimationClip animationClip in this.hitAnimation)
		{
			base.GetComponent<Animation>()[animationClip.name].layer = 3;
			base.GetComponent<Animation>()[animationClip.name].blendMode = AnimationBlendMode.Additive;
		}
		base.GetComponent<Animation>()[this.deathAnimation.name].layer = 4;
		this._bonus = PlayerPrefs.GetInt("bonus", 0);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00006B60 File Offset: 0x00004D60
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

	// Token: 0x060000C0 RID: 192 RVA: 0x00006BD8 File Offset: 0x00004DD8
	private void Die()
	{
		this._dead = true;
		this._animator.enabled = false;
		base.GetComponent<TalesMoveController>().enabled = false;
		base.GetComponent<Animation>().Play(this.deathAnimation.name);
		base.Invoke((this._bonus-- <= 0) ? "EnableGui" : "EnableContinue", this.deathAnimation.length + 1f);
		Debug.Log("Dead");
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00006C62 File Offset: 0x00004E62
	public void EnableGui()
	{
		this._gui.enabled = true;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00006C70 File Offset: 0x00004E70
	public void EnableContinue()
	{
		this._continue.enabled = true;
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00006C80 File Offset: 0x00004E80
	public override void ReEnable()
	{
		this._dead = false;
		base.CurrentHealth = this.maxHealth;
		this._animator.enabled = true;
		base.GetComponent<TalesMoveController>().enabled = true;
		base.GetComponent<Animation>().Stop(this.deathAnimation.name);
	}

	// Token: 0x04000137 RID: 311
	public AnimationClip[] hitAnimation;

	// Token: 0x04000138 RID: 312
	public AnimationClip deathAnimation;

	// Token: 0x04000139 RID: 313
	private HumunAnimator _animator;

	// Token: 0x0400013A RID: 314
	private OyunBittiGUI _gui;

	// Token: 0x0400013B RID: 315
	private GUIBonusContinue _continue;

	// Token: 0x0400013C RID: 316
	private int _bonus;

	// Token: 0x0400013D RID: 317
	private bool _dead;
}
