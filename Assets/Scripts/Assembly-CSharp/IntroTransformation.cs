using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000031 RID: 49
public class IntroTransformation : MonoBehaviour
{
	// Token: 0x060000D6 RID: 214 RVA: 0x00007104 File Offset: 0x00005304
	public void Start()
	{
		this.player.GetComponent<TalesMoveController>().enabled = false;
		this.playerRenderer.GetComponent<Renderer>().enabled = false;
		this.ben10.GetComponent<Animation>().Play(this.ben10Animation.name);
		this.mainCamera.transform.LookAt(this.player.transform.position + Vector3.up);
		iTween.MoveTo(this.introCamera, new Hashtable
		{
			{
				"position",
				this.mainCamera.transform.position
			},
			{
				"looktarget",
				this.player.transform.position + Vector3.up
			},
			{
				"time",
				2f
			},
			{
				"delay",
				this.ben10Animation.length
			},
			{
				"oncomplete",
				"CameraComplete"
			},
			{
				"oncompletetarget",
				base.gameObject
			},
			{
				"easetype",
				iTween.EaseType.linear
			}
		});
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00007238 File Offset: 0x00005438
	public void CameraComplete()
	{
		UnityEngine.Object.Destroy(this.introCamera);
		this.player.GetComponent<TalesMoveController>().enabled = true;
	}

	// Token: 0x04000150 RID: 336
	public GameObject player;

	// Token: 0x04000151 RID: 337
	public GameObject playerRenderer;

	// Token: 0x04000152 RID: 338
	public GameObject mainCamera;

	// Token: 0x04000153 RID: 339
	public GameObject introCamera;

	// Token: 0x04000154 RID: 340
	public GameObject ben10;

	// Token: 0x04000155 RID: 341
	public AnimationClip ben10Animation;
}
