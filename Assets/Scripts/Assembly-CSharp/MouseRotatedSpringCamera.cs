using System;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class MouseRotatedSpringCamera : MonoBehaviour
{
	// Token: 0x060000FB RID: 251 RVA: 0x000077F8 File Offset: 0x000059F8
	private void Start()
	{
		Cursor.visible = false;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00007800 File Offset: 0x00005A00
	private void Update()
	{
		if (this.target == null)
		{
			return;
		}
		this._yAngle += Input.GetAxis("Mouse X") * this.sensitivity;
		Quaternion rotation = Quaternion.Euler(0f, this._yAngle, 0f);
		Vector3 a = rotation * new Vector3(0f, 0f, -this.distance) + this.target.position;
		this._shouldBePosition = a + new Vector3(0f, this.height, 0f);
		RaycastHit raycastHit;
		if (Physics.Linecast(this.target.position + new Vector3(0f, this.headOffset, 0f), this._shouldBePosition, out raycastHit))
		{
			this._shouldBePosition = raycastHit.point + new Vector3(0f, this.height, 0f) - (raycastHit.point - this.target.position + new Vector3(0f, this.headOffset, 0f)).normalized;
			this._shouldBePosition.y = this.target.position.y + this.height;
		}
		Vector3 zero = Vector3.zero;
		base.transform.position = Vector3.SmoothDamp(base.transform.position, this._shouldBePosition, ref zero, this.smoothTime * 2f);
		this._shouldBeRotation = Quaternion.LookRotation(this.target.position - base.transform.position);
		float num = 0f;
		float y = Mathf.SmoothDampAngle(base.transform.eulerAngles.y, this._shouldBeRotation.eulerAngles.y, ref num, this.smoothTime);
		float x = Mathf.SmoothDampAngle(base.transform.eulerAngles.x, this._shouldBeRotation.eulerAngles.x, ref num, this.smoothTime);
		base.transform.rotation = Quaternion.Euler(x, y, base.transform.rotation.eulerAngles.z);
	}

	// Token: 0x04000171 RID: 369
	public Transform target;

	// Token: 0x04000172 RID: 370
	public float distance = 10f;

	// Token: 0x04000173 RID: 371
	public float height = 5f;

	// Token: 0x04000174 RID: 372
	public float sensitivity = 5f;

	// Token: 0x04000175 RID: 373
	public float headOffset = 2f;

	// Token: 0x04000176 RID: 374
	public float smoothTime = 0.05f;

	// Token: 0x04000177 RID: 375
	private float _yAngle;

	// Token: 0x04000178 RID: 376
	private Vector3 _shouldBePosition = Vector3.zero;

	// Token: 0x04000179 RID: 377
	private Quaternion _shouldBeRotation = Quaternion.identity;
}
