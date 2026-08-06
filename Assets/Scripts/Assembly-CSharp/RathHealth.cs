using System;
using UnityEngine;

// Token: 0x0200004F RID: 79
public class RathHealth : HealthBase
{
	// Token: 0x0600014D RID: 333 RVA: 0x00009BE8 File Offset: 0x00007DE8
	public void Start()
	{
		this._animator = base.GetComponent<RathAnimator>();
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

	// Token: 0x0600014E RID: 334 RVA: 0x00009CBC File Offset: 0x00007EBC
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

	// Token: 0x0600014F RID: 335 RVA: 0x00009D34 File Offset: 0x00007F34
	private void Die()
	{
		this._dead = true;
		this._animator.enabled = false;
		base.GetComponent<TalesMoveController>().enabled = false;
		base.GetComponent<Animation>().Play(this.deathAnimation.name);
		base.Invoke((this._bonus-- <= 0) ? "EnableGui" : "EnableContinue", this.deathAnimation.length + 1f);
		Debug.Log("Dead");
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00009DBE File Offset: 0x00007FBE
	public void EnableGui()
	{
		this._gui.enabled = true;
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00009DCC File Offset: 0x00007FCC
	public void EnableContinue()
	{
		this._continue.enabled = true;
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00009DDC File Offset: 0x00007FDC
	public override void ReEnable()
	{
		this._dead = false;
		base.CurrentHealth = this.maxHealth;
		this._animator.enabled = true;
		base.GetComponent<TalesMoveController>().enabled = true;
		base.GetComponent<Animation>().Stop(this.deathAnimation.name);
	}

	// Token: 0x040001FD RID: 509
	public AnimationClip[] hitAnimation;

	// Token: 0x040001FE RID: 510
	public AnimationClip deathAnimation;

	// Token: 0x040001FF RID: 511
	private RathAnimator _animator;

	// Token: 0x04000200 RID: 512
	private OyunBittiGUI _gui;

	// Token: 0x04000201 RID: 513
	private GUIBonusContinue _continue;

	// Token: 0x04000202 RID: 514
	private int _bonus;

	// Token: 0x04000203 RID: 515
	private bool _dead;
}
