using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class GUIBonusContinue : MonoBehaviour
{
	// Token: 0x06000099 RID: 153 RVA: 0x00005CF4 File Offset: 0x00003EF4
	public void Start()
	{
		this._orjinaleOran = (float)Screen.width / 1920f;
		this._pauseKutu = new Rect(((float)Screen.width - (float)this.pauseKutu.width * this._orjinaleOran) * 0.5f, ((float)Screen.height - (float)this.pauseKutu.height * this._orjinaleOran) * 0.5f, (float)this.pauseKutu.width * this._orjinaleOran, (float)this.pauseKutu.height * this._orjinaleOran);
		this._bitti = base.GetComponent<OyunBittiGUI>();
		this._hpComponent = (UnityEngine.Object.FindObjectOfType(typeof(HealthBase)) as HealthBase);
		
		Cursor.visible = true;
		Time.timeScale = 0f;
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00005E08 File Offset: 0x00004008
	public void OnGUI()
	{
		GUI.BeginGroup(this._pauseKutu, this.pauseKutu);
		if (GUI.Button(new Rect(70f * this._orjinaleOran, 90f * this._orjinaleOran, (float)this.devamStyle.normal.background.width * this._orjinaleOran, (float)this.devamStyle.normal.background.height * this._orjinaleOran), string.Empty, this.devamStyle))
		{
			this._hpComponent.ReEnable();
			Cursor.visible = false;
			Time.timeScale = 1f;
			
			base.enabled = false;
		}
		if (GUI.Button(new Rect(70f * this._orjinaleOran, 203f * this._orjinaleOran, (float)this.bitirStyle.normal.background.width * this._orjinaleOran, (float)this.bitirStyle.normal.background.height * this._orjinaleOran), string.Empty, this.bitirStyle))
		{
			this._bitti.enabled = true;
			base.enabled = false;
		}
		GUI.EndGroup();
		GUI.DrawTexture(new Rect(((float)Screen.width - (float)this.yazi.width * this._orjinaleOran) * 0.5f, (float)Screen.height * 0.2f, (float)this.yazi.width * this._orjinaleOran, (float)this.yazi.height * this._orjinaleOran), this.yazi, ScaleMode.ScaleToFit);
	}

	// Token: 0x04000105 RID: 261
	public Texture2D pauseKutu;

	// Token: 0x04000106 RID: 262
	public GUIStyle bitirStyle;

	// Token: 0x04000107 RID: 263
	public GUIStyle devamStyle;

	// Token: 0x04000108 RID: 264
	public Texture2D yazi;

	// Token: 0x04000109 RID: 265
	private float _orjinaleOran;

	// Token: 0x0400010A RID: 266
	private Rect _pauseKutu;

	// Token: 0x0400010B RID: 267
	private OyunBittiGUI _bitti;

	// Token: 0x0400010C RID: 268
	private HealthBase _hpComponent;
}
