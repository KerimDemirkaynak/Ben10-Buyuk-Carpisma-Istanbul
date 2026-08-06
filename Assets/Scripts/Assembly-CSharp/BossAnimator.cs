using System;
using UnityEngine;

// Token: 0x02000008 RID: 8
public class BossAnimator : MonoBehaviour
{
	// Token: 0x06000016 RID: 22 RVA: 0x00002EF0 File Offset: 0x000010F0
	public void Start()
	{
		this._driver = base.GetComponent<BossDriver>();
		BossDriver driver = this._driver;
		driver.onStateChanged = (BossDriver.StateChangedFunc)Delegate.Combine(driver.onStateChanged, new BossDriver.StateChangedFunc(this.StateChanged));
		this._player = GameObject.Find("Player");
		this._playerHealth = this._player.GetComponent<HealthBase>();
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002F54 File Offset: 0x00001154
	public void Update()
	{
		if (!base.GetComponent<Animation>().IsPlaying(this.machineGun.name))
		{
			this.MGKapat();
		}
		switch (this._driver.State)
		{
		case BossDriver.BossState.Walking:
			base.GetComponent<Animation>()[this.walk.name].speed = this.vehicle.LastAppliedVelocity.magnitude * this.runAnimationSpeedFactor;
			base.GetComponent<Animation>().CrossFade((this.vehicle.LastAppliedVelocity.magnitude <= 0.1f) ? this.idle.name : this.walk.name);
			this.MGKapat();
			break;
		case BossDriver.BossState.Flaming:
			base.GetComponent<Animation>().CrossFade(this.flame.name, 1f);
			this.MGKapat();
			break;
		case BossDriver.BossState.MachineGunning:
			base.GetComponent<Animation>().CrossFade(this.machineGun.name);
			break;
		}
	}

	// Token: 0x06000018 RID: 24 RVA: 0x0000306C File Offset: 0x0000126C
	public void StateChanged(BossDriver.BossState state)
	{
		switch (state)
		{
		case BossDriver.BossState.Idle:
		case BossDriver.BossState.Walking:
			//this.flameEmitter.particleEmitter.emit = false;
			break;
		case BossDriver.BossState.Flaming:
			//.flameEmitter.particleEmitter.emit = true;
			break;
		case BossDriver.BossState.MachineGunning:
			//this.flameEmitter.particleEmitter.emit = false; - HATALI
			break;
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x000030D8 File Offset: 0x000012D8
	public void FireSes()
	{
		base.GetComponent<AudioSource>().PlayOneShot(this.fireSes);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x000030EC File Offset: 0x000012EC
	public void MGSes()
	{
		this.muzzle.SetActiveRecursively(true);
		base.GetComponent<AudioSource>().PlayOneShot(this.mgSes);
		this._playerHealth.Hit(this.mgDamage);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00003127 File Offset: 0x00001327
	public void MGKapat()
	{
		this.muzzle.SetActiveRecursively(false);
	}

	// Token: 0x0400003C RID: 60
	private BossDriver _driver;

	// Token: 0x0400003D RID: 61
	public AnimationClip idle;

	// Token: 0x0400003E RID: 62
	public AnimationClip walk;

	// Token: 0x0400003F RID: 63
	public AnimationClip flame;

	// Token: 0x04000040 RID: 64
	public AnimationClip machineGun;

	// Token: 0x04000041 RID: 65
	public float runAnimationSpeedFactor;

	// Token: 0x04000042 RID: 66
	public AutonomousVehicle vehicle;

	// Token: 0x04000043 RID: 67
	public GameObject flameEmitter;

	// Token: 0x04000044 RID: 68
	public AudioClip fireSes;

	// Token: 0x04000045 RID: 69
	public AudioClip mgSes;

	// Token: 0x04000046 RID: 70
	public GameObject muzzle;

	// Token: 0x04000047 RID: 71
	public Transform mgPoint;

	// Token: 0x04000048 RID: 72
	public int mgDamage = 5;

	// Token: 0x04000049 RID: 73
	private HealthBase _playerHealth;

	// Token: 0x0400004A RID: 74
	private GameObject _player;
}
