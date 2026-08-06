using System;
using UnityEngine;

// Token: 0x02000079 RID: 121
[RequireComponent(typeof(CharacterController))]
public class TalesThirdPersonController : MonoBehaviour
{
	// Token: 0x060001FB RID: 507 RVA: 0x0000F280 File Offset: 0x0000D480
	private void Awake()
	{
		this._moveDirection = base.transform.TransformDirection(Vector3.forward);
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
		if (!this.jumpPoseAnimation && this.canJump)
		{
			this._animation = null;
			Debug.Log("No jump animation found and the character has canJump enabled. Turning off animations.");
		}
	}

    // Token: 0x060001FC RID: 508 RVA: 0x0000F358 File Offset: 0x0000D558
    private void UpdateSmoothedMovementDirection()
    {
        bool flag = this.IsGrounded();

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        // Asıl sihir burada: Hareket her zaman kameranın baktığı yöne göre kilitleniyor
        if (Camera.main != null)
        {
            forward = Camera.main.transform.forward;
            right = Camera.main.transform.right;
        }

        // Y eksenini sıfırlıyoruz ki kamera hafif aşağı bakarken karakter yerin dibine girmeye çalışmasın
        forward.y = 0f;
        right.y = 0f;

        // Vektörleri normalleştiriyoruz (çapraz hareketlerde karakterin aniden hızlanmasını engeller)
        forward.Normalize();
        right.Normalize();

        float axisRaw = Input.GetAxisRaw("Vertical");
        float axisRaw2 = Input.GetAxisRaw("Horizontal");
        bool isMoving = this._isMoving;
        this._isMoving = ((double)Mathf.Abs(axisRaw2) > 0.1 || (double)Mathf.Abs(axisRaw) > 0.1);

        // W, A, S, D girdileri doğrudan kameranın o anki yönüyle çarpılıyor
        Vector3 vector = axisRaw2 * right + axisRaw * forward;

        if (flag)
        {
            this._lockCameraTimer += Time.deltaTime;
            if (this._isMoving != isMoving)
            {
                this._lockCameraTimer = 0f;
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

            // Hız hesaplama ve animasyon tetikleyicileri
            float t = this.speedSmoothing * Time.deltaTime;
            float num = Mathf.Min(vector.magnitude, 1f);
            this._characterState = TalesThirdPersonController.CharacterState.Idle;

            if (Input.GetKey(KeyCode.LeftShift) | Input.GetKey(KeyCode.RightShift))
            {
                num *= this.runSpeed;
                this._characterState = TalesThirdPersonController.CharacterState.Running;
            }
            else if (Time.time - this.trotAfterSeconds > this._walkTimeStart)
            {
                num *= this.trotSpeed;
                this._characterState = TalesThirdPersonController.CharacterState.Trotting;
            }
            else
            {
                num *= this.walkSpeed;
                this._characterState = TalesThirdPersonController.CharacterState.Walking;
            }

            this._moveSpeed = Mathf.Lerp(this._moveSpeed, num, t);

            if ((double)this._moveSpeed < (double)this.walkSpeed * 0.3)
            {
                this._walkTimeStart = Time.time;
            }
        }
        else
        {
            if (this._jumping)
            {
                this._lockCameraTimer = 0f;
            }
            if (this._isMoving)
            {
                this._inAirVelocity += vector.normalized * Time.deltaTime * this.inAirControlAcceleration;
            }
        }
    }

    // Token: 0x060001FD RID: 509 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
    private void ApplyJumping()
	{
		if (-0.95f > Time.time)
		{
			return;
		}
		if (this.IsGrounded() && this.canJump && Time.time < this._lastJumpButtonTime + 0.15f)
		{
			this._verticalSpeed = this.CalculateJumpVerticalSpeed(this.jumpHeight);
			base.SendMessage("DidJump", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000F658 File Offset: 0x0000D858
	private void ApplyGravity()
	{
		if (this.isControllable)
		{
			if (this._jumping && !this._jumpingReachedApex && (double)this._verticalSpeed <= 0.0)
			{
				this._jumpingReachedApex = true;
				base.SendMessage("DidJumpReachApex", SendMessageOptions.DontRequireReceiver);
			}
			if (this.IsGrounded())
			{
				this._verticalSpeed = 0f;
			}
			else
			{
				this._verticalSpeed -= this.gravity * Time.deltaTime;
			}
		}
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000F6E2 File Offset: 0x0000D8E2
	private float CalculateJumpVerticalSpeed(float targetJumpHeight)
	{
		return Mathf.Sqrt(2f * targetJumpHeight * this.gravity);
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
	private void Update()
	{
		if (!this.isControllable)
		{
			Input.ResetInputAxes();
		}
		if (Input.GetButtonDown("Jump"))
		{
			this._lastJumpButtonTime = Time.time;
		}
		this.UpdateSmoothedMovementDirection();
		this.ApplyGravity();
		this.ApplyJumping();
		Vector3 vector = this._moveDirection * this._moveSpeed + new Vector3(0f, this._verticalSpeed, 0f) + this._inAirVelocity;
		vector *= Time.deltaTime;
		CharacterController component = base.GetComponent<CharacterController>();
		if (this.isMoveable)
		{
			this._collisionFlags = component.Move(vector);
		}
		else
		{
			this._collisionFlags = component.Move(Vector3.zero);
		}
		if (this._animation)
		{
			if (this._characterState == TalesThirdPersonController.CharacterState.Jumping)
			{
				if (!this._jumpingReachedApex)
				{
					this._animation[this.jumpPoseAnimation.name].speed = this.jumpAnimationSpeed;
					this._animation[this.jumpPoseAnimation.name].wrapMode = WrapMode.ClampForever;
					this._animation.CrossFade(this.jumpPoseAnimation.name);
				}
				else
				{
					this._animation[this.jumpPoseAnimation.name].speed = -this.landAnimationSpeed;
					this._animation[this.jumpPoseAnimation.name].wrapMode = WrapMode.ClampForever;
					this._animation.CrossFade(this.jumpPoseAnimation.name);
				}
			}
			else if ((double)component.velocity.sqrMagnitude < 0.1)
			{
				this._animation.CrossFade(this.idleAnimation.name);
			}
			else
			{
				switch (this._characterState)
				{
				case TalesThirdPersonController.CharacterState.Walking:
					this._animation[this.walkAnimation.name].speed = Mathf.Clamp(component.velocity.magnitude, 0f, this.walkMaxAnimationSpeed);
					this._animation.CrossFade(this.walkAnimation.name);
					break;
				case TalesThirdPersonController.CharacterState.Trotting:
					this._animation[this.walkAnimation.name].speed = Mathf.Clamp(component.velocity.magnitude, 0f, this.trotMaxAnimationSpeed);
					this._animation.CrossFade(this.walkAnimation.name);
					break;
				case TalesThirdPersonController.CharacterState.Running:
					this._animation[this.runAnimation.name].speed = Mathf.Clamp(component.velocity.magnitude, 0f, this.runMaxAnimationSpeed);
					this._animation.CrossFade(this.runAnimation.name);
					break;
				}
			}
		}
		if (this.IsGrounded())
		{
			base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, Quaternion.LookRotation(this._moveDirection), 7f);
		}
		else
		{
			Vector3 forward = vector;
			forward.y = 0f;
			if ((double)forward.sqrMagnitude > 0.001)
			{
				base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, Quaternion.LookRotation(forward), 7f);
			}
		}
		if (this.IsGrounded())
		{
			this._inAirVelocity = Vector3.zero;
			if (this._jumping)
			{
				this._jumping = false;
				base.SendMessage("DidLand", SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000FAA3 File Offset: 0x0000DCA3
	private bool IsGrounded()
	{
		return (this._collisionFlags & CollisionFlags.Below) != CollisionFlags.None;
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000FAB4 File Offset: 0x0000DCB4
	private void Reset()
	{
		base.gameObject.tag = "Player";
		this._characterState = TalesThirdPersonController.CharacterState.Idle;
		this._isMoving = false;
		this._moveDirection = base.transform.forward;
		this._moveSpeed = 0f;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000FAFB File Offset: 0x0000DCFB
	private void OnEnable()
	{
		this.Reset();
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000FAFB File Offset: 0x0000DCFB
	private void OnDisable()
	{
		this.Reset();
	}

	// Token: 0x040002F7 RID: 759
	private const float GroundedTimeout = 0.25f;

	// Token: 0x040002F8 RID: 760
	private const float JumpRepeatTime = 0.05f;

	// Token: 0x040002F9 RID: 761
	private const float JumpTimeout = 0.15f;

	// Token: 0x040002FA RID: 762
	private const float LastJumpTime = -1f;

	// Token: 0x040002FB RID: 763
	public AnimationClip walkAnimation;

	// Token: 0x040002FC RID: 764
	public AnimationClip idleAnimation;

	// Token: 0x040002FD RID: 765
	public AnimationClip runAnimation;

	// Token: 0x040002FE RID: 766
	public AnimationClip jumpPoseAnimation;

	// Token: 0x040002FF RID: 767
	public bool isControllable = true;

	// Token: 0x04000300 RID: 768
	public bool isMoveable = true;

	// Token: 0x04000301 RID: 769
	public float walkMaxAnimationSpeed = 0.75f;

	// Token: 0x04000302 RID: 770
	public float trotMaxAnimationSpeed = 1f;

	// Token: 0x04000303 RID: 771
	public float runMaxAnimationSpeed = 1f;

	// Token: 0x04000304 RID: 772
	public float jumpAnimationSpeed = 1.15f;

	// Token: 0x04000305 RID: 773
	public float landAnimationSpeed = 1f;

	// Token: 0x04000306 RID: 774
	public float walkSpeed = 2f;

	// Token: 0x04000307 RID: 775
	public float trotSpeed = 4f;

	// Token: 0x04000308 RID: 776
	public float runSpeed = 6f;

	// Token: 0x04000309 RID: 777
	public float inAirControlAcceleration = 3f;

	// Token: 0x0400030A RID: 778
	public float jumpHeight = 0.5f;

	// Token: 0x0400030B RID: 779
	public float gravity = 20f;

	// Token: 0x0400030C RID: 780
	public float speedSmoothing = 10f;

	// Token: 0x0400030D RID: 781
	public float rotateSpeed = 500f;

	// Token: 0x0400030E RID: 782
	public float trotAfterSeconds = 3f;

	// Token: 0x0400030F RID: 783
	public bool canJump = true;

	// Token: 0x04000310 RID: 784
	private Animation _animation;

	// Token: 0x04000311 RID: 785
	private TalesThirdPersonController.CharacterState _characterState;

	// Token: 0x04000312 RID: 786
	private CollisionFlags _collisionFlags;

	// Token: 0x04000313 RID: 787
	private Vector3 _inAirVelocity = Vector3.zero;

	// Token: 0x04000314 RID: 788
	private bool _isMoving;

	// Token: 0x04000315 RID: 789
	private bool _jumping;

	// Token: 0x04000316 RID: 790
	private bool _jumpingReachedApex;

	// Token: 0x04000317 RID: 791
	private float _lastJumpButtonTime = -10f;

	// Token: 0x04000318 RID: 792
	private float _lockCameraTimer;

	// Token: 0x04000319 RID: 793
	private Vector3 _moveDirection = Vector3.zero;

	// Token: 0x0400031A RID: 794
	private float _moveSpeed;

	// Token: 0x0400031B RID: 795
	private float _verticalSpeed;

	// Token: 0x0400031C RID: 796
	private float _walkTimeStart;

	// Token: 0x0200007A RID: 122
	private enum CharacterState
	{
		// Token: 0x0400031E RID: 798
		Idle,
		// Token: 0x0400031F RID: 799
		Walking,
		// Token: 0x04000320 RID: 800
		Trotting,
		// Token: 0x04000321 RID: 801
		Running,
		// Token: 0x04000322 RID: 802
		Jumping
	}
}
