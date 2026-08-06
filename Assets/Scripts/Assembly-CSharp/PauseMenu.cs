using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000043 RID: 67
public class PauseMenu : MonoBehaviour
{
	// Token: 0x06000114 RID: 276 RVA: 0x00008280 File Offset: 0x00006480
	public void Start()
	{
		this._orjinaleOran = (float)Screen.width / 1920f;
		this._pauseKutu = new Rect(((float)Screen.width - (float)this.pauseKutu.width * this._orjinaleOran) * 0.5f, ((float)Screen.height - (float)this.pauseKutu.height * this._orjinaleOran) * 0.5f, (float)this.pauseKutu.width * this._orjinaleOran, (float)this.pauseKutu.height * this._orjinaleOran);
		this._bitti = base.GetComponent<OyunBittiGUI>();
		
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00008324 File Offset: 0x00006524
	public void Update()
	{
		if (!Input.GetKeyUp(KeyCode.Escape) || this._bitti.enabled)
		{
			return;
		}
		this._isPauseVisible = !this._isPauseVisible;
		if (this._isPauseVisible)
		{
			
			Cursor.visible = true;
			Time.timeScale = 0f;
		}
		else
		{
			this.DoUnPause();
		}
	}

	// Token: 0x06000116 RID: 278 RVA: 0x000083CC File Offset: 0x000065CC
	private void DoUnPause()
	{
		Cursor.visible = false;
		Time.timeScale = 1f;
		this._isPauseVisible = false;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00008400 File Offset: 0x00006600
	public void OnGUI()
	{
		if (!this._isPauseVisible)
		{
			return;
		}
		GUI.BeginGroup(this._pauseKutu, this.pauseKutu);
		if (GUI.Button(new Rect(70f * this._orjinaleOran, 90f * this._orjinaleOran, (float)this.devamStyle.normal.background.width * this._orjinaleOran, (float)this.devamStyle.normal.background.height * this._orjinaleOran), string.Empty, this.devamStyle))
		{
			this.DoUnPause();
		}
		if (GUI.Button(new Rect(70f * this._orjinaleOran, 203f * this._orjinaleOran, (float)this.anamenuStyle.normal.background.width * this._orjinaleOran, (float)this.anamenuStyle.normal.background.height * this._orjinaleOran), string.Empty, this.anamenuStyle))
		{
			Cursor.visible = true;
			Time.timeScale = 1f;
			Application.LoadLevel(this.anamenuScene);
		}
		GUI.EndGroup();
	}

	// Token: 0x040001A4 RID: 420
	public Texture2D pauseKutu;

	// Token: 0x040001A5 RID: 421
	public GUIStyle anamenuStyle;

	// Token: 0x040001A6 RID: 422
	public GUIStyle devamStyle;

	// Token: 0x040001A7 RID: 423
	public string anamenuScene;

	// Token: 0x040001A8 RID: 424
	private float _orjinaleOran;

	// Token: 0x040001A9 RID: 425
	private Rect _pauseKutu;

	// Token: 0x040001AA RID: 426
	private bool _isPauseVisible;

	// Token: 0x040001AB RID: 427
	private OyunBittiGUI _bitti;
}
