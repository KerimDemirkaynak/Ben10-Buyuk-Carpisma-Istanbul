using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000050 RID: 80
public class RathIntro : MonoBehaviour
{
	// Token: 0x06000154 RID: 340 RVA: 0x00009E2C File Offset: 0x0000802C
	public void Start()
	{
		this.mainCamera.GetComponent<TalesCamera>().enabled = false;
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
				this.ben10Animation.length * 1.5f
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
				iTween.EaseType.easeOutQuad
			}
		});
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00009F64 File Offset: 0x00008164
	public void CameraComplete()
	{
		UnityEngine.Object.Destroy(this.introCamera);
		this.player.GetComponent<TalesMoveController>().enabled = true;
		this.mainCamera.GetComponent<TalesCamera>().enabled = true;
	}

	// Token: 0x04000204 RID: 516
	public GameObject player;

	// Token: 0x04000205 RID: 517
	public GameObject playerRenderer;

	// Token: 0x04000206 RID: 518
	public GameObject mainCamera;

	// Token: 0x04000207 RID: 519
	public GameObject introCamera;

	// Token: 0x04000208 RID: 520
	public GameObject ben10;

	// Token: 0x04000209 RID: 521
	public AnimationClip ben10Animation;
}
