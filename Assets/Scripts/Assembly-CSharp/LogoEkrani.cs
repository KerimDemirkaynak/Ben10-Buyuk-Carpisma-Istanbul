using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class LogoEkrani : MonoBehaviour
{
	// Token: 0x060000EC RID: 236 RVA: 0x000075DC File Offset: 0x000057DC
	public void Start()
	{
		Resolution resolution = Screen.resolutions[Screen.resolutions.Length - 1];
		Screen.SetResolution(resolution.width, resolution.height, true);
		//ESKİ SİSTEM
		//base.guiTexture.texture = this.logolar;
		//base.guiTexture.pixelInset = new Rect(0f, 0f, (float)Screen.height, (float)Screen.height);
		//base.guiTexture.transform.position = new Vector3((float)(Screen.width - Screen.height) * 0.5f / (float)Screen.width, 0f);
		iTween.FadeFrom(base.gameObject, new Hashtable
		{
			{
				"alpha",
				0f
			},
			{
				"time",
				5f
			},
			{
				"easetype",
				iTween.EaseType.easeInQuad
			},
			{
				"oncomplete",
				"LoadLevel"
			},
			{
				"oncompletetarget",
				base.gameObject
			}
		});
	}

	// Token: 0x060000ED RID: 237 RVA: 0x000076EE File Offset: 0x000058EE
	public void Update()
	{
		if (Input.anyKeyDown)
		{
			this.LoadLevel();
		}
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00007700 File Offset: 0x00005900
	public void LoadLevel()
	{
		Application.LoadLevel(this.nextLevel);
	}

	// Token: 0x04000166 RID: 358
	public Texture2D logolar;

	// Token: 0x04000167 RID: 359
	public string nextLevel;
}
