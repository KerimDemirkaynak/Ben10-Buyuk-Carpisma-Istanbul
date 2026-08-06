using System;
using UnityEngine;

// Token: 0x0200007D RID: 125
public class VehicleAnimator : MonoBehaviour
{
	// Token: 0x0600021C RID: 540 RVA: 0x00010A04 File Offset: 0x0000EC04
	private void Start()
	{
		if (this.attack != null)
		{
			base.GetComponent<Animation>()[this.attack.name].layer = 1;
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00010A40 File Offset: 0x0000EC40
	private void Update()
	{
		switch (this.driver.State)
		{
		case MobState.Idle:
			base.GetComponent<Animation>().CrossFade(this.idle.name);
			break;
		case MobState.Walk:
			if (this.attack != null)
			{
				base.GetComponent<Animation>().Rewind(this.attack.name);
			}
			base.GetComponent<Animation>()[this.run.name].speed = base.GetComponent<Rigidbody>().velocity.magnitude * this.runAnimationSpeedFactor;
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

	// Token: 0x0400034C RID: 844
	public float runAnimationSpeedFactor = 1f;

	// Token: 0x0400034D RID: 845
	public AnimationClip run;

	// Token: 0x0400034E RID: 846
	public AnimationClip attack;

	// Token: 0x0400034F RID: 847
	public AnimationClip idle;

	// Token: 0x04000350 RID: 848
	public MobDriver driver;

	// Token: 0x04000351 RID: 849
	public AutonomousVehicle vehicle;
}
