# Ben 10 Büyük Çarpışma İstanbul



"Ben 10 Büyük Çarpışma İstanbul", Unity motoru kullanılarak geliştirilmiş aksiyon ve macera türünde bir video oyunudur. Oyuncular, İstanbul sokaklarında geçen bu macerada farklı uzaylı formlarına dönüşerek düşmanlara karşı mücadele ederler.



## Proje Bilgileri

* **Geliştirici Şirket:** Proje Calide

* **Oyun Adı:** Ben 10 Büyük Çarpışma İstanbul

* **Oyun Motoru Sürümü:** Unity 2022.3.2f1

* **Hedef Platform:** Windows Standalone (64-bit)

* **Varsayılan Çözünürlük:** 1920x1080 (Full HD)



## Öne Çıkan Karakterler ve Mekanikler

Proje kaynak kodlarında yer alan bazı temel oynanış elementleri, karakterler ve yapay zeka sistemleri şunlardır:

* **Uzaylı Formları ve Sağlık Sistemleri:** Rath (RathHealth), Echo (EchoHealth) ve Humungousaur (HumunHealth) karakterlerine özel sağlık ve yetenek yönetimleri.

* **Savaş ve Proje mekanikleri:** Karakterlere özgü fırlatılabilir yetenekler (Fireball, RathProjectile, EchoProjectile, HumunProjectile).

* **Yapay Zeka ve Yönelim Sistemi:** Gelişmiş düşman takipleri ve sürü hareketleri için `UnitySteer` entegrasyonu (SteerForPursuit, SteerForCohesion, SteerForAlignment).

* **Kamera ve Kontroller:** Üçüncü şahıs bakış açısı için dinamik takip mekanizmaları (TalesThirdPersonController, MouseRotatedSpringCamera).



## Proje Yapısı

* `/Assets/Plugins`: Üçüncü parti kütüphaneler ve yardımcı eklentiler.

* `/Assets/Scripts/Assembly-CSharp`: Karakter mekanikleri, UI (HUDGUI), yapay zeka yönelim kodları ve oyun döngüsü yönetim senaryoları.

* `/ProjectSettings`: Projenin editör, grafik, oyuncu yapılandırmaları ve platform ayarları.



## Kurulum ve Çalıştırma

1. Bu depoyu bilgisayarınıza klonlayın veya zip olarak indirin.

2. **Unity Hub** uygulamasını açın.

3. "Add" butonuna tıklayarak projenin ana klasörünü seçin.

4. **Unity 2022.3.2f1** veya uyumlu bir editör sürümü ile projeyi başlatın.
