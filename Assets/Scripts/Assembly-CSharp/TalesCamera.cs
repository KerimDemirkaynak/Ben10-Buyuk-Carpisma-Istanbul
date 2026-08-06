using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200006D RID: 109
public class TalesCamera : MonoBehaviour
{
	// Token: 0x060001C6 RID: 454 RVA: 0x0000D020 File Offset: 0x0000B220
	public void Awake()
	{
		Cursor.visible = false;
		this._cameraLayerMask = 1 << LayerMask.NameToLayer("Mob");
		this._cameraLayerMask |= 1 << LayerMask.NameToLayer("Props");
		this._cameraLayerMask |= 1 << LayerMask.NameToLayer("MobProjectiles");
		this._cameraLayerMask |= 1 << LayerMask.NameToLayer("PlayerProjectiles");
		this._cameraLayerMask |= 1 << LayerMask.NameToLayer("Ragdolls");
		this._cameraLayerMask |= 4;
		this._cameraLayerMask = ~this._cameraLayerMask;
		this._initOffsetToPlayer = base.transform.position - this.character.position;
		this._yAngle = this.initialYAngle;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x0000D10C File Offset: 0x0000B30C
	public void Update()
	{
		this._yAngle += Input.GetAxis("Mouse X") * this.sensitivity;
		this._yAngle -= ((!Input.GetKey(KeyCode.JoystickButton4)) ? 0f : (this.joystickSensitivity * Time.deltaTime));
		this._yAngle += ((!Input.GetKey(KeyCode.JoystickButton5)) ? 0f : (this.joystickSensitivity * Time.deltaTime));
		if (this._yAngle > 360f)
		{
			this._yAngle -= 360f;
		}
		else if (this._yAngle < -360f)
		{
			this._yAngle += 360f;
		}
		Quaternion rotation = Quaternion.Euler(0f, this._yAngle, 0f);
		Vector3 vector = rotation * new Vector3(0f, 0f, this._initOffsetToPlayer.magnitude) + this.character.position;
		vector += new Vector3(0f, this._initOffsetToPlayer.y, 0f);
		RaycastHit raycastHit;
		if (Physics.Linecast(this.character.position + new Vector3(0f, this.headOffset, 0f), vector, out raycastHit, this._cameraLayerMask))
		{
			vector = raycastHit.point + new Vector3(0f, this._initOffsetToPlayer.y, 0f) - (raycastHit.point - this.character.position + new Vector3(0f, this.headOffset, 0f)).normalized;
			vector.y = this.character.position.y + this._initOffsetToPlayer.y;
		}
		iTween.MoveUpdate(base.gameObject, new Hashtable
		{
			{
				"position",
				vector
			},
			{
				"time",
				this.cameraMoveTime
			}
		});
		base.transform.LookAt(this.character.position + new Vector3(0f, this.headOffset, 0f));
	}

	// Token: 0x04000287 RID: 647
	private float _yAngle;

	// Token: 0x04000288 RID: 648
	private int _cameraLayerMask;

	// Token: 0x04000289 RID: 649
	private Vector3 _initOffsetToPlayer;

	// Token: 0x0400028A RID: 650
	public float sensitivity = 3f;

	// Token: 0x0400028B RID: 651
	public Transform character;

	// Token: 0x0400028C RID: 652
	public float headOffset = 1f;

	// Token: 0x0400028D RID: 653
	public float cameraMoveTime;

	// Token: 0x0400028E RID: 654
	public float joystickSensitivity = 50f;

	// Token: 0x0400028F RID: 655
	public float initialYAngle;
}
