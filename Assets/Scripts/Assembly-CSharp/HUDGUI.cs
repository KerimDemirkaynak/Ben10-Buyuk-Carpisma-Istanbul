using System;
using System.Collections;
using System.Globalization;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class HUDGUI : MonoBehaviour
{
	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000623F File Offset: 0x0000443F
	// (set) Token: 0x060000A2 RID: 162 RVA: 0x00006247 File Offset: 0x00004447
	public int Skor
	{
		get
		{
			return this._skor;
		}
		private set
		{
			this._skor = value;
		}
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00006250 File Offset: 0x00004450
	public IEnumerator Start()
	{
		Application.targetFrameRate = 60;
		this._skorRect = new Rect(1920f - (float)this.rightOffset - (float)this.scoreBoard.width, (float)this.topOffset, (float)this.scoreBoard.width, (float)this.scoreBoard.height);
		this._healthRect = new Rect((float)this.rightOffset, (float)this.topOffset, (float)this.healthBG.width, (float)this.healthBG.height);
		this._skor = 0;
		Time.timeScale = 1.2f;
		this._playerHealth = (UnityEngine.Object.FindObjectOfType(typeof(HealthBase)) as HealthBase);
		WWWForm form = new WWWForm();
		form.AddField("email", PlayerPrefs.GetString("username"));
		form.AddField("password", PlayerPrefs.GetString("password"));
		WWW request = new WWW("http://www.cartoonnetwork.com.tr/serverside/ben10Duration.php", form);
		yield return request;
		Debug.Log(request.text);
		yield break;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0000626C File Offset: 0x0000446C
	public void Update()
	{
		this._visibleSkor = Mathf.FloorToInt(Mathf.MoveTowards((float)this._visibleSkor, (float)this.Skor, 20f));
		float num = Mathf.Clamp01((float)this._playerHealth.CurrentHealth / (float)this._playerHealth.maxHealth);
		this.healthbar.SetTextureOffset("_Mask", new Vector2(0f, 1f - num - 0.08f));
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x000062E4 File Offset: 0x000044E4
	public void OnGUI()
	{
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3((float)Screen.width / 1920f, (float)Screen.width / 1920f, 1f));
		GUI.DrawTexture(this._skorRect, this.scoreBoard, ScaleMode.ScaleToFit);
		GUI.Label(this._skorRect, this._visibleSkor.ToString(CultureInfo.InvariantCulture), this.skorStyle);
		GUI.DrawTexture(this._healthRect, this.healthBG, ScaleMode.ScaleToFit);
		if (Event.current.type.Equals(EventType.Repaint))
		{
			Graphics.DrawTexture(this._healthRect, this.healthBarTex, this.healthbar);
		}
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000063A2 File Offset: 0x000045A2
	public void AddPoints(int amount)
	{
		this.Skor += amount;
	}

	// Token: 0x04000116 RID: 278
	public Texture2D scoreBoard;

	// Token: 0x04000117 RID: 279
	public Texture2D healthBG;

	// Token: 0x04000118 RID: 280
	public Texture2D healthBarTex;

	// Token: 0x04000119 RID: 281
	public Material healthbar;

	// Token: 0x0400011A RID: 282
	public int topOffset = 5;

	// Token: 0x0400011B RID: 283
	public int rightOffset = 5;

	// Token: 0x0400011C RID: 284
	public GUIStyle skorStyle;

	// Token: 0x0400011D RID: 285
	private Rect _skorRect;

	// Token: 0x0400011E RID: 286
	private Rect _healthRect;

	// Token: 0x0400011F RID: 287
	private int _skor;

	// Token: 0x04000120 RID: 288
	private int _visibleSkor;

	// Token: 0x04000121 RID: 289
	private HealthBase _playerHealth;
}
