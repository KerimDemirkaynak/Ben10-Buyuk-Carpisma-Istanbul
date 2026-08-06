using System;
using UnityEngine;

// Token: 0x02000077 RID: 119
public class TalesRigidbodyThirdPersonController : MonoBehaviour
{
	// Token: 0x060001F4 RID: 500 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
	private void Awake()
	{
		this._moveDirection = base.transform.TransformDirection(Vector3.forward);
		this._rigidbody = base.GetComponent<Rigidbody>();
		this._animation = base.GetComponent<Animation>();
		if (!this._animation)
		{
			Debug.Log("The character you would like to control doesn't have animations. Moving her might look weird.");
		}
		if (!this.idleAnimation)
		{
			this._animation = null;
			Debug.Log("No idle animation found. Turning off animations.");
		}
		if (!this.walkAnimation)
		{
			this._animation = null;
			Debug.Log("No walk animation found. Turning off animations.");
		}
		if (!this.runAnimation)
		{
			this._animation = null;
			Debug.Log("No run animation found. Turning off animations.");
		}
	}

    // Token: 0x060001F5 RID: 501 RVA: 0x0000EDAC File Offset: 0x0000CFAC
    private void UpdateSmoothedMovementDirection()
    {
        // 90 derece kuş bakışı (Top-Down) için kamera yönü yerine, 
        // doğrudan dünyanın sabit ileri ve sağ eksenlerini kullanıyoruz.
        Vector3 a = Vector3.forward;
        Vector3 a2 = Vector3.right;

        float axisRaw = Input.GetAxisRaw("Vertical");
        float axisRaw2 = Input.GetAxisRaw("Horizontal");
        Vector3 vector = axisRaw2 * a2 + axisRaw * a;

        // İSTEDİĞİN DEBUG KONTROLÜ: Karakter hareket vektörü üretiyor mu?
        if (Input.anyKey)
        {
            Debug.Log("Girdi Vektörü: " + vector + " | Anlık Hız: " + this._moveSpeed + " | Durum: " + this._characterState);
        }

        if (vector != Vector3.zero)
        {
            if ((double)this._moveSpeed < (double)this.walkSpeed * 0.9)
            {
                this._moveDirection = vector.normalized;
            }
            else
            {
                this._moveDirection = Vector3.RotateTowards(this._moveDirection, vector, this.rotateSpeed * 0.017453292f * Time.deltaTime, 1000f);
                this._moveDirection = this._moveDirection.normalized;
            }
        }
        float t = this.speedSmoothing * Time.deltaTime;
        float num = Mathf.Min(vector.magnitude, 1f);
        this._characterState = TalesRigidbodyThirdPersonController.CharacterState.Idle;
        if (Input.GetKey(KeyCode.LeftShift) | Input.GetKey(KeyCode.RightShift))
        {
            num *= this.runSpeed;
            this._characterState = TalesRigidbodyThirdPersonController.CharacterState.Running;
        }
        else if (Time.time - this.trotAfterSeconds > this._walkTimeStart)
        {
            num *= this.trotSpeed;
            this._characterState = TalesRigidbodyThirdPersonController.CharacterState.Trotting;
        }
        else
        {
            num *= this.walkSpeed;
            this._characterState = TalesRigidbodyThirdPersonController.CharacterState.Walking;
        }
        this._moveSpeed = Mathf.Lerp(this._moveSpeed, num, t);
        if ((double)this._moveSpeed < (double)this.walkSpeed * 0.3)
        {
            this._walkTimeStart = Time.time;
        }
    }

