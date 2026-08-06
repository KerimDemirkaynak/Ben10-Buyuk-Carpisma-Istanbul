using System;
using UnityEngine;

// Token: 0x02000049 RID: 73
internal class RangedAnimator : MonoBehaviour
{
	// Token: 0x0600012A RID: 298 RVA: 0x00008AEE File Offset: 0x00006CEE
	private void Start()
	{
		this._player = GameObject.Find("Player").transform;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00008B08 File Offset: 0x00006D08
	private void Update()
	{
		switch (this.driver.State)
		{
		case MobState.Walk:
			if (this.attack != null)
			{
				base.GetComponent<Animation>().Rewind(this.attack.name);
			}
			base.GetComponent<Animation>()[this.run.name].speed = this.vehicle.LastAppliedVelocity.magnitude * this.runAnimationSpeedFactor;
			base.GetComponent<Animation>().CrossFade(this.run.name);
			break;
		case MobState.Attack:
			if (this.attack != null)
			{
				base.GetComponent<Animation>().CrossFade(this.attack.name);
			}
			break;
		case MobState.Airborne:
			base.GetComponent<Animation>().Stop();
			break;
		}
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00008BF0 File Offset: 0x00006DF0
	public void Shoot(int side)
	{
		if (side != 0)
		{
			if (side == 1)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(this.projectile, this.sagCikis.position, this.sagCikis.rotation) as GameObject;
				if (gameObject != null)
				{
					gameObject.GetComponent<RangedProjectile>().start = this.sagCikis.position;
					gameObject.GetComponent<RangedProjectile>().end = this._player.position;
					gameObject.GetComponent<RangedProjectile>().height = this.projectileHeight;
					Physics.IgnoreCollision(base.GetComponent<Collider>(), gameObject.GetComponent<Collider>());
					if (this.roketCikisSes != null)
					{
						base.GetComponent<AudioSource>().PlayOneShot(this.roketCikisSes);
					}
				}
			}
		}
		else
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(this.projectile, this.solCikis.position, this.solCikis.rotation) as GameObject;
			if (gameObject2 != null)
			{
				gameObject2.GetComponent<RangedProjectile>().start = this.solCikis.position;
				gameObject2.GetComponent<RangedProjectile>().end = this._player.position;
				gameObject2.GetComponent<RangedProjectile>().height = this.projectileHeight;
				Physics.IgnoreCollision(base.GetComponent<Collider>(), gameObject2.GetComponent<Collider>());
				if (this.roketCikisSes != null)
				{
					base.GetComponent<AudioSource>().PlayOneShot(this.roketCikisSes);
				}
			}
		}
	}

	// Token: 0x040001C2 RID: 450
	public GameObject projectile;

	// Token: 0x040001C3 RID: 451
	public AnimationClip run;

	// Token: 0x040001C4 RID: 452
	public AnimationClip attack;

	// Token: 0x040001C5 RID: 453
	public Transform sagCikis;

	// Token: 0x040001C6 RID: 454
	public Transform solCikis;

	// Token: 0x040001C7 RID: 455
	public float projectileHeight = 5f;

	// Token: 0x040001C8 RID: 456
	public float runAnimationSpeedFactor = 1f;

	// Token: 0x040001C9 RID: 457
	public MobDriver driver;

	// Token: 0x040001CA RID: 458
	public AutonomousVehicle vehicle;

	// Token: 0x040001CB RID: 459
	public AudioClip roketCikisSes;

	// Token: 0x040001CC RID: 460
	private Transform _player;
}
