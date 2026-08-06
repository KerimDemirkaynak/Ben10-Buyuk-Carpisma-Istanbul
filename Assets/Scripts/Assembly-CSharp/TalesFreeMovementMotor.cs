using System;
using UnityEngine;

// Token: 0x02000073 RID: 115
[RequireComponent(typeof(Rigidbody))]
public class TalesFreeMovementMotor : TalesMovementMotor
{
	// Token: 0x060001E5 RID: 485 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
	public void FixedUpdate()
	{
		Vector3 a = (!this.shouldStop) ? (this.movementDirection * this.walkingSpeed * ((!this.slowed) ? 1f : 0.3f)) : (base.GetComponent<Rigidbody>().velocity * 0.8f);
		Vector3 a2 = a - base.GetComponent<Rigidbody>().velocity;
		if (base.GetComponent<Rigidbody>().useGravity)
		{
			a2.y = 0f;
		}
		RaycastHit raycastHit;
		if (!base.GetComponent<Rigidbody>().SweepTest(this.movementDirection, out raycastHit, this.movementDirection.magnitude))
		{
			base.GetComponent<Rigidbody>().AddForce(a2 * this.walkingSnappyness, ForceMode.Acceleration);
		}
		Vector3 vector = this.facingDirection;
		if (vector == Vector3.zero)
		{
			vector = this.movementDirection;
		}
		if (vector == Vector3.zero)
		{
			base.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
		}
		else
		{
			float d = TalesFreeMovementMotor.AngleAroundAxis(base.transform.forward, vector, Vector3.up);
			base.GetComponent<Rigidbody>().angularVelocity = Vector3.up * d * this.turningSmoothing;
		}
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000E924 File Offset: 0x0000CB24
	private static float AngleAroundAxis(Vector3 dirA, Vector3 dirB, Vector3 axis)
	{
		dirA -= Vector3.Project(dirA, axis);
		dirB -= Vector3.Project(dirB, axis);
		float num = Vector3.Angle(dirA, dirB);
		return num * (float)((Vector3.Dot(axis, Vector3.Cross(dirA, dirB)) >= 0f) ? 1 : -1);
	}

	// Token: 0x040002D1 RID: 721
	public float walkingSpeed = 5f;

	// Token: 0x040002D2 RID: 722
	public float walkingSnappyness = 50f;

	// Token: 0x040002D3 RID: 723
	public float turningSmoothing = 0.3f;

	// Token: 0x040002D4 RID: 724
	public bool shouldStop;

	// Token: 0x040002D5 RID: 725
	public bool slowed;
}
