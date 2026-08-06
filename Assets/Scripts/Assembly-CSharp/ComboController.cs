using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000012 RID: 18
public class ComboController : MonoBehaviour
{
	// Token: 0x06000040 RID: 64 RVA: 0x00003ED8 File Offset: 0x000020D8
	private void Start()
	{
		this._body = base.GetComponent<Rigidbody>();
		base.GetComponent<Animation>()[this.tokat1.name].layer = 1;
		base.GetComponent<Animation>()[this.tokat2.name].layer = 1;
		base.GetComponent<Animation>()[this.tokat3.name].layer = 1;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00003F48 File Offset: 0x00002148
	private void Update()
	{
		base.GetComponent<Animation>().CrossFade((this._body.velocity.magnitude > 0.2f) ? this.run.name : this.idle.name);
		if (Input.GetMouseButtonUp(0))
		{
			if (this._currentAnimation == this.tokat1.name)
			{
				this._nextAnimation = this.tokat2.name;
			}
			else if (this._currentAnimation == this.tokat2.name)
			{
				this._nextAnimation = this.tokat3.name;
			}
			else
			{
				this._nextAnimation = this.tokat1.name;
			}
		}
		if (this._currentAnimation == string.Empty && this._nextAnimation != string.Empty)
		{
			base.StartCoroutine("Animate");
		}
	}

	// Token: 0x06000042 RID: 66 RVA: 0x0000404C File Offset: 0x0000224C
	private IEnumerator Animate()
	{
		this._currentAnimation = this._nextAnimation;
		this._nextAnimation = string.Empty;
		base.GetComponent<Animation>().Play(this._currentAnimation);
		yield return new WaitForSeconds(base.GetComponent<Animation>()[this._currentAnimation].length);
		this._currentAnimation = string.Empty;
		yield break;
	}

	// Token: 0x04000081 RID: 129
	public AnimationClip tokat1;

	// Token: 0x04000082 RID: 130
	public AnimationClip tokat2;

	// Token: 0x04000083 RID: 131
	public AnimationClip tokat3;

	// Token: 0x04000084 RID: 132
	public AnimationClip idle;

	// Token: 0x04000085 RID: 133
	public AnimationClip run;

	// Token: 0x04000086 RID: 134
	public float interval = 0.4f;

	// Token: 0x04000087 RID: 135
	private string _nextAnimation = string.Empty;

	// Token: 0x04000088 RID: 136
	private string _currentAnimation = string.Empty;

	// Token: 0x04000089 RID: 137
	private Rigidbody _body;

	// Token: 0x0400008A RID: 138
	private float _lastOrder;

	// Token: 0x0400008B RID: 139
	private bool _isPlaying;
}
