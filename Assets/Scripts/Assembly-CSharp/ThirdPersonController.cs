using System;
using UnityEngine;

// Token: 0x0200007C RID: 124
public class ThirdPersonController : MonoBehaviour
{
	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000213 RID: 531 RVA: 0x000105A3 File Offset: 0x0000E7A3
	public bool Grounded
	{
		get
		{
			return this.grounded;
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x000105AB File Offset: 0x0000E7AB
	private void Reset()
	{
		this.Setup();
	}

	// Token: 0x06000215 RID: 533 RVA: 0x000105B3 File Offset: 0x0000E7B3
	private void Setup()
	{
		if (this.target == null)
		{
			this.target = base.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x06000216 RID: 534 RVA: 0x000105D4 File Offset: 0x0000E7D4
	private void Start()
	{
		this.Setup();
		if (this.target == null)
		{
			Debug.LogError("No target assigned. Please correct and restart.");
			base.enabled = false;
			return;
		}
		this.target.freezeRotation = true;
		this.walking = false;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00010620 File Offset: 0x0000E820
	private void Update()
	{
		float angle;
		if (Input.GetMouseButton(1) && (!this.requireLock || this.controlLock || Screen.lockCursor))
		{
			if (this.controlLock)
			{
				Screen.lockCursor = true;
			}
			angle = Input.GetAxis("Mouse X") * this.mouseTurnSpeed * Time.deltaTime;
		}
		else
		{
			if (this.controlLock)
			{
				Screen.lockCursor = false;
			}
			angle = Input.GetAxis("Horizontal") * this.turnSpeed * Time.deltaTime;
		}
		this.target.transform.RotateAround(this.target.transform.up, angle);
		if (Input.GetButtonDown("ToggleWalk"))
		{
			this.walking = !this.walking;
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000218 RID: 536 RVA: 0x000106F0 File Offset: 0x0000E8F0
	private float SidestepAxisInput
	{
		get
		{
			if (Input.GetMouseButton(1))
			{
				float axis = Input.GetAxis("Sidestep");
				float axis2 = Input.GetAxis("Horizontal");
				return (Mathf.Abs(axis) <= Mathf.Abs(axis2)) ? axis2 : axis;
			}
			return Input.GetAxis("Sidestep");
		}
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00010744 File Offset: 0x0000E944
	private void FixedUpdate()
	{
		this.grounded = Physics.Raycast(this.target.transform.position + this.target.transform.up * -this.groundedCheckOffset, this.target.transform.up * -1f, 0.5f, this.groundLayers);
		if (this.grounded)
		{
			this.target.drag = 5f;
			if (Input.GetButton("Jump"))
			{
				this.target.AddForce(this.jumpSpeed * this.target.transform.up + this.target.velocity.normalized * 0.7f, ForceMode.VelocityChange);
				if (this.onJump != null)
				{
					this.onJump();
				}
			}
			else
			{
				Vector3 vector = Input.GetAxis("Vertical") * this.target.transform.forward + this.SidestepAxisInput * this.target.transform.right;
				float num = (!this.walking) ? this.speed : (this.speed / this.walkSpeedDownscale);
				if (Input.GetAxis("Vertical") < 0f)
				{
					num /= this.walkSpeedDownscale;
				}
				if (vector.magnitude <= 0.01f)
				{
					this.target.velocity = new Vector3(0f, this.target.velocity.y, 0f);
					return;
				}
				this.target.AddForce(vector.normalized * num, ForceMode.VelocityChange);
			}
		}
		else
		{
			this.target.drag = 0f;
		}
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00010938 File Offset: 0x0000EB38
	private void OnDrawGizmos()
	{
		if (!this.showGizmos || this.target == null)
		{
			return;
		}
		Gizmos.color = ((!this.grounded) ? Color.red : Color.blue);
		Gizmos.DrawLine(this.target.transform.position + this.target.transform.up * -this.groundedCheckOffset, this.target.transform.position + this.target.transform.up * -(this.groundedCheckOffset + 0.5f));
	}

	// Token: 0x0400033A RID: 826
	private const float inputThreshold = 0.01f;

	// Token: 0x0400033B RID: 827
	private const float groundDrag = 5f;

	// Token: 0x0400033C RID: 828
	private const float directionalJumpFactor = 0.7f;

	// Token: 0x0400033D RID: 829
	private const float groundedDistance = 0.5f;

	// Token: 0x0400033E RID: 830
	public Rigidbody target;

	// Token: 0x0400033F RID: 831
	public float speed = 1f;

	// Token: 0x04000340 RID: 832
	public float walkSpeedDownscale = 2f;

	// Token: 0x04000341 RID: 833
	public float turnSpeed = 2f;

	// Token: 0x04000342 RID: 834
	public float mouseTurnSpeed = 0.3f;

	// Token: 0x04000343 RID: 835
	public float jumpSpeed = 1f;

	// Token: 0x04000344 RID: 836
	public LayerMask groundLayers = -1;

	// Token: 0x04000345 RID: 837
	public float groundedCheckOffset = 0.7f;

	// Token: 0x04000346 RID: 838
	public bool showGizmos = true;

	// Token: 0x04000347 RID: 839
	public bool requireLock = true;

	// Token: 0x04000348 RID: 840
	public bool controlLock;

	// Token: 0x04000349 RID: 841
	public JumpDelegate onJump;

	// Token: 0x0400034A RID: 842
	private bool grounded;

	// Token: 0x0400034B RID: 843
	private bool walking;
}
