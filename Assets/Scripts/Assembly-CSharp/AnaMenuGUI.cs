using System;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class AnaMenuGUI : MonoBehaviour
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600000E RID: 14 RVA: 0x00002568 File Offset: 0x00000768
	// (set) Token: 0x0600000F RID: 15 RVA: 0x00002570 File Offset: 0x00000770
	private int Secenek
	{
		get
		{
			return this._secenek;
		}
		set
		{
			if (this._secenek != value)
			{
				this._secenek = value;
				PlayerPrefs.SetInt("SeceneklerGoruntu", this._secenek);
				switch (this._secenek)
				{
				case 0:
					QualitySettings.SetQualityLevel(0);
					break;
				case 1:
					QualitySettings.SetQualityLevel(Mathf.CeilToInt((float)QualitySettings.names.Length / 2f));
					break;
				case 2:
					QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1);
					break;
				}
			}
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000025FC File Offset: 0x000007FC
	public void Start()
	{
		this._orjOran = (float)Screen.width / 1920f;
		this._altBarRect = new Rect(0f, (float)Screen.height - (float)this.altBar.height * this._orjOran, (float)Screen.width, (float)this.altBar.height * this._orjOran);
		this._secenekKutuSon = new Rect(((float)Screen.width - (float)this.seceneklerKutu.width * this._orjOran) * 0.5f, ((float)Screen.height - (float)this.seceneklerKutu.height * this._orjOran) * 0.5f, (float)this.seceneklerKutu.width * this._orjOran, (float)this.seceneklerKutu.height * this._orjOran);
		this.Secenek = PlayerPrefs.GetInt("SeceneklerGoruntu", 0);
		this._i = PlayerPrefs.GetInt("i", 0);
		this._karakterRect = new Rect(((float)Screen.width - (float)this.echoInactive.width * this._orjOran) * 0.5f, ((float)Screen.height - (float)this.echoInactive.height * this._orjOran) * 0.5f, (float)this.echoInactive.width * this._orjOran, (float)this.echoInactive.height * this._orjOran);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002764 File Offset: 0x00000964
	public void OnGUI()
	{
		GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), this.background, ScaleMode.ScaleAndCrop);
		AnaMenuGUI.MenuState state = this._state;
		if (state != AnaMenuGUI.MenuState.Secenekler)
		{
			if (state == AnaMenuGUI.MenuState.KarakterSecim)
			{
				if (this._karakter == 0)
				{
					if (GUI.Button(this._karakterRect, string.Empty, this.swampFireStyle))
					{
						Application.LoadLevel(this.swampFireScene);
					}
				}
				else if (this._karakter == 1)
				{
					if (this._i > 1)
					{
						if (GUI.Button(this._karakterRect, string.Empty, this.echoStyle))
						{
							Application.LoadLevel(this.echoScene);
						}
					}
					else
					{
						GUI.DrawTexture(this._karakterRect, this.echoInactive, ScaleMode.ScaleToFit);
					}
				}
				else if (this._karakter == 2)
				{
					if (this._i > 2)
					{
						if (GUI.Button(this._karakterRect, string.Empty, this.rathStyle))
						{
							Application.LoadLevel(this.rathScene);
						}
					}
					else
					{
						GUI.DrawTexture(this._karakterRect, this.rathInactive, ScaleMode.ScaleToFit);
					}
				}
				else if (this._karakter == 3)
				{
					if (this._i > 3)
					{
						if (GUI.Button(this._karakterRect, string.Empty, this.humunStyle))
						{
							Application.LoadLevel(this.humunScene);
						}
					}
					else
					{
						GUI.DrawTexture(this._karakterRect, this.humunInactive, ScaleMode.ScaleToFit);
					}
				}
				Rect karakterRect = this._karakterRect;
				karakterRect.y += this._karakterRect.height * 0.5f;
				karakterRect.x -= (float)this.leftArrowStyle.normal.background.width * this._orjOran;
				karakterRect.width = (float)this.leftArrowStyle.normal.background.width * this._orjOran;
				karakterRect.height = (float)this.leftArrowStyle.normal.background.height * this._orjOran;
				if (GUI.Button(karakterRect, string.Empty, this.leftArrowStyle) && --this._karakter < 0)
				{
					this._karakter = 3;
				}
				Rect karakterRect2 = this._karakterRect;
				karakterRect2.y += this._karakterRect.height * 0.5f;
				karakterRect2.width = (float)this.rightArrowStyle.normal.background.width * this._orjOran;
				karakterRect2.height = (float)this.rightArrowStyle.normal.background.height * this._orjOran;
				karakterRect2.x += this._karakterRect.width;
				if (GUI.Button(karakterRect2, string.Empty, this.rightArrowStyle) && ++this._karakter > 3)
				{
					this._karakter = 0;
				}
			}
		}
		else
		{
			GUI.BeginGroup(this._secenekKutuSon, this.seceneklerKutu);
			if (GUI.Toggle(new Rect(70f * this._orjOran, 236f * this._orjOran, (float)this.dusukStyle.onNormal.background.width * this._orjOran, (float)this.dusukStyle.onNormal.background.height * this._orjOran), this.Secenek == 0, string.Empty, this.dusukStyle))
			{
				this.Secenek = 0;
			}
			if (GUI.Toggle(new Rect(70f * this._orjOran, 150f * this._orjOran, (float)this.ortaStyle.onNormal.background.width * this._orjOran, (float)this.ortaStyle.onNormal.background.height * this._orjOran), this.Secenek == 1, string.Empty, this.ortaStyle))
			{
				this.Secenek = 1;
			}
			if (GUI.Toggle(new Rect(70f * this._orjOran, 64f * this._orjOran, (float)this.yuksekStyle.onNormal.background.width * this._orjOran, (float)this.yuksekStyle.onNormal.background.height * this._orjOran), this.Secenek == 2, string.Empty, this.yuksekStyle))
			{
				this.Secenek = 2;
			}
			GUI.EndGroup();
		}
		GUI.DrawTexture(this._altBarRect, this.altBar, ScaleMode.ScaleToFit);
		GUI.BeginGroup(this._altBarRect);
		if (GUI.Button(new Rect(50f * this._orjOran, (this._altBarRect.height - (float)this.oynaStyle.normal.background.height * this._orjOran) * 0.5f, (float)this.oynaStyle.normal.background.width * this._orjOran, (float)this.oynaStyle.normal.background.height * this._orjOran), string.Empty, this.oynaStyle))
		{
			this._state = ((this._state != AnaMenuGUI.MenuState.KarakterSecim) ? AnaMenuGUI.MenuState.KarakterSecim : AnaMenuGUI.MenuState.Start);
		}
		if (GUI.Button(new Rect(((float)Screen.width - (float)this.ayarlarStyle.normal.background.width * this._orjOran) * 0.5f, (this._altBarRect.height - (float)this.ayarlarStyle.normal.background.height * this._orjOran) * 0.5f, (float)this.ayarlarStyle.normal.background.width * this._orjOran, (float)this.ayarlarStyle.normal.background.height * this._orjOran), string.Empty, this.ayarlarStyle))
		{
			this._state = ((this._state != AnaMenuGUI.MenuState.Secenekler) ? AnaMenuGUI.MenuState.Secenekler : AnaMenuGUI.MenuState.Start);
		}
		if (GUI.Button(new Rect((float)Screen.width - (float)this.cikisStyle.normal.background.width * this._orjOran - 50f * this._orjOran, (this._altBarRect.height - (float)this.cikisStyle.normal.background.height * this._orjOran) * 0.5f, (float)this.cikisStyle.normal.background.width * this._orjOran, (float)this.cikisStyle.normal.background.height * this._orjOran), string.Empty, this.cikisStyle))
		{
			Application.Quit();
		}
		GUI.EndGroup();
	}

	// Token: 0x04000017 RID: 23
	public Texture2D altBar;

	// Token: 0x04000018 RID: 24
	public Texture2D seceneklerKutu;

	// Token: 0x04000019 RID: 25
	public GUIStyle oynaStyle;

	// Token: 0x0400001A RID: 26
	public GUIStyle ayarlarStyle;

	// Token: 0x0400001B RID: 27
	public GUIStyle cikisStyle;

	// Token: 0x0400001C RID: 28
	public GUIStyle dusukStyle;

	// Token: 0x0400001D RID: 29
	public GUIStyle ortaStyle;

	// Token: 0x0400001E RID: 30
	public GUIStyle yuksekStyle;

	// Token: 0x0400001F RID: 31
	public GUIStyle swampFireStyle;

	// Token: 0x04000020 RID: 32
	public GUIStyle echoStyle;

	// Token: 0x04000021 RID: 33
	public GUIStyle rathStyle;

	// Token: 0x04000022 RID: 34
	public GUIStyle humunStyle;

	// Token: 0x04000023 RID: 35
	public GUIStyle leftArrowStyle;

	// Token: 0x04000024 RID: 36
	public GUIStyle rightArrowStyle;

	// Token: 0x04000025 RID: 37
	public string swampFireScene;

	// Token: 0x04000026 RID: 38
	public string echoScene;

	// Token: 0x04000027 RID: 39
	public string rathScene;

	// Token: 0x04000028 RID: 40
	public string humunScene;

	// Token: 0x04000029 RID: 41
	public Texture2D background;

	// Token: 0x0400002A RID: 42
	public Texture2D echoInactive;

	// Token: 0x0400002B RID: 43
	public Texture2D rathInactive;

	// Token: 0x0400002C RID: 44
	public Texture2D humunInactive;

	// Token: 0x0400002D RID: 45
	private float _orjOran;

	// Token: 0x0400002E RID: 46
	private Rect _altBarRect;

	// Token: 0x0400002F RID: 47
	private Rect _secenekKutuSon;

	// Token: 0x04000030 RID: 48
	private int _secenek = -1;

	// Token: 0x04000031 RID: 49
	private AnaMenuGUI.MenuState _state;

	// Token: 0x04000032 RID: 50
	private int _i;

	// Token: 0x04000033 RID: 51
	private int _karakter;

	// Token: 0x04000034 RID: 52
	private Rect _karakterRect;

	// Token: 0x02000006 RID: 6
	private enum MenuState
	{
		// Token: 0x04000036 RID: 54
		Start,
		// Token: 0x04000037 RID: 55
		Secenekler,
		// Token: 0x04000038 RID: 56
		KarakterSecim
	}
}
