using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
public class ThirdPersonCamera : MonoBehaviour
{
	// Token: 0x06000206 RID: 518 RVA: 0x0000FBA7 File Offset: 0x0000DDA7
	private void Reset()
	{
		this.Setup();
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000FBB0 File Offset: 0x0000DDB0
	private void Setup()
	{
		if (this.target == null)
		{
			this.target = base.GetComponent<Collider>();
		}
		if (this.camera == null && Camera.main != null)
		{
			this.camera = Camera.main;
		}
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000FC08 File Offset: 0x0000DE08
	private void Start()
	{
		this.Setup();
		if (this.target == null)
		{
			Debug.LogError("No target assigned. Please correct and restart.");
			base.enabled = false;
			return;
		}
		if (this.camera == null)
		{
			Debug.LogError("No camera assigned. Please correct and restart.");
			base.enabled = false;
			return;
		}
		this.lastStationaryPosition = this.target.transform.position;
		this.targetDistance = (this.optimalDistance = (this.camera.transform.position - this.target.transform.position).magnitude);
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x06000209 RID: 521 RVA: 0x0000FCB4 File Offset: 0x0000DEB4
	private float ViewRadius
	{
		get
		{
			float b = this.optimalDistance / Mathf.Sin(90f - this.camera.fieldOfView / 2f) * Mathf.Sin(this.camera.fieldOfView / 2f);
			float a = Mathf.Max(this.target.bounds.extents.x, this.target.bounds.extents.z) * 2f;
			return Mathf.Min(a, b);
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x0600020A RID: 522 RVA: 0x0000FD48 File Offset: 0x0000DF48
	private Vector3 SnappedCameraForward
	{
		get
		{
			Vector2 vector = new Vector2(this.camera.transform.forward.x, this.camera.transform.forward.z);
			Vector2 vector2 = new Vector2(this.target.transform.forward.x, this.target.transform.forward.z);
			vector = vector2.normalized * vector.magnitude;
			return new Vector3(vector.x, this.camera.transform.forward.y, vector.y);
		}
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000FE08 File Offset: 0x0000E008
	private void FixedUpdate()
	{
		this.grounded = Physics.Raycast(this.camera.transform.position + this.target.transform.up * -this.groundedCheckOffset, this.target.transform.up * -1f, 0.5f, this.groundLayers);
		Vector3 direction = this.camera.transform.position - this.target.transform.position;
		RaycastHit raycastHit;
		if (Physics.SphereCast(this.target.transform.position, this.ViewRadius, direction, out raycastHit, this.optimalDistance, this.obstacleLayers))
		{
			this.targetDistance = Mathf.Min((raycastHit.point - this.target.transform.position).magnitude, this.optimalDistance);
		}
		else
		{
			this.targetDistance = this.optimalDistance;
		}
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0000FF1C File Offset: 0x0000E11C
	private void Update()
	{
		this.optimalDistance = Mathf.Clamp(this.optimalDistance + Input.GetAxis("Mouse ScrollWheel") * -this.zoomSpeed * Time.deltaTime, this.minDistance, this.maxDistance);
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000FF60 File Offset: 0x0000E160
	private void LateUpdate()
	{
		if ((Input.GetMouseButton(0) || Input.GetMouseButton(1)) && (!this.requireLock || this.controlLock || Screen.lockCursor))
		{
			if (this.controlLock)
			{
				Screen.lockCursor = true;
			}
			this.FreeUpdate();
			this.lastStationaryPosition = this.target.transform.position;
		}
		else
		{
			if (this.controlLock)
			{
				Screen.lockCursor = false;
			}
			Vector3 vector = this.target.transform.position - this.lastStationaryPosition;
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			if (vector2.magnitude > 0.1f)
			{
				this.FollowUpdate();
			}
		}
		this.DistanceUpdate();
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00010034 File Offset: 0x0000E234
	private void FollowUpdate()
	{
		Vector3 from = this.target.transform.position - this.camera.transform.position;
		from = new Vector3(from.x, 0f, from.z);
		float num = Vector3.Angle(from, this.target.transform.forward);
		if (num < 0.1f)
		{
			this.lastStationaryPosition = this.target.transform.position;
		}
		num *= this.followUpdateSpeed * Time.deltaTime;
		if (Vector3.Angle(from, this.target.transform.right) < Vector3.Angle(from, this.target.transform.right * -1f))
		{
			num *= -1f;
		}
		this.camera.transform.RotateAround(this.target.transform.position, Vector3.up, num);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00010134 File Offset: 0x0000E334
	private void FreeUpdate()
	{
		float angle;
		if (Input.GetMouseButton(1))
		{
			this.FollowUpdate();
		}
		else
		{
			angle = Input.GetAxis("Mouse X") * this.rotationUpdateSpeed * Time.deltaTime;
			this.camera.transform.RotateAround(this.target.transform.position, Vector3.up, angle);
		}
		angle = Input.GetAxis("Mouse Y") * -1f * this.lookUpSpeed * Time.deltaTime;
		bool flag = Vector3.Angle(this.camera.transform.forward, this.target.transform.up * -1f) > Vector3.Angle(this.camera.transform.forward, this.target.transform.up);
		if (this.grounded && flag)
		{
			this.camera.transform.RotateAround(this.camera.transform.position, this.camera.transform.right, angle);
		}
		else
		{
			this.camera.transform.RotateAround(this.target.transform.position, this.camera.transform.right, angle);
			this.camera.transform.LookAt(this.target.transform.position);
			float num = Vector3.Angle(this.target.transform.forward, this.SnappedCameraForward);
			if (num > this.maxForwardAngle)
			{
				this.camera.transform.RotateAround(this.target.transform.position, this.camera.transform.right, (!flag) ? (this.maxForwardAngle - num) : (num - this.maxForwardAngle));
			}
		}
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00010318 File Offset: 0x0000E518
	private void DistanceUpdate()
	{
		Vector3 to = this.target.transform.position + (this.camera.transform.position - this.target.transform.position).normalized * this.targetDistance;
		this.camera.transform.position = Vector3.Lerp(this.camera.transform.position, to, Time.deltaTime * this.distanceUpdateSpeed);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x000103A8 File Offset: 0x0000E5A8
	private void OnDrawGizmosSelected()
	{
		if (!this.showGizmos || this.target == null || this.camera == null)
		{
			return;
		}
		Gizmos.color = Color.green;
		Gizmos.DrawLine(this.target.transform.position, this.target.transform.position + this.target.transform.forward);
		Gizmos.color = ((!this.grounded) ? Color.red : Color.blue);
		Gizmos.DrawLine(this.camera.transform.position + this.target.transform.up * -this.groundedCheckOffset, this.camera.transform.position + this.target.transform.up * -(this.groundedCheckOffset + 0.5f));
		Gizmos.color = Color.green;
		Gizmos.DrawLine(this.camera.transform.position, this.camera.transform.position + this.camera.transform.forward);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(this.camera.transform.position, this.camera.transform.position + this.SnappedCameraForward);
	}

	// Token: 0x04000323 RID: 803
	private const float movementThreshold = 0.1f;

	// Token: 0x04000324 RID: 804
	private const float rotationThreshold = 0.1f;

	// Token: 0x04000325 RID: 805
	private const float groundedDistance = 0.5f;

	// Token: 0x04000326 RID: 806
	public Collider target;

	// Token: 0x04000327 RID: 807
	public new Camera camera;

	// Token: 0x04000328 RID: 808
	public LayerMask obstacleLayers = -1;

	// Token: 0x04000329 RID: 809
	public LayerMask groundLayers = -1;

	// Token: 0x0400032A RID: 810
	public float groundedCheckOffset = 0.7f;

	// Token: 0x0400032B RID: 811
	public float rotationUpdateSpeed = 60f;

	// Token: 0x0400032C RID: 812
	public float lookUpSpeed = 20f;

	// Token: 0x0400032D RID: 813
	public float distanceUpdateSpeed = 10f;

	// Token: 0x0400032E RID: 814
	public float followUpdateSpeed = 10f;

	// Token: 0x0400032F RID: 815
	public float maxForwardAngle = 80f;

	// Token: 0x04000330 RID: 816
	public float minDistance = 0.1f;

	// Token: 0x04000331 RID: 817
	public float maxDistance = 10f;

	// Token: 0x04000332 RID: 818
	public float zoomSpeed = 1f;

	// Token: 0x04000333 RID: 819
	public bool showGizmos = true;

	// Token: 0x04000334 RID: 820
	public bool requireLock = true;

	// Token: 0x04000335 RID: 821
	public bool controlLock = true;

	// Token: 0x04000336 RID: 822
	private Vector3 lastStationaryPosition;

	// Token: 0x04000337 RID: 823
	private float optimalDistance;

	// Token: 0x04000338 RID: 824
	private float targetDistance;

	// Token: 0x04000339 RID: 825
	private bool grounded;
}
