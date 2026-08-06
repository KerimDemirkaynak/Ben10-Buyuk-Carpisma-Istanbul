using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ben10EfektKontrol : MonoBehaviour
{
    // Animasyon oynarken ilgili saniyeye geldiðinde Unity otomatik olarak bu fonksiyonu çaðýracak
    public void PartikulBaslat()
    {
        Debug.Log("Partikül efekti tetiklendi! (Ýleride buraya duman/ateþ kodu yazýlabilir)");
    }

    // Animasyon 'YokolGetir' noktasýna geldiðinde bu fonksiyon çalýþacak
    public void YokolGetir()
    {
        Debug.Log("Yok olma efekti tetiklendi! (Karakter modeli gizlenip geri getirilebilir)");
    }
}
