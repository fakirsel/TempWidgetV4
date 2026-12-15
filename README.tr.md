# TempWidgetV4

*Dil seçimi: [English](README.md) | **Türkçe***

Windows 10 ve Windows 11 estetiğine uyumlu, ultra hafif (**~3 MB**), kurulumsuz ve karanlık temalı **CPU / GPU / Disk / RAM masaüstü izleyicisi**.

> Windows 10/11'de hazır gömülü gelen `.NET Framework 4.8` üzerinde **tek bir ~3 MB `.exe`** olarak çalışır — **kurulum yok, harici `.dll` yok, `.NET` indirme gereksinimi yok.**

---

## Özellikler

* **~3 MB Tek Dosya (Portable):** `.NET Framework 4.8` + `Costura.Fody` ile V3'teki 182 MB boyutundan **3,00 MiB** seviyesine indirildi; hiçbir ek çalışma zamanı kurulumu gerektirmez.
* **Dinamik Termal Renk Modu (Varsayılan) + 3 Estetik Tema:** Sıcaklık ve RAM doluluğuna göre otomatik **Yeşil → Sarı → Kırmızı** renk geçişi, isteğe bağlı **kritik kırmızı çerçeve uyarısı** ve 3 sade estetik tema (*Turuncu & Yeşil*, *Buz Mavisi & Turuncu*, *Mavi & Mor*).
* **Mimari Bazlı Akıllı Termal Profiller:** İşlemci ve ekran kartı serisine göre otomatik sarı/kırmızı eşikleri belirler (AMD Ryzen AM5/X3D/AM4, Intel 6–14. nesil / Core Ultra, Laptop `+5°C` tolerans, NVIDIA RTX/GTX, AMD Radeon, Intel Arc, NVMe/SATA SSD, HDD); menüden `Otomatik`, `Serin` ve `Sıcak / Laptop` profilleri seçilebilir.
* **Modüler RAM & Disk Kartı (4 Yönlü Kenetleme + Tek Kart 4 Satır):**
  * Klasik `76×76` CPU/GPU karesini tek başına kullanabilir,
  * **RAM % ve En Sıcak Disk °C** modülünü **Altında, Üstünde, Sağında veya Solunda** konumlandırıp **Kompakt Kart (`76×46`)** veya **İkiz Kare (`76×76`)** stilini seçebilir,
  * Ya da `CPU / GPU / DSK / RAM` değerlerini sabit birim sütunuyla alt alta gösteren **Tek Kart 4 Satır (`76×88`)** moduna geçebilirsiniz.
* **Uyuyan HDD Koruması:** Windows `GetDevicePowerState` API'si ile uykudaki mekanik HDD'leri uyandırmadan yalnızca aktif diskleri okur; istenirse **Sadece SSD / NVMe izle** seçeneği açılabilir.
* **4 Köşeden Akıcı Ölçeklendirme (`1.0× – 2.0×`):** Herhangi bir köşeden sürükleyerek karşı köşeyi sabit tutup vektörel keskinlikle istediğiniz boyuta getirebilir, köşeye çift tıklayarak `1.0×` boyutuna dönebilirsiniz.
* **Özel Koyu Pencereler & Detay İpucu:** Standart `MessageBox` yerine `#12151C` + `Nunito` tasarımlı koyu PawnIO kurulum ve **Sensör & Profil Tanılama** pencereleri; fareyle üzerine gelince disk sıcaklıkları ve gerçek fiziksel RAM (`GlobalMemoryStatusEx`) bilgilerini gösteren 2 sütunlu yuvarlak koyu ipucu.
* **Tekleşmiş 11 Satır Koyu Menü & Çift Dil (`TR / EN`):** Hem widget'ta hem sistem tepsisinde birebir aynı kompakt koyu menü; sistem dilini otomatik algılar ve anında `Otomatik / English / Türkçe` geçişi sunar.
* **Otomatik & Manuel Oyun Kilidi + UAC'siz Otomatik Başlatma:** Tam ekran veya çerçevesiz tam ekran bir oyun açıldığında 1 saniye içinde otomatik tıklama geçirgen kilide geçer, Alt+Tab veya çıkışta normale döner (normal maksimize uygulamalarda tetiklenmez); manuel kilit için tepsi ikonuna çift tıklanabilir. Windows Görev Zamanlayıcı COM API (`Schedule.Service`) ile oturum açılışında UAC sormadan başlar.

---

## İndirme ve Kurulum

1. **[Releases](../../releases)** sayfasından **`TempWidgetV4.exe`** (~3 MB) dosyasını indirin.
2. İstediğiniz klasöre yerleştirip çift tıklayarak çalıştırın.
   * *İmzalanmamış bireysel bir uygulama olduğu için elle açılışta SmartScreen/UAC onayı isteyebilir. **Windows ile başlat** açıldığında oturum açılışında UAC sormadan sessizce başlar.*
3. İlk açılışta Microsoft imzalı **PawnIO** sürücüsü kurulu değilse gelen koyu kurulum penceresinde **Otomatik Kur** (`winget`) butonuna tıklayabilirsiniz.

> **Tam Ekran Oyun Notu:** WPF katmanı olduğu için **Çerçevesiz Pencere (Borderless Windowed)** oyunların üzerinde görünür; anti-cheat dostu kalmak için DirectX/Vulkan kancası kullanmaz.

---

## Kaynaktan Derleme

Gerekli araç: **.NET SDK** + **.NET Framework 4.8 Targeting Pack** (Windows x64)

```powershell
dotnet build .\TempWidgetV4\TempWidgetV4.csproj -c Release
```

`Costura.Fody` tüm yönetilen bağımlılıkları otomatik olarak `TempWidgetV4\bin\Release\net48\win-x64\TempWidgetV4.exe` tek dosyasına gömer (~3 MB).

Kapsamlı teknik dokümantasyon:
* [TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.md](TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.md)
* [TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.pdf](TempWidgetV4_Kapsamli_Proje_Dokumantasyonu.pdf)

---

## Kaldırma (Uninstall)

1. `TempWidgetV4.exe` dosyasını silin.
2. Menüden **Windows ile başlat** tikini kapatın (veya Görev Zamanlayıcı'dan `TempWidgetV4` görevini silin).
3. `%AppData%\TempWidgetV4` klasörünü silin.
4. *(İsteğe bağlı)* PawnIO sürücüsünü kaldırmak için yönetici terminalinde `winget uninstall namazso.PawnIO` çalıştırın.

---

## Üçüncü Parti Bileşenler ve Lisans

* Kaynak kodları **MIT Lisansı** altındadır ([LICENSE](LICENSE)).
* Donanım sensör okumaları için [LibreHardwareMonitorLib](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) (**MPL-2.0**) ve [PawnIO](https://pawnio.eu) kullanılır.
* Tek dosya paketleme için [Costura.Fody](https://github.com/Fody/Costura) (**MIT**) kullanılır.
* Arayüz yazı tipi olarak Google Fonts [Nunito](https://fonts.google.com/specimen/Nunito) (**SIL Open Font License**) kullanılmıştır.
