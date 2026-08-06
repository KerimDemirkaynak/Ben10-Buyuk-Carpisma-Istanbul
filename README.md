# Ben 10 Büyük Çarpışma: İstanbul

![Unity Version](https://img.shields.io/badge/Unity-2022.3.2f1-lightgrey.svg)
![Platform](https://img.shields.io/badge/Platform-Windows_64--bit-blue.svg)
![Status](https://img.shields.io/badge/Status-Kayıp_Medya_Kurtarıldı-success.svg)

**Ben 10 Büyük Çarpışma: İstanbul**, 2012 yılında Cartoon Network Türkiye ve Proje Calide ortaklığıyla **Ben 10 Ultimate Alien** serisini reklamlamak amacıyla piyasaya sürülen, yıllarca "Kayıp Medya" (Lost Media) statüsünde kaldıktan sonra `r/lostmediatr` topluluğu tarafından kurtarılan aksiyon ve macera türünde bir video oyunudur. 

Bu depo, orijinal oyun dosyalarının tersine mühendislik ile sunucu kısıtlamalarından arındırılmış ve **Unity 2022.3.2f1** motoruna port edilmiş açık kaynaklı, tam proje sürümünü içermektedir.

---

## 📺 Videolar ve Oynanış

Aşağıdaki görsellere tıklayarak oyunun YouTube'daki orijinal fragmanlarına ve oynanış videolarına ulaşabilirsiniz:

| Orijinal Fragman (Müzikli) | Orijinal Fragman (Seslendirmeli) | Oynanış (Gameplay) |
| :---: | :---: | :---: |
| [![Fragman Müzikli](https://img.youtube.com/vi/hAE5i7VZ5Uk/hqdefault.jpg)](https://youtu.be/hAE5i7VZ5Uk?si=V6HSkAHljoVocrKZ) | [![Fragman Seslendirmeli](https://img.youtube.com/vi/dDruSBhZOHg/hqdefault.jpg)](https://youtu.be/dDruSBhZOHg?si=1c79gv3Tg2CS9Zwj) | [![Gameplay](https://img.youtube.com/vi/Q08R532PQLM/hqdefault.jpg)](https://youtu.be/Q08R532PQLM?si=qr9ktxN38jGQusyJ) |

---

## 📖 Hikaye ve Atmosfer
Ben Tennyson bu kez maceraya New York veya Bellwood'da değil, doğrudan İstanbul sokaklarında atılıyor. Amacı, İstanbul'u istila eden robotlara karşı savaşmak! "Cafer Emlak" ve "Hacı Dayı Kebap İskender" gibi yerel dükkanların bulunduğu sokaklarda, yol kenarına park etmiş "Beyaz Şahin"lerin gölgesinde şehri kurtarmaya çalışıyor.

## 🎮 Karakterler ve Aylık Yayın Takvimi
Oyuncular, Ben Tennyson olarak başlayıp çeşitli Ultimate ve özel formlara dönüşebilirler. Orijinal çıkış döneminde bu uzaylılar oyuna **her ay bir tane** olacak şekilde sırayla eklenmiştir:

1. **İlk Ay:** Ultimate Çamur Ateş (Swampfire)
2. **İkinci Ay:** Ultimate Echo Echo
3. **Üçüncü Ay:** Rath
4. **Dördüncü Ay:** Ultimate İnsanazor (Humungousaur)
5. **Beşinci Ay:** **Rathazor** *(Oyuna özel olarak tasarlanmış, Rath ve Ultimate İnsanazor'un benzersiz karışımı)*

**Düşman Tipleri:** Soldiers, Rangeds, Brutes, Dummys, Buffers ve Demobots. (Özellikle arkanızdan yaklaşıp kafanıza sopayla vuran yerel sokak çetesi tarzı robotlara dikkat edin!)

## 🏆 Orijinal Dağıtım ve Ödül Sistemi (2012)
Proje Calide tarafından geliştirilen oyun, o dönem şu sistemle çalışıyordu:
* Oyunu oynamak için Cartoon Network'ün özel kampanya sayfasına girip oyunun yükleyicisini indirmek gerekiyordu.
* Yükleyici açıldıktan sonra Cartoon Network hesabıyla giriş yapılması ve **Adore Oyuncak**'tan satın alınan Ben 10 oyuncaklarının içinden çıkan özel kodun girilmesi zorunluydu.
* Oyunda kazanılan puanlar Cartoon Network sitesindeki bir liderlik tablosuna (leaderboard) yansıtılıyordu.
* Her ayın sonunda en yüksek puanı toplayan **ilk 3 kişiye Adore Oyuncak tarafından sürpriz ödüller** veriliyordu.

## 🛠️ Proje Bilgileri ve Teknik Yapı
* **Geliştirici (Orijinal):** Proje Calide
* **Oyun Motoru:** Unity 2022.3.2f1 (Modern Port)
* **Hedef Platform:** Windows Standalone (64-bit)
* **Çözünürlük:** 1920x1080 (Full HD)

### Öne Çıkan Mekanikler
Proje kaynak kodları (`/Assets/Scripts/Assembly-CSharp`) şu sistemleri barındırır:
* **Yapay Zeka (AI):** Gelişmiş düşman takipleri ve sürü hareketleri için `UnitySteer` entegrasyonu (`SteerForPursuit`, `SteerForCohesion`, `SteerForAlignment`).
* **Karakter Sistemleri:** Uzaylılara özel can (`RathHealth`, `EchoHealth` vb.) ve mermi/yetenek yönetimleri (`Fireball`, `HumunProjectile`).
* **Kamera:** Üçüncü şahıs bakış açısı için dinamik takip (`TalesThirdPersonController`, `MouseRotatedSpringCamera`).
* **Kullanıcı Arayüzü (UI):** `HUDGUI` üzerinden yönetilen dinamik ekran göstergeleri.

## 🚀 Kurulum ve Çalıştırma (Unity Projesi)
Oyunu modlamak, kodları incelemek veya projeyi derlemek için:
1. ZIP dosyasını indirin: [Tam Proje ZIP](https://github.com/KerimDemirkaynak/Ben10-Buyuk-Carpisma-Istanbul/releases/download/v1.0.0/Ben10_Tam_Proje.zip)
2. **Unity Hub** uygulamasını açın.
3. `Add` (Ekle) butonuna tıklayarak çıkardığınız projenin ana klasörünü seçin.
4. **Unity 2022.3.2f1** sürümü ile projeyi başlatın.

> ⚠️ **UYARI:** Orijinal 2012 sürümünde FPS limiti bulunmadığı için modern bilgisayarlarda donanımın aşırı ısınmasına yol açabiliyordu. Bu projeyi derlerken V-Sync veya Target Frame Rate ayarlarının açık olduğundan emin olun. Güçlü bir sistemde oynanması tavsiye edilir.

## 📥 İndirme Bağlantıları (Oynanabilir Sürüm)
Unity ile uğraşmadan direkt oynamak isteyenler için ölü sunucu doğrulaması kırılmış hazır sürümler:
* 📦 **GitHub Releases:** [v1.0.0 Oynanabilir Sürüm ZIP İndir](https://github.com/KerimDemirkaynak/Ben10-Buyuk-Carpisma-Istanbul/releases/download/v1.0.0/Ben10_Oynanabilir_Oyun.zip)
* ☁️ **Google Drive (Alternatif):** [Buradan İndir](https://drive.google.com/file/d/1e2cQtsZDvRdloZTwkxpCBolUKCr1YUEV/view?usp=sharing)
* 🏛️ **Internet Archive:** [Arşiv Bağlantısı](https://archive.org/download/ben-10-ua-buyuk-carpisma-istanbul_202607/Ben10%20UA%20B%C3%BCy%C3%BCk%20%C3%87arp%C4%B1%C5%9Fma%20Istanbul.zip)

## 🖼️ Wikia Bilgileri & Tüm Görseller
* [Kayıp Medya Wiki](https://kayipmedyawiki.fandom.com/tr/wiki/Ben_10_Ultimate_Alien:_B%C3%BCy%C3%BCk_%C3%87arp%C4%B1%C5%9Fma_%C4%B0stanbul_(Bulundu)) | [Ben 10 Fandom TR](https://ben10.fandom.com/tr/wiki/Ben_10_B%C3%BCy%C3%BCk_%C3%87arp%C4%B1%C5%9Fma:_%C4%B0stanbul) | [Ben 10 Fandom EN](https://ben10.fandom.com/wiki/Great_Collisions:_Istanbul)

## 🕵️‍♂️ Tarihçe ve Teşekkür
Bu oyun yıllarca internette bulunamayan bir kayıp medya (Lost Media) idi. Eski sunucular kapandığı için oyunun açılışındaki e-posta/şifre doğrulama ekranı geçilemiyordu. 
* Kapanıp duran eski bir bilgisayarın hard diskinden dosyaları son anda USB'ye aktararak bu projeyi gün yüzüne çıkaran **`rolexonar`**'a,
* `AcilisKontrol` scripti üzerindeki ölü sunucu doğrulamasını tersine mühendislikle yamalayarak (`PlayerPrefs` ile tüm karakterleri ve seviyeleri açarak) oyunu yeniden oynanabilir hale getiren **`TRNRip`**, **`Unique_Run2165`** ve `r/lostmediatr` topluluğuna teşekkürler.
