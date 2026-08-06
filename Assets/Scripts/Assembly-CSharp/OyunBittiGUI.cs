using System;
using System.Collections;
using System.IO;
using System.Xml;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class OyunBittiGUI : MonoBehaviour
{
	// Token: 0x06000109 RID: 265 RVA: 0x00007D26 File Offset: 0x00005F26
	public void Awake()
	{
		base.enabled = false;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00007D30 File Offset: 0x00005F30
	public void Start()
	{
		this._orjinaleOran = (float)Screen.width / 1920f;
		this._pauseKutu = new Rect(((float)Screen.width - (float)this.pauseKutu.width * this._orjinaleOran) * 0.5f, ((float)Screen.height - (float)this.pauseKutu.height * this._orjinaleOran) * 0.5f, (float)this.pauseKutu.width * this._orjinaleOran, (float)this.pauseKutu.height * this._orjinaleOran);
		
		Cursor.visible = true;
		Time.timeScale = 0f;
		this._state = OyunBittiGUI.SkorStatus.Gonderilmedi;
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00007E24 File Offset: 0x00006024
	public void OnGUI()
	{
		GUI.BeginGroup(this._pauseKutu, this.pauseKutu);
		if (this._state == OyunBittiGUI.SkorStatus.Gonderilmedi)
		{
			if (GUI.Button(new Rect(50f * this._orjinaleOran, 95f * this._orjinaleOran, (float)this.skorGonderStyle.normal.background.width * this._orjinaleOran, (float)this.skorGonderStyle.normal.background.height * this._orjinaleOran), string.Empty, this.skorGonderStyle))
			{
				base.StartCoroutine(this.SendScore(base.GetComponent<HUDGUI>().Skor));
			}
		}
		else if (GUI.Button(new Rect(50f * this._orjinaleOran, 95f * this._orjinaleOran, (float)this.skorSayfasiStyle.normal.background.width * this._orjinaleOran, (float)this.skorSayfasiStyle.normal.background.height * this._orjinaleOran), string.Empty, this.skorSayfasiStyle))
		{
			Application.OpenURL("http://www.cartoonnetwork.com.tr");
		}
		if (GUI.Button(new Rect(70f * this._orjinaleOran, 203f * this._orjinaleOran, (float)this.anamenuStyle.normal.background.width * this._orjinaleOran, (float)this.anamenuStyle.normal.background.height * this._orjinaleOran), string.Empty, this.anamenuStyle))
		{
			Cursor.visible = true;
			Time.timeScale = 1f;
			Application.LoadLevel(this.anamenuScene);
		}
		GUI.EndGroup();
		Texture2D texture2D = null;
		switch (this._state)
		{
		case OyunBittiGUI.SkorStatus.Gonderiliyor:
			texture2D = this.skorGonderiliyor;
			break;
		case OyunBittiGUI.SkorStatus.Gonderildi:
			texture2D = this.skorGonderildi;
			break;
		case OyunBittiGUI.SkorStatus.HataOlustu:
			texture2D = this.skorHata;
			break;
		}
		if (texture2D != null)
		{
			GUI.DrawTexture(new Rect(((float)Screen.width - (float)texture2D.width * this._orjinaleOran) * 0.5f, (float)Screen.height * 0.2f, (float)texture2D.width * this._orjinaleOran, (float)texture2D.height * this._orjinaleOran), texture2D, ScaleMode.ScaleToFit);
		}
	}

	// Token: 0x0600010C RID: 268 RVA: 0x0000807C File Offset: 0x0000627C
	private IEnumerator SendScore(int points)
	{
		this._state = OyunBittiGUI.SkorStatus.Gonderiliyor;
		string username = PlayerPrefs.GetString("username");
		string password = PlayerPrefs.GetString("password");
		WWWForm form = new WWWForm();
		form.AddField("email", username);
		form.AddField("password", password);
		form.AddField(this.scoreField, points);
		WWW request = new WWW("http://www.cartoonnetwork.com.tr/serverside/ben10Score.php", form);
		yield return request;
		if (request.error != null)
		{
			Debug.Log(request.error);
			yield break;
		}
		Debug.Log(request.text);
		StringReader stringReader = new StringReader(request.text);
		stringReader.Read();
		XmlDocument doc = new XmlDocument();
		doc.Load(stringReader);
		XmlElement root = doc.DocumentElement;
		if (root == null || root.ChildNodes.Count < 2)
		{
			this._state = OyunBittiGUI.SkorStatus.HataOlustu;
		}
		else
		{
			this._state = OyunBittiGUI.SkorStatus.Gonderildi;
			Debug.Log(root.ChildNodes[0].InnerText);
		}
		yield break;
	}

	// Token: 0x04000187 RID: 391
	public Texture2D pauseKutu;

	// Token: 0x04000188 RID: 392
	public GUIStyle anamenuStyle;

	// Token: 0x04000189 RID: 393
	public GUIStyle skorGonderStyle;

	// Token: 0x0400018A RID: 394
	public string anamenuScene;

	// Token: 0x0400018B RID: 395
	public Texture2D skorGonderildi;

	// Token: 0x0400018C RID: 396
	public Texture2D skorGonderiliyor;

	// Token: 0x0400018D RID: 397
	public Texture2D skorHata;

	// Token: 0x0400018E RID: 398
	public GUIStyle skorSayfasiStyle;

	// Token: 0x0400018F RID: 399
	public string scoreField;

	// Token: 0x04000190 RID: 400
	private OyunBittiGUI.SkorStatus _state;

	// Token: 0x04000191 RID: 401
	private float _orjinaleOran;

	// Token: 0x04000192 RID: 402
	private Rect _pauseKutu;

	// Token: 0x02000041 RID: 65
	private enum SkorStatus
	{
		// Token: 0x04000194 RID: 404
		Gonderilmedi,
		// Token: 0x04000195 RID: 405
		Gonderiliyor,
		// Token: 0x04000196 RID: 406
		Gonderildi,
		// Token: 0x04000197 RID: 407
		HataOlustu
	}
}
