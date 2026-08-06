using System;
using UnityEngine;

// Token: 0x02000074 RID: 116
public class TalesMoveController : MonoBehaviour
{
	// Token: 0x060001E8 RID: 488 RVA: 0x0000E978 File Offset: 0x0000CB78
	public void Awake()
	{
		this._motor = base.GetComponent<TalesMovementMotor>();
		this._motor.movementDirection = Vector2.zero;
		this._motor.facingDirection = Vector2.zero;
		this._mainCameraTransform = Camera.main.transform;
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000E9CC File Offset: 0x0000CBCC
	public void Update()
	{
		this._screenMovementSpace = Quaternion.Euler(0f, this._mainCameraTransform.eulerAngles.y, 0f);
		this._screenMovementForward = this._screenMovementSpace * Vector3.forward;
		this._screenMovementRight = this._screenMovementSpace * Vector3.right;
		this._motor.movementDirection = Input.GetAxis("Horizontal") * this._screenMovementRight + Input.GetAxis("Vertical") * this._screenMovementForward;
		if (this._motor.movementDirection.sqrMagnitude > 1f)
		{
			this._motor.movementDirection.Normalize();
		}
		this._motor.facingDirection = this._motor.movementDirection;
		this._motor.facingDirection.y = 0f;
	}

	// Token: 0x040002D6 RID: 726
	private Transform _mainCameraTransform;

	// Token: 0x040002D7 RID: 727
	private TalesMovementMotor _motor;

	// Token: 0x040002D8 RID: 728
	private Vector3 _screenMovementForward;

	// Token: 0x040002D9 RID: 729
	private Vector3 _screenMovementRight;

	// Token: 0x040002DA RID: 730
	private Quaternion _screenMovementSpace;
}