    // Token: 0x060001F6 RID: 502 RVA: 0x0000EF80 File Offset: 0x0000D180
    private void LateUpdate()
	{
		if (!this.isControllable)
		{
			Input.ResetInputAxes();
		}
		this.UpdateSmoothedMovementDirection();
		Vector3 vector = this._moveDirection * this._moveSpeed;
		vector *= Time.deltaTime;
		if (this.isMoveable)
		{
			this._rigidbody.MovePosition(base.transform.position + vector);
		}
		if (this._animation)
		{
			if (this._moveSpeed < 0.1f)
			{
				this._animation.CrossFade(this.idleAnimation.name);
			}
			else
			{
				switch (this._characterState)
				{
				case TalesRigidbodyThirdPersonController.CharacterState.Walking:
					this._animation[this.walkAnimation.name].speed = Mathf.Clamp(this._moveSpeed, 0f, this.walkMaxAnimationSpeed);
					this._animation.CrossFade(this.walkAnimation.name);
					break;
				case TalesRigidbodyThirdPersonController.CharacterState.Trotting:
					this._animation[this.walkAnimation.name].speed = Mathf.Clamp(this._moveSpeed, 0f, this.trotMaxAnimationSpeed);
					this._animation.CrossFade(this.walkAnimation.name);
					break;
				case TalesRigidbodyThirdPersonController.CharacterState.Running:
					this._animation[this.runAnimation.name].speed = Mathf.Clamp(this._moveSpeed, 0f, this.runMaxAnimationSpeed);
					this._animation.CrossFade(this.runAnimation.name);
					break;
				}
			}
		}
		base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, Quaternion.LookRotation(this._moveDirection), 7f);
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000F154 File Offset: 0x0000D354
	private void MyReset()
	{
		base.gameObject.tag = "Player";
		this._characterState = TalesRigidbodyThirdPersonController.CharacterState.Idle;
		this._moveDirection = base.transform.forward;
		this._moveSpeed = 0f;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000F194 File Offset: 0x0000D394
	private void OnEnable()
	{
		this.MyReset();
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000F194 File Offset: 0x0000D394
	private void OnDisable()
	{
		this.MyReset();
	}

	// Token: 0x040002DE RID: 734
	public AnimationClip idleAnimation;

	// Token: 0x040002DF RID: 735
	public AnimationClip walkAnimation;

	// Token: 0x040002E0 RID: 736
	public AnimationClip runAnimation;

	// Token: 0x040002E1 RID: 737
	public bool isControllable = true;

	// Token: 0x040002E2 RID: 738
	public bool isMoveable = true;

	// Token: 0x040002E3 RID: 739
	public float walkMaxAnimationSpeed = 0.75f;

	// Token: 0x040002E4 RID: 740
	public float trotMaxAnimationSpeed = 1f;

	// Token: 0x040002E5 RID: 741
	public float runMaxAnimationSpeed = 1f;

	// Token: 0x040002E6 RID: 742
	public float walkSpeed = 2f;

	// Token: 0x040002E7 RID: 743
	public float trotSpeed = 4f;

	// Token: 0x040002E8 RID: 744
	public float runSpeed = 6f;

	// Token: 0x040002E9 RID: 745
	public float speedSmoothing = 10f;

	// Token: 0x040002EA RID: 746
	public float rotateSpeed = 500f;

	// Token: 0x040002EB RID: 747
	public float trotAfterSeconds = 3f;

	// Token: 0x040002EC RID: 748
	private Animation _animation;

	// Token: 0x040002ED RID: 749
	private TalesRigidbodyThirdPersonController.CharacterState _characterState;

	// Token: 0x040002EE RID: 750
	private Rigidbody _rigidbody;

	// Token: 0x040002EF RID: 751
	private Vector3 _moveDirection = Vector3.zero;

	// Token: 0x040002F0 RID: 752
	private float _moveSpeed;

	// Token: 0x040002F1 RID: 753
	private float _walkTimeStart;

	// Token: 0x02000078 RID: 120
	private enum CharacterState
	{
		// Token: 0x040002F3 RID: 755
		Idle,
		// Token: 0x040002F4 RID: 756
		Walking,
		// Token: 0x040002F5 RID: 757
		Trotting,
		// Token: 0x040002F6 RID: 758
		Running
	}
}
