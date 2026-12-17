# TempWidgetV4 — Windows 10/11 Ultra Hafif CPU/GPU/Disk/RAM Widget'ı Kapsamlı Proje Dokümantasyonu

Bu doküman, **TempWidgetV4 (`v4.1.1`)** uygulamasının amacını, V3'ten V4'e yapılan mimari dönüşümü (`182 MB → 3,01 MiB`), tasarım kararlarını, eksiksiz kaynak kodlarını ve sıfırdan derleme/yayınlama adımlarını içerir.

---

## 1. Projenin Amacı ve V4 Temel Özellikleri

**TempWidgetV4**, Windows 10 ve Windows 11 estetiğine uyumlu, yalnızca **3,01 MiB** boyutunda, kurulumsuz, karanlık temalı ve modüler bir masaüstü donanım sıcaklık/bellek izleyicisidir.

* **3,01 MiB Tek Dosya (Sıfır Kurulum):** Windows 10/11'de yerleşik bulunan `.NET Framework 4.8` + `Costura.Fody` ile V3'teki `182 MB` boyutundan **60 kat küçültüldü**; ek `.NET` çalışma zamanı veya harici `.dll` gerektirmez.
* **Otomatik Tam Ekran Oyun Kilidi (`FullscreenDetector.cs`):** DirectX tam ekran ve çerçevesiz tam ekran (borderless) oyunları ~1 saniyede algılayarak widget'ı otomatik tıklama-geçirgen (click-through) moda alır; oyundan çıkıldığında kilidi kendiliğinden kaldırır. Ekranı kaplamış standart uygulamalar (Word, tarayıcı vb.) ve masaüstü hariç tutulur.
* **Dinamik Termal Renk Modu (Varsayılan) + 3 Estetik Tema:** Sıcaklık ve RAM doluluğuna göre otomatik **Yeşil → Sarı → Kırmızı** renk geçişi, isteğe bağlı **kritik kırmızı çerçeve uyarısı** ve 3 sade estetik tema (*Turuncu & Yeşil*, *Buz Mavisi & Turuncu*, *Mavi & Mor*).
* **Mimari Bazlı Akıllı Termal Profiller (`ThermalProfiles.cs`):** AMD Ryzen AM5/X3D/AM4, Intel 6–14. nesil / Core Ultra, Laptop `+5°C` tolerans, NVIDIA RTX/GTX, AMD Radeon, Intel Arc, NVMe/SATA SSD, HDD ve RAM % için otomatik eşik seçimi + `Otomatik / Serin / Sıcak (Laptop)` ön ayarları.
* **Modüler RAM & Disk Kartı (4 Yön × 2 Stil + Tek Kart 4 Satır):**
  * Klasik `76×76` (`CPU° / GPU°`) tek kart,
  * **Altında / Üstünde / Sağında / Solunda** kenetlenen **Kompakt Kart (`76×46` / `56×76`)** veya **İkiz Kare (`76×76`)**,
  * **Tek Kart 4 Satır (`76×88`):** `CPU / GPU / DSK / RAM` sabit birim sütunlu hizalamayla tek kartta.
* **Uyuyan HDD Koruması & Windows StorNVMe Yedeği (`DiskPowerHelper.cs`):** `GetDevicePowerState` ile uykudaki mekanik HDD'leri uyandırmadan yalnızca aktif diskleri okur; menüde **Sadece SSD / NVMe izle** filtresi bulunur. NVMe `Warning` / `Critical` eşik sensörleri dışlanır ve LibreHardwareMonitor `0 °C` döndürdüğünde Windows'un yerleşik `StorageDeviceTemperatureProperty` (`StorNVMe`) API'si ile canlı `Composite` sıcaklık otomatik okunur.
* **Kesin Fiziksel RAM Okuması:** Windows `GlobalMemoryStatusEx` API'si ile 0 ms'de Görev Yöneticisi ile birebir fiziksel RAM (GB ve %) okur.
* **4 Köşeden Akıcı Ölçeklendirme (`1.0× – 2.0×`):** Herhangi bir köşeden sürükleyerek karşı köşeyi sabit tutup vektörel keskinlikle boyutlandırma; köşeye çift tıkla `1.0×` sıfırlama.
* **Özel Koyu Pencereler & Yuvarlak Detay İpucu:** `#12151C` + `Nunito` tasarımlı özel koyu PawnIO kurulum ve **Sensör & Profil Tanılama** pencereleri, 2 sütunlu yuvarlak koyu fare ipucu.
* **11 Satırlık Kompakt Koyu Menü & Çift Dil (`TR / EN`):** Hem widget'ta hem tepside birebir aynı koyu menü ve anlık dil geçişi.

---

## 2. Mimari ve Klasör Yapısı

| Katman | Dosyalar | Görev |
| :--- | :--- | :--- |
| **Giriş & Tek Örnek** | `App.xaml`, `App.xaml.cs` | `Mutex` tek örnek koruması ve ana pencere açılışı |
| **Model** | `Models/WidgetSettings.cs` | `%AppData%\TempWidgetV4\settings.json` yerleşik JSON kalıcılığı |
| **Servisler** | `Services/HardwareMonitorService.cs`, `ThermalProfiles.cs`, `DiskPowerHelper.cs`, `FullscreenDetector.cs`, `PawnIoManager.cs`, `StartupTaskManager.cs`, `AppStrings.cs` | Donanım okuma, mimari profiller, uyuyan HDD kontrolü, tam ekran oyun algılama, PawnIO, COM Görev Zamanlayıcı ve TR/EN yerelleştirme |
| **Arayüz** | `MainWindow.xaml(.cs)`, `UI/DarkMenuRenderer.cs`, `UI/WidgetDialogs.cs` | Modüler kartlar, 4 köşe ölçeklendirme, 11 satır koyu menü ve özel koyu dialoglar |

```text
TempWidgetV4/
├── .gitignore
├── LICENSE
├── README.md
├── README.tr.md
├── TempWidgetV4.slnx
├── TempWidgetV4/
│   ├── Fonts/
│   │   ├── Nunito-Bold.ttf
│   │   └── Nunito-SemiBold.ttf
│   ├── Models/
│   │   └── WidgetSettings.cs
│   ├── Services/
│   │   ├── AppStrings.cs
│   │   ├── DiskPowerHelper.cs
│   │   ├── FullscreenDetector.cs
│   │   ├── HardwareMonitorService.cs
│   │   ├── PawnIoManager.cs
│   │   ├── StartupTaskManager.cs
│   │   └── ThermalProfiles.cs
│   ├── UI/
│   │   ├── DarkMenuRenderer.cs
│   │   └── WidgetDialogs.cs
│   ├── app.ico
│   ├── app.manifest
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── FodyWeavers.xml
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   └── TempWidgetV4.csproj
└── Publish/
    └── TempWidgetV4.exe
```

> **Font Notu:** Google Fonts `Nunito` arşivinin **`static/`** alt klasöründeki `Nunito-Bold.ttf` ve `Nunito-SemiBold.ttf` dosyaları `Fonts/` içine yerleştirilmelidir.

---

## 3. Tam Kaynak Kodları

### 3.1. `TempWidgetV4.slnx`
```xml
<Solution>
  <Project Path="TempWidgetV4/TempWidgetV4.csproj" />
</Solution>
```

### 3.2. `TempWidgetV4/TempWidgetV4.csproj`
```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net48</TargetFramework>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <LangVersion>12.0</LangVersion>
    <Nullable>enable</Nullable>
    <UseWPF>true</UseWPF>
    <UseWindowsForms>true</UseWindowsForms>
    <ApplicationManifest>app.manifest</ApplicationManifest>
    <ApplicationIcon>app.ico</ApplicationIcon>
    <AssemblyName>TempWidgetV4</AssemblyName>
    <RootNamespace>TempWidgetV4</RootNamespace>
    <Version>4.1.1</Version>
    <SatelliteResourceLanguages>en</SatelliteResourceLanguages>
  </PropertyGroup>

  <PropertyGroup Condition="'$(Configuration)' == 'Release'">
    <DebugType>none</DebugType>
    <DebugSymbols>false</DebugSymbols>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="Microsoft.CSharp" />
    <Reference Include="System.Runtime.Serialization" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="LibreHardwareMonitorLib" Version="0.9.7-pre794" />
    <PackageReference Include="Costura.Fody" Version="6.0.0" PrivateAssets="all" />
    <PackageReference Include="Fody" Version="6.9.2" PrivateAssets="all" />
  </ItemGroup>

  <ItemGroup>
    <None Remove="Fonts\Nunito-Bold.ttf" />
    <None Remove="Fonts\Nunito-SemiBold.ttf" />
    <Resource Include="Fonts\Nunito-Bold.ttf" />
    <Resource Include="Fonts\Nunito-SemiBold.ttf" />
  </ItemGroup>

</Project>
```

### 3.3. `TempWidgetV4/FodyWeavers.xml`
```xml
<Weavers xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:noNamespaceSchemaLocation="FodyWeavers.xsd">
  <Costura IncludeDebugSymbols="false" />
</Weavers>
```

### 3.4. `TempWidgetV4/app.manifest`
```xml
<?xml version="1.0" encoding="utf-8"?>
<assembly manifestVersion="1.0" xmlns="urn:schemas-microsoft-com:asm.v1">
  <assemblyIdentity version="4.1.1.0" name="TempWidgetV4.app"/>
  <trustInfo xmlns="urn:schemas-microsoft-com:asm.v2">
    <security>
      <requestedPrivileges xmlns="urn:schemas-microsoft-com:asm.v3">
        <requestedExecutionLevel level="requireAdministrator" uiAccess="false" />
      </requestedPrivileges>
    </security>
  </trustInfo>
  <compatibility xmlns="urn:schemas-microsoft-com:compatibility.v1">
    <application>
      <!-- Windows 10 ve Windows 11 desteği -->
      <supportedOS Id="{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}" />
    </application>
  </compatibility>
</assembly>
```

### 3.5. `TempWidgetV4/App.xaml`
```xml
<Application x:Class="TempWidgetV4.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Application.Resources>
    </Application.Resources>
</Application>
```

### 3.6. `TempWidgetV4/App.xaml.cs`
```csharp
using System.Threading;
using System.Windows;

namespace TempWidgetV4
{
    public partial class App : Application
    {
        private const string SingleInstanceMutexName = @"Local\TempWidgetV4_SingleInstance";
        private Mutex? singleInstanceMutex;
        private bool ownsMutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            // Aynı anda yalnızca tek bir TempWidgetV4 örneğinin çalışmasını sağlar.
            singleInstanceMutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out ownsMutex);
            if (!ownsMutex)
            {
                singleInstanceMutex.Dispose();
                singleInstanceMutex = null;
                Shutdown();
                return;
            }

            base.OnStartup(e);

            var mainWindow = new MainWindow();
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (singleInstanceMutex != null)
            {
                if (ownsMutex)
                {
                    try
                    {
                        singleInstanceMutex.ReleaseMutex();
                    }
                    catch
                    {
                        // Çıkışta mutex bırakma hatasını yoksay.
                    }
                }

                singleInstanceMutex.Dispose();
                singleInstanceMutex = null;
            }

            base.OnExit(e);
        }
    }
}
```

### 3.7. `TempWidgetV4/Models/WidgetSettings.cs`
```csharp
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;

namespace TempWidgetV4.Models
{
    /// <summary>
    /// Kullanıcı tercihlerini %AppData%\TempWidgetV4\settings.json dosyasında saklar.
    /// </summary>
    [DataContract]
    public sealed class WidgetSettings
    {
        [DataMember] public double? Left { get; set; }
        [DataMember] public double? Top { get; set; }
        [DataMember] public double NormalOpacity { get; set; } = 0.45;
        [DataMember] public bool Topmost { get; set; } = true;
        [DataMember] public bool HoverEnabled { get; set; } = true;
        [DataMember] public bool ClickThrough { get; set; } = false;
        [DataMember] public bool? AutoGameLock { get; set; } = true;

        // Varsayılan tema: Sıcaklığa göre dinamik (Yeşil / Sarı / Kırmızı)
        [DataMember] public string ColorTheme { get; set; } = "Dynamic";
        [DataMember] public bool CriticalBorderAlert { get; set; } = true;

        // Termal profil modu: Auto | Cool | Hot
        [DataMember] public string ThermalProfileMode { get; set; } = "Auto";

        // 2. Modül (RAM & Disk) konumu: Off | Bottom | Top | Right | Left
        [DataMember] public string SecondaryPosition { get; set; } = "Off";

        // 2. Modül görsel stili: Compact | Twin
        [DataMember] public string SecondaryStyle { get; set; } = "Compact";

        // Yalnızca SSD / NVMe izleme (mekanik HDD'leri tamamen dışarıda bırakmak isteyenler için)
        [DataMember] public bool SsdNvmeOnly { get; set; } = false;

        [DataMember] public bool SuppressPawnIoPrompt { get; set; } = false;
        [DataMember] public string Language { get; set; } = "Auto";
        [DataMember] public double Scale { get; set; } = 1.0;

        private static string SettingsPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TempWidgetV4",
            "settings.json");

        public static WidgetSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    byte[] bytes = File.ReadAllBytes(SettingsPath);
                    using var ms = new MemoryStream(bytes);
                    var serializer = new DataContractJsonSerializer(typeof(WidgetSettings));
                    var loaded = serializer.ReadObject(ms) as WidgetSettings;
                    if (loaded != null)
                        return loaded;
                }
            }
            catch
            {
                // Bozuk veya okunamayan ayar dosyasında varsayılanlara dön.
            }

            return new WidgetSettings();
        }

        public void Save()
        {
            try
            {
                string? dir = Path.GetDirectoryName(SettingsPath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                using var ms = new MemoryStream();
                using (var writer = JsonReaderWriterFactory.CreateJsonWriter(ms, Encoding.UTF8, ownsStream: false, indent: true, indentChars: "  "))
                {
                    var serializer = new DataContractJsonSerializer(typeof(WidgetSettings));
                    serializer.WriteObject(writer, this);
                    writer.Flush();
                }

                File.WriteAllBytes(SettingsPath, ms.ToArray());
            }
            catch
            {
                // Yazma hatasını sessizce yoksay.
            }
        }
    }
}
```

### 3.8. `TempWidgetV4/Services/AppStrings.cs`
```csharp
using System;
using System.Globalization;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Uygulamanın tamamı için merkezi İngilizce / Türkçe yerelleştirme metinleri.
    /// </summary>
    public sealed class AppStrings
    {
        public bool IsTurkish { get; }

        private AppStrings(bool isTurkish)
        {
            IsTurkish = isTurkish;
        }

        public static string NormalizeLanguageSetting(string? setting)
        {
            if (string.Equals(setting, "tr", StringComparison.OrdinalIgnoreCase))
                return "tr";

            if (string.Equals(setting, "en", StringComparison.OrdinalIgnoreCase))
                return "en";

            return "Auto";
        }

        public static AppStrings FromSetting(string? languageSetting)
        {
            string normalized = NormalizeLanguageSetting(languageSetting);
            bool isTr;
            if (normalized == "tr")
                isTr = true;
            else if (normalized == "en")
                isTr = false;
            else
                isTr = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("tr", StringComparison.OrdinalIgnoreCase);

            return new AppStrings(isTr);
        }

        // Ana menü (11 satır dengeli yapı)
        public string MenuTopmost => IsTurkish ? "Her şeyin üzerinde göster" : "Always on top";
        public string MenuClickThrough => IsTurkish ? "Oyun kilidi (tıklama geçirgen)" : "Game lock (click-through)";
        public string MenuAutoGameLock => IsTurkish ? "Otomatik oyun kilidi (tam ekranda)" : "Auto game lock (fullscreen)";
        public string MenuStartWithWindows => IsTurkish ? "Windows ile başlat" : "Start with Windows";
        public string MenuHover => IsTurkish ? "Fareyle üzerine gelince belirginleş" : "Brighten on mouse hover";
        public string MenuOpacity => IsTurkish ? "Normal opaklık" : "Normal opacity";
        public string MenuColorAndAlerts => IsTurkish ? "Renk & Uyarı" : "Color & Alerts";
        public string MenuSecondaryModule => IsTurkish ? "RAM & Disk modülü" : "RAM & Disk module";
        public string MenuLanguage => IsTurkish ? "Dil / Language" : "Language / Dil";
        public string MenuResetPosition => IsTurkish ? "Konumu sıfırla" : "Reset position";
        public string MenuDiagnostics => IsTurkish ? "Sensör & profil tanılama" : "Sensor & profile diagnostics";
        public string MenuExit => IsTurkish ? "Çıkış" : "Exit";

        // Renk & Uyarı alt menüsü (Dinamik + 3 sade estetik tema)
        public string GetThemeLabel(string themeKey)
        {
            if (string.Equals(themeKey, "Dynamic", StringComparison.OrdinalIgnoreCase))
                return IsTurkish ? "Dinamik (Yeşil / Sarı / Kırmızı)" : "Dynamic (Green / Amber / Red)";
            if (string.Equals(themeKey, "OrangeGreen", StringComparison.OrdinalIgnoreCase))
                return IsTurkish ? "Turuncu & Yeşil" : "Orange & Green";
            if (string.Equals(themeKey, "BlueOrange", StringComparison.OrdinalIgnoreCase))
                return IsTurkish ? "Buz Mavisi & Turuncu" : "Ice Blue & Orange";
            if (string.Equals(themeKey, "BluePurple", StringComparison.OrdinalIgnoreCase))
                return IsTurkish ? "Mavi & Mor (Klasik)" : "Blue & Purple (Classic)";
            return themeKey;
        }

        public string MenuCriticalBorderAlert => IsTurkish
            ? "Kritik sıcaklıkta çerçeve uyarısı"
            : "Critical red border alert";

        public string MenuProfileHeader => IsTurkish ? "Termal Eşik Profili" : "Thermal Threshold Profile";
        public string MenuProfileAuto(string archHint) => IsTurkish
            ? $"Otomatik ({archHint})"
            : $"Auto ({archHint})";
        public string MenuProfileCool => IsTurkish
            ? "Serin (CPU 82° / GPU 78°)"
            : "Cool (CPU 82° / GPU 78°)";
        public string MenuProfileHot => IsTurkish
            ? "Sıcak / Laptop (CPU 95° / GPU 86°)"
            : "Hot / Laptop (CPU 95° / GPU 86°)";

        // RAM & Disk modülü alt menüsü
        public string MenuPositionHeader => IsTurkish ? "Konum & Düzen" : "Position & Layout";
        public string MenuPosOff => IsTurkish ? "Kapalı (Yalnızca CPU & GPU)" : "Off (CPU & GPU only)";
        public string MenuPosUnified => IsTurkish ? "Tek Kart 4 Satır (76×88)" : "Single Card 4-Row (76×88)";
        public string MenuPosBottom => IsTurkish ? "Altında (Dikey)" : "Below (Vertical)";
        public string MenuPosTop => IsTurkish ? "Üstünde (Dikey)" : "Above (Vertical)";
        public string MenuPosRight => IsTurkish ? "Sağında (Yatay)" : "Right (Horizontal)";
        public string MenuPosLeft => IsTurkish ? "Solunda (Yatay)" : "Left (Horizontal)";

        public string MenuStyleHeader => IsTurkish ? "Stil" : "Style";
        public string MenuStyleCompact => IsTurkish ? "Kompakt Kart (76×46)" : "Compact Card (76×46)";
        public string MenuStyleTwin => IsTurkish ? "İkiz Kare (76×76)" : "Twin Square (76×76)";
        public string MenuSsdNvmeOnly => IsTurkish ? "Sadece SSD / NVMe izle" : "SSD / NVMe only";

        // Dil seçenekleri
        public string MenuLanguageAuto => IsTurkish ? "Otomatik (Sistem)" : "Auto (System)";
        public string MenuLanguageEnglish => "English";
        public string MenuLanguageTurkish => "Türkçe";

        public string FormatOpacityOption(int bgPct, int textPct)
        {
            if (bgPct >= 100)
                return IsTurkish ? "%100" : "100%";

            return IsTurkish
                ? $"%{bgPct} (Yazı %{textPct})"
                : $"{bgPct}% (Text {textPct}%)";
        }

        // Sistem tepsisi ipuçları
        public string TrayTooltipLocked => IsTurkish
            ? "TempWidgetV4 (Kilitli - açmak için çift tıkla)"
            : "TempWidgetV4 (Locked - double-click to unlock)";

        public string TrayTooltipAutoLocked => IsTurkish
            ? "TempWidgetV4 (Otomatik oyun kilidi aktif)"
            : "TempWidgetV4 (Auto game lock active)";

        public string TrayTooltipUnlocked => IsTurkish
            ? "TempWidgetV4 (Kilitlemek için çift tıkla)"
            : "TempWidgetV4 (Double-click to lock)";

        // Özel Koyu PawnIO Dialog metinleri
        public string PawnIoDialogTitle => IsTurkish
            ? "TempWidgetV4 — PawnIO Sürücüsü Gerekli"
            : "TempWidgetV4 — PawnIO Driver Required";

        public string PawnIoIntro => IsTurkish
            ? "İşlemci (CPU) sıcaklık sensörlerini okuyabilmek için ücretsiz ve Microsoft imzalı PawnIO sürücüsü gerekiyor."
            : "The free, Microsoft-signed PawnIO driver is required to read CPU temperature sensors.";

        public string PawnIoBullet1 => IsTurkish
            ? "Oyun anti-cheat sistemleriyle ve Windows Defender ile uyumludur."
            : "Compatible with game anti-cheat systems and Windows Defender.";

        public string PawnIoBullet2 => IsTurkish
            ? "winget üzerinden tek tıkla otomatik kurulur."
            : "Installs automatically with one click via winget.";

        public string PawnIoDontAskAgain => IsTurkish
            ? "Bir daha sorma (yalnızca GPU / RAM izle)"
            : "Don't ask again (monitor GPU / RAM only)";

        public string PawnIoBtnInstall => IsTurkish ? "Otomatik Kur" : "Install Automatically";
        public string PawnIoBtnSkip => IsTurkish ? "Şimdilik Geç" : "Skip for Now";

        public string PawnIoInstalledTitle => IsTurkish
            ? "TempWidgetV4 — Kurulum Tamamlandı"
            : "TempWidgetV4 — Installation Complete";

        public string PawnIoInstalledMessage => IsTurkish
            ? "PawnIO sürücüsü başarıyla kuruldu.\n\nCPU sıcaklığı birkaç saniye içinde görünmezse uygulamayı kapatıp tekrar açın veya bilgisayarı yeniden başlatın."
            : "The PawnIO driver was installed successfully.\n\nIf the CPU temperature does not appear within a few seconds, restart the app or reboot your PC.";

        public string PawnIoManualTitle => IsTurkish
            ? "TempWidgetV4 — Manuel Kurulum Gerekli"
            : "TempWidgetV4 — Manual Installation Required";

        public string PawnIoManualMessage => IsTurkish
            ? "Otomatik kurulum tamamlanamadı (bu bilgisayarda winget bulunmuyor veya engellenmiş olabilir).\n\nResmi PawnIO indirme sayfası tarayıcıda açılsın mı?"
            : "Automatic installation could not be completed (winget may be unavailable or restricted on this PC).\n\nWould you like to open the official PawnIO download page in your browser?";

        public string ButtonOpenSite => IsTurkish ? "Sayfayı Aç" : "Open Website";

        // Görev Zamanlayıcı metinleri
        public string StartupTaskDescription => IsTurkish
            ? "TempWidgetV4 otomatik başlatma"
            : "TempWidgetV4 automatic startup";

        public string StartupDialogTitle => IsTurkish
            ? "TempWidgetV4 — Otomatik Başlatma"
            : "TempWidgetV4 — Startup with Windows";

        public string StartupEnableFailed => IsTurkish
            ? "Windows ile otomatik başlatma görevi oluşturulamadı."
            : "Failed to create the startup task in Windows Task Scheduler.";

        public string StartupDisableFailed => IsTurkish
            ? "Windows ile otomatik başlatma görevi kaldırılamadı."
            : "Failed to remove the startup task from Windows Task Scheduler.";

        // Sensör & Profil Tanılama penceresi metinleri
        public string DiagnosticsWindowTitle => IsTurkish
            ? "TempWidgetV4 — Sensör & Termal Profil Tanılama"
            : "TempWidgetV4 — Sensor & Thermal Profile Diagnostics";

        public string DiagnosticsCpuProfileLabel => IsTurkish ? "Algılanan CPU Profili" : "Detected CPU Profile";
        public string DiagnosticsGpuProfileLabel => IsTurkish ? "Algılanan GPU Profili" : "Detected GPU Profile";
        public string DiagnosticsWarnShort => IsTurkish ? "Sarı" : "Amber";
        public string DiagnosticsCritShort => IsTurkish ? "Kırmızı" : "Red";
        public string DiagnosticsSelectedCpu => IsTurkish ? "Seçili CPU" : "Selected CPU";
        public string DiagnosticsSelectedGpu => IsTurkish ? "Seçili GPU" : "Selected GPU";
        public string DiagnosticsSelectedRam => IsTurkish ? "Seçili RAM" : "Selected RAM";
        public string DiagnosticsActiveDisks => IsTurkish ? "Diskler" : "Drives";
        public string DiagnosticsDiskSleeping => IsTurkish ? "Uykuda (uyandırılmadı)" : "Sleeping (not woken)";
        public string DiagnosticsDiskFiltered => IsTurkish ? "Filtrelendi (HDD)" : "Filtered (HDD)";
        public string DiagnosticsDiskActive => IsTurkish ? "Aktif" : "Active";
        public string DiagnosticsModuleOff => IsTurkish ? "2. Modül kapalı (okunmuyor)" : "2nd module off (not polled)";
        public string DiagnosticsNotFound => IsTurkish ? "Bulunamadı" : "Not found";
        public string DiagnosticsHardwareLabel => IsTurkish ? "DONANIM" : "HARDWARE";
        public string DiagnosticsTypeLabel => IsTurkish ? "TÜR" : "TYPE";
        public string DiagnosticsNoTempForHardware => IsTurkish
            ? "  (Sıcaklık sensörü bulunamadı)"
            : "  (No temperature sensors found)";

        public string TooltipHottestDisk => IsTurkish ? "En sıcak disk" : "Hottest drive";
        public string TooltipSleepingSuffix => IsTurkish ? "(uykuda)" : "(sleeping)";

        public string ButtonOk => IsTurkish ? "Tamam" : "OK";
        public string ButtonCopy => IsTurkish ? "Panoya Kopyala" : "Copy to Clipboard";
        public string ButtonCopied => IsTurkish ? "Kopyalandı" : "Copied";
        public string ButtonClose => IsTurkish ? "Kapat" : "Close";
    }
}
```

### 3.9. `TempWidgetV4/Services/ThermalProfiles.cs`
```csharp
using System;
using System.Text.RegularExpressions;

namespace TempWidgetV4.Services
{
    public enum ThermalLevel
    {
        Normal,
        Warning,
        Critical
    }

    public enum DiskKind
    {
        Nvme,
        Ssd,
        Hdd
    }

    /// <summary>
    /// Bir donanım bileşeni için belirlenmiş sarı (dikkat) ve kırmızı (kritik) sıcaklık eşikleri.
    /// </summary>
    public sealed class ThermalProfile
    {
        public string ProfileName { get; }
        public double WarnTemp { get; }
        public double CriticalTemp { get; }

        public ThermalProfile(string profileName, double warnTemp, double criticalTemp)
        {
            ProfileName = profileName;
            WarnTemp = warnTemp;
            CriticalTemp = criticalTemp;
        }

        public ThermalLevel Evaluate(double value)
        {
            if (value >= CriticalTemp)
                return ThermalLevel.Critical;
            if (value >= WarnTemp)
                return ThermalLevel.Warning;
            return ThermalLevel.Normal;
        }
    }

    /// <summary>
    /// Son 10 yılın CPU, GPU, SSD/NVMe, HDD ve RAM mimarilerine göre hafif kural tabanlı termal profil motoru.
    /// </summary>
    public static class ThermalProfiles
    {
        public static readonly ThermalProfile RamUsageProfile = new ThermalProfile("RAM (%)", 75, 90);
        public static readonly ThermalProfile NvmeProfile = new ThermalProfile("NVMe SSD", 58, 70);
        public static readonly ThermalProfile SataSsdProfile = new ThermalProfile("SATA SSD", 50, 62);
        public static readonly ThermalProfile HddProfile = new ThermalProfile("HDD", 42, 50);

        public static ThermalProfile GetDiskProfile(DiskKind kind)
        {
            if (kind == DiskKind.Nvme) return NvmeProfile;
            if (kind == DiskKind.Ssd) return SataSsdProfile;
            return HddProfile;
        }

        public static ThermalProfile ResolveCpuProfile(string? hardwareName, string profileMode)
        {
            if (string.Equals(profileMode, "Cool", StringComparison.OrdinalIgnoreCase))
                return new ThermalProfile("Cool Preset", 70, 82);

            if (string.Equals(profileMode, "Hot", StringComparison.OrdinalIgnoreCase))
                return new ThermalProfile("Hot / Laptop Preset", 82, 95);

            string name = hardwareName ?? string.Empty;
            bool isLaptop = IsLaptopCpuName(name);
            int laptopOffset = isLaptop ? 5 : 0;

            // AMD Ryzen ailesi
            if (ContainsIgnoreCase(name, "Ryzen"))
            {
                bool isX3d = ContainsIgnoreCase(name, "X3D");
                var match = Regex.Match(name, @"\b([1-9])\d{3}\b");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int series))
                {
                    // Ryzen 7000 / 8000 / 9000 (AM5 - Zen 4/5) tasarım gereği sıcak çalışır
                    if (series >= 7)
                    {
                        if (isX3d)
                            return new ThermalProfile("AMD Ryzen AM5 X3D", 76 + laptopOffset, 86 + laptopOffset);
                        return new ThermalProfile(isLaptop ? "AMD Ryzen 7000+ Mobile" : "AMD Ryzen 7000/9000 (AM5)", 80 + laptopOffset, 92 + laptopOffset);
                    }

                    // Ryzen 1000-6000 (AM4 / Mobil)
                    if (isX3d)
                        return new ThermalProfile("AMD Ryzen AM4 X3D", 74 + laptopOffset, 84 + laptopOffset);
                    return new ThermalProfile(isLaptop ? "AMD Ryzen Mobile" : "AMD Ryzen 1000-5000 (AM4)", 75 + laptopOffset, 86 + laptopOffset);
                }

                return new ThermalProfile("AMD Ryzen", 75 + laptopOffset, 87 + laptopOffset);
            }

            // Intel Core Ultra (Arrow Lake / Meteor Lake / Lunar Lake)
            if (ContainsIgnoreCase(name, "Core Ultra") || ContainsIgnoreCase(name, "Core(TM) Ultra"))
            {
                return new ThermalProfile(isLaptop ? "Intel Core Ultra Mobile" : "Intel Core Ultra", 80 + laptopOffset, 92 + laptopOffset);
            }

            // Intel Core i3/i5/i7/i9 nesil tespiti
            if (ContainsIgnoreCase(name, "Intel") && ContainsIgnoreCase(name, "Core"))
            {
                var genMatch = Regex.Match(name, @"i[3579]-(\d{2})\d{3}", RegexOptions.IgnoreCase);
                if (genMatch.Success && int.TryParse(genMatch.Groups[1].Value, out int gen))
                {
                    if (gen >= 12)
                        return new ThermalProfile(isLaptop ? $"Intel {gen}th Gen Mobile" : $"Intel {gen}th Gen Core", 80 + laptopOffset, 92 + laptopOffset);
                    return new ThermalProfile(isLaptop ? $"Intel {gen}th Gen Mobile" : $"Intel {gen}th Gen Core", 75 + laptopOffset, 86 + laptopOffset);
                }

                // 6-9. nesil 4 haneli modeller (ör. i7-8700K)
                if (Regex.IsMatch(name, @"i[3579]-[6-9]\d{3}", RegexOptions.IgnoreCase))
                    return new ThermalProfile(isLaptop ? "Intel Core Mobile" : "Intel Core 6-9th Gen", 75 + laptopOffset, 86 + laptopOffset);

                return new ThermalProfile("Intel Core", 76 + laptopOffset, 88 + laptopOffset);
            }

            return new ThermalProfile("Generic CPU", 72 + laptopOffset, 85 + laptopOffset);
        }

        public static ThermalProfile ResolveGpuProfile(string? hardwareName, string profileMode)
        {
            if (string.Equals(profileMode, "Cool", StringComparison.OrdinalIgnoreCase))
                return new ThermalProfile("Cool Preset", 68, 78);

            if (string.Equals(profileMode, "Hot", StringComparison.OrdinalIgnoreCase))
                return new ThermalProfile("Hot / Laptop Preset", 78, 86);

            string name = hardwareName ?? string.Empty;
            bool isLaptop = ContainsIgnoreCase(name, "Laptop") || ContainsIgnoreCase(name, "Mobile") || ContainsIgnoreCase(name, "Max-Q");
            int offset = isLaptop ? 3 : 0;

            if (ContainsIgnoreCase(name, "NVIDIA") || ContainsIgnoreCase(name, "RTX") || ContainsIgnoreCase(name, "GTX"))
                return new ThermalProfile(isLaptop ? "NVIDIA GeForce Laptop" : "NVIDIA GeForce", 74 + offset, 83 + offset);

            if (ContainsIgnoreCase(name, "Radeon") || ContainsIgnoreCase(name, "AMD"))
                return new ThermalProfile(isLaptop ? "AMD Radeon Mobile" : "AMD Radeon", 75 + offset, 85 + offset);

            if (ContainsIgnoreCase(name, "Intel") || ContainsIgnoreCase(name, "Arc"))
                return new ThermalProfile("Intel Arc / Graphics", 75 + offset, 85 + offset);

            return new ThermalProfile("Generic GPU", 72 + offset, 83 + offset);
        }

        private static bool IsLaptopCpuName(string name)
        {
            // H, HX, HS, HK, U, P, G7 gibi mobil işlemci son eklerini yakala
            return Regex.IsMatch(name, @"\d{3,5}(HX|HS|HK|H|U|P|Y|G[147])\b", RegexOptions.IgnoreCase) ||
                   ContainsIgnoreCase(name, "Mobile") ||
                   ContainsIgnoreCase(name, "Laptop");
        }

        private static bool ContainsIgnoreCase(string source, string value)
        {
            return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
```

### 3.10. `TempWidgetV4/Services/DiskPowerHelper.cs`
```csharp
using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using LibreHardwareMonitor.Hardware;
using Microsoft.Win32.SafeHandles;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Fiziksel disk türünü (NVMe / SSD / HDD) algılar, uyuyan mekanik HDD'leri
    /// uyandırmadan (GetDevicePowerState ile) güç durumlarını kontrol eder ve
    /// LibreHardwareMonitor'un 0°C döndürdüğü NVMe diskler için Windows'un yerleşik
    /// StorageDeviceTemperatureProperty (StorNVMe) sıcaklık okumasını sağlar.
    /// </summary>
    public static class DiskPowerHelper
    {
        private const uint FileShareRead = 0x00000001;
        private const uint FileShareWrite = 0x00000002;
        private const uint OpenExisting = 3;
        private const uint IoctlStorageQueryProperty = 0x002D1400;
        private const uint StorageDeviceProperty = 0;
        private const uint StorageDeviceTemperatureProperty = 52;
        private const int MaxPhysicalDrivesToScan = 16;

        // Disk model adına göre eşleştirilmiş PhysicalDrive indeks önbelleği
        private static readonly ConcurrentDictionary<string, int> DriveIndexCache =
            new ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public static DiskKind ClassifyDisk(IHardware storageHardware)
        {
            string id = storageHardware.Identifier?.ToString() ?? string.Empty;
            string name = storageHardware.Name ?? string.Empty;

            if (id.IndexOf("/nvme", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("NVMe", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return DiskKind.Nvme;
            }

            if (name.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("Solid State", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("M.2", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("EVO", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (name.IndexOf("PRO", StringComparison.OrdinalIgnoreCase) >= 0 &&
                 name.IndexOf("Samsung", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return DiskKind.Ssd;
            }

            return DiskKind.Hdd;
        }

        public static int? TryExtractDriveIndex(IHardware storageHardware)
        {
            string id = storageHardware.Identifier?.ToString() ?? string.Empty;
            var match = Regex.Match(id, @"/(\d+)$");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int idx))
                return idx;

            return null;
        }

        /// <summary>
        /// Donanım adına göre gerçek Windows PhysicalDrive indeksini bulur.
        /// Önce model adıyla eşleştirir; bulunamazsa kimlik sonundaki sayıya düşer.
        /// </summary>
        public static int? ResolvePhysicalDriveIndex(IHardware storageHardware)
        {
            string hwName = NormalizeModelName(storageHardware.Name);
            if (!string.IsNullOrEmpty(hwName))
            {
                if (DriveIndexCache.TryGetValue(hwName, out int cachedIdx) &&
                    MatchesPhysicalDriveModel(cachedIdx, hwName))
                {
                    return cachedIdx;
                }

                for (int i = 0; i < MaxPhysicalDrivesToScan; i++)
                {
                    if (MatchesPhysicalDriveModel(i, hwName))
                    {
                        DriveIndexCache[hwName] = i;
                        return i;
                    }
                }
            }

            return TryExtractDriveIndex(storageHardware);
        }

        /// <summary>
        /// Belirtilen fiziksel diskin şu an uyanık (D0 aktif) olup olmadığını diski uyandırmadan kontrol eder.
        /// </summary>
        public static bool IsPhysicalDriveAwake(int driveIndex)
        {
            try
            {
                string devicePath = $@"\\.\PhysicalDrive{driveIndex}";
                // Erişim bayrağı 0 (sıfır) olduğu için diske I/O göndermez ve uyuyan HDD'yi uyandırmaz.
                using SafeFileHandle handle = CreateFile(
                    devicePath,
                    0,
                    FileShareRead | FileShareWrite,
                    IntPtr.Zero,
                    OpenExisting,
                    0,
                    IntPtr.Zero);

                if (handle.IsInvalid)
                    return true;

                if (GetDevicePowerState(handle, out bool isOn))
                    return isOn;
            }
            catch
            {
                // Güç durumu okunamazsa diskin aktif olduğunu varsay.
            }

            return true;
        }

        /// <summary>
        /// Windows'un yerleşik StorNVMe/StorageDeviceTemperatureProperty (PropertyId=52) API'si
        /// üzerinden diskin anlık Composite sıcaklığını (°C) okur.
        /// LibreHardwareMonitor 0°C döndüğünde HWiNFO ile çakışmadan güvenilir yedek olarak kullanılır.
        /// </summary>
        public static float? TryReadWindowsDeviceTemperature(IHardware storageHardware)
        {
            int? driveIndex = ResolvePhysicalDriveIndex(storageHardware);
            if (!driveIndex.HasValue)
                return null;

            return TryReadWindowsDeviceTemperatureByIndex(driveIndex.Value);
        }

        public static float? TryReadWindowsDeviceTemperatureByIndex(int driveIndex)
        {
            try
            {
                string devicePath = $@"\\.\PhysicalDrive{driveIndex}";
                using SafeFileHandle handle = CreateFile(
                    devicePath,
                    0,
                    FileShareRead | FileShareWrite,
                    IntPtr.Zero,
                    OpenExisting,
                    0,
                    IntPtr.Zero);

                if (handle.IsInvalid)
                    return null;

                var query = new StoragePropertyQuery
                {
                    PropertyId = StorageDeviceTemperatureProperty,
                    QueryType = 0
                };

                byte[] buffer = new byte[1024];
                if (!DeviceIoControl(
                        handle,
                        IoctlStorageQueryProperty,
                        ref query,
                        (uint)Marshal.SizeOf(typeof(StoragePropertyQuery)),
                        buffer,
                        (uint)buffer.Length,
                        out uint bytesReturned,
                        IntPtr.Zero))
                {
                    return null;
                }

                // STORAGE_TEMPERATURE_DATA_DESCRIPTOR başlığı 24 bayttır; her sensör kaydı 16 bayttır.
                if (bytesReturned < 24)
                    return null;

                ushort infoCount = BitConverter.ToUInt16(buffer, 12);
                if (infoCount == 0)
                    return null;

                float? firstValidTemp = null;
                int offset = 24;
                for (int i = 0; i < infoCount && offset + 16 <= bytesReturned; i++)
                {
                    ushort sensorIndex = BitConverter.ToUInt16(buffer, offset);
                    short tempCelsius = BitConverter.ToInt16(buffer, offset + 2);

                    if (tempCelsius > 0 && tempCelsius < 120)
                    {
                        // Index 0, NVMe standardındaki ana Bileşik (Composite) sıcaklıktır.
                        if (sensorIndex == 0)
                            return tempCelsius;

                        if (!firstValidTemp.HasValue)
                            firstValidTemp = tempCelsius;
                    }

                    offset += 16;
                }

                return firstValidTemp;
            }
            catch
            {
                return null;
            }
        }

        private static bool MatchesPhysicalDriveModel(int driveIndex, string normalizedHwName)
        {
            string? model = TryQueryDriveModel(driveIndex);
            if (string.IsNullOrEmpty(model))
                return false;

            string normalizedModel = NormalizeModelName(model!);
            if (string.IsNullOrEmpty(normalizedModel))
                return false;

            return string.Equals(normalizedModel, normalizedHwName, StringComparison.OrdinalIgnoreCase) ||
                   normalizedModel.IndexOf(normalizedHwName, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   normalizedHwName.IndexOf(normalizedModel, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string? TryQueryDriveModel(int driveIndex)
        {
            try
            {
                string devicePath = $@"\\.\PhysicalDrive{driveIndex}";
                // Erişim bayrağı 0 olduğu için yalnızca çekirdek önbelleğindeki model adını okur, HDD'yi uyandırmaz.
                using SafeFileHandle handle = CreateFile(
                    devicePath,
                    0,
                    FileShareRead | FileShareWrite,
                    IntPtr.Zero,
                    OpenExisting,
                    0,
                    IntPtr.Zero);

                if (handle.IsInvalid)
                    return null;

                var query = new StoragePropertyQuery
                {
                    PropertyId = StorageDeviceProperty,
                    QueryType = 0
                };

                byte[] buffer = new byte[1024];
                if (!DeviceIoControl(
                        handle,
                        IoctlStorageQueryProperty,
                        ref query,
                        (uint)Marshal.SizeOf(typeof(StoragePropertyQuery)),
                        buffer,
                        (uint)buffer.Length,
                        out uint bytesReturned,
                        IntPtr.Zero))
                {
                    return null;
                }

                if (bytesReturned < 36)
                    return null;

                uint productIdOffset = BitConverter.ToUInt32(buffer, 16);
                if (productIdOffset == 0 || productIdOffset >= bytesReturned)
                    return null;

                int end = (int)productIdOffset;
                while (end < bytesReturned && buffer[end] != 0)
                    end++;

                return Encoding.ASCII.GetString(buffer, (int)productIdOffset, end - (int)productIdOffset).Trim();
            }
            catch
            {
                return null;
            }
        }

        private static string NormalizeModelName(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;

            return Regex.Replace(raw!.Trim(), @"\s+", " ");
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct StoragePropertyQuery
        {
            public uint PropertyId;
            public uint QueryType;
            public byte AdditionalParameters;
        }

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern SafeFileHandle CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeviceIoControl(
            SafeFileHandle hDevice,
            uint dwIoControlCode,
            ref StoragePropertyQuery lpInBuffer,
            uint nInBufferSize,
            [Out] byte[] lpOutBuffer,
            uint nOutBufferSize,
            out uint lpBytesReturned,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetDevicePowerState(
            SafeFileHandle hDevice,
            [MarshalAs(UnmanagedType.Bool)] out bool pfOn);
    }
}
```

### 3.11. `TempWidgetV4/Services/HardwareMonitorService.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.KernelDriver;

namespace TempWidgetV4.Services
{
    public sealed class DiskReading
    {
        public string Name { get; set; } = string.Empty;
        public DiskKind Kind { get; set; }
        public float? Temperature { get; set; }
        public bool IsSleeping { get; set; }
        public bool IsFilteredOut { get; set; }
        public bool UsedWindowsFallback { get; set; }
    }

    public sealed class HardwareSnapshot
    {
        public float? CpuTemp { get; set; }
        public float? GpuTemp { get; set; }
        public float? RamPercent { get; set; }
        public float? RamUsedGb { get; set; }
        public float? RamTotalGb { get; set; }
        public float? MaxDiskTemp { get; set; }
        public DiskKind MaxDiskKind { get; set; } = DiskKind.Nvme;
        public string CpuName { get; set; } = string.Empty;
        public string GpuName { get; set; } = string.Empty;
        public List<DiskReading> Disks { get; } = new List<DiskReading>();
    }

    /// <summary>
    /// LibreHardwareMonitorLib + PawnIO üzerinden CPU, GPU, akıllı disk ve Windows GlobalMemoryStatusEx ile kesin fiziksel RAM verilerini okur.
    /// </summary>
    public sealed class HardwareMonitorService : IDisposable
    {
        private readonly object syncLock = new object();
        private Computer? computer;
        private bool isSecondaryEnabled;
        private bool ssdNvmeOnly;
        private bool isDisposed;
        private int storageTickCounter;
        private List<DiskReading> cachedDiskReadings = new List<DiskReading>();
        private float? cachedMaxDiskTemp;
        private DiskKind cachedMaxDiskKind = DiskKind.Nvme;

        public HardwareMonitorService(bool secondaryEnabled, bool ssdOnly)
        {
            isSecondaryEnabled = secondaryEnabled;
            ssdNvmeOnly = ssdOnly;
            // İlk açılışta arayüzü bekletmemek için Computer nesnesi arka plandaki ilk Poll() çağrısında açılır.
        }

        private static Computer CreateAndOpenComputer(bool includeStorage)
        {
            HardwareDriver.Kind = HardwareDriverKind.PawnIo;

            var comp = new Computer
            {
                IsCpuEnabled = true,
                IsGpuEnabled = true,
                IsMemoryEnabled = false, // Fiziksel RAM doğrudan GlobalMemoryStatusEx ile 0 ms'de okunur.
                IsStorageEnabled = includeStorage
            };

            try
            {
                comp.Open();
            }
            catch
            {
                // Sürücü açılamazsa uygulama çökmeden "--" gösterir.
            }

            return comp;
        }

        public void ConfigureSecondary(bool secondaryEnabled, bool ssdOnly)
        {
            lock (syncLock)
            {
                if (isDisposed)
                    return;

                bool needReopen = isSecondaryEnabled != secondaryEnabled;
                isSecondaryEnabled = secondaryEnabled;
                ssdNvmeOnly = ssdOnly;
                storageTickCounter = 0;

                if (needReopen && computer != null)
                {
                    CloseComputerSafe();
                    cachedDiskReadings.Clear();
                    cachedMaxDiskTemp = null;
                    computer = CreateAndOpenComputer(isSecondaryEnabled);
                }
            }
        }

        public void Reopen()
        {
            lock (syncLock)
            {
                if (isDisposed)
                    return;

                CloseComputerSafe();
                storageTickCounter = 0;
                computer = CreateAndOpenComputer(isSecondaryEnabled);
            }
        }

        public HardwareSnapshot Poll(bool forceStorageUpdate = false)
        {
            var snap = new HardwareSnapshot();

            // RAM verisini her zaman anlık ve kesin olarak Windows'tan oku (disk taraması bitmese bile anında görünür).
            if (isSecondaryEnabled)
                ReadPhysicalMemoryWindows(snap);

            lock (syncLock)
            {
                if (isDisposed)
                    return snap;

                if (computer == null)
                    computer = CreateAndOpenComputer(isSecondaryEnabled);

                try
                {
                    bool shouldUpdateStorage = isSecondaryEnabled && (forceStorageUpdate || storageTickCounter % 5 == 0);
                    if (isSecondaryEnabled)
                        storageTickCounter++;

                    if (shouldUpdateStorage)
                    {
                        cachedDiskReadings = new List<DiskReading>();
                        cachedMaxDiskTemp = null;
                        cachedMaxDiskKind = DiskKind.Nvme;
                    }

                    foreach (var hw in computer.Hardware)
                    {
                        if (hw.HardwareType == HardwareType.Storage)
                        {
                            if (!shouldUpdateStorage)
                                continue;

                            ReadStorageHardware(hw, cachedDiskReadings, ref cachedMaxDiskTemp, ref cachedMaxDiskKind);
                            continue;
                        }

                        UpdateHardwareRecursive(hw);
                    }

                    var cpuHw = computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu);
                    snap.CpuName = cpuHw?.Name ?? string.Empty;
                    snap.CpuTemp = SelectCpuSensor(computer.Hardware)?.Value;

                    var gpuResult = SelectGpuSensor(computer.Hardware);
                    snap.GpuName = gpuResult.GpuName;
                    snap.GpuTemp = gpuResult.Sensor?.Value;

                    if (isSecondaryEnabled)
                    {
                        snap.MaxDiskTemp = cachedMaxDiskTemp;
                        snap.MaxDiskKind = cachedMaxDiskKind;
                        snap.Disks.AddRange(cachedDiskReadings);
                    }
                }
                catch
                {
                    // Okuma hatasında son durumu sessizce boş dön.
                }
            }

            return snap;
        }

        private static void ReadPhysicalMemoryWindows(HardwareSnapshot snap)
        {
            try
            {
                var status = new MemoryStatusEx { dwLength = (uint)Marshal.SizeOf(typeof(MemoryStatusEx)) };
                if (GlobalMemoryStatusEx(ref status) && status.ullTotalPhys > 0)
                {
                    const double bytesPerGiB = 1024.0 * 1024.0 * 1024.0;
                    double totalGb = status.ullTotalPhys / bytesPerGiB;
                    double usedGb = (status.ullTotalPhys - status.ullAvailPhys) / bytesPerGiB;

                    snap.RamTotalGb = (float)totalGb;
                    snap.RamUsedGb = (float)usedGb;
                    snap.RamPercent = status.dwMemoryLoad;
                }
            }
            catch
            {
                // Bellek bilgisi okunamazsa sessizce geç.
            }
        }

        private void ReadStorageHardware(
            IHardware hw,
            List<DiskReading> readings,
            ref float? maxTemp,
            ref DiskKind maxKind)
        {
            DiskKind kind = DiskPowerHelper.ClassifyDisk(hw);
            var reading = new DiskReading
            {
                Name = hw.Name,
                Kind = kind
            };

            if (ssdNvmeOnly && kind == DiskKind.Hdd)
            {
                reading.IsFilteredOut = true;
                readings.Add(reading);
                return;
            }

            if (kind == DiskKind.Hdd)
            {
                int? driveIdx = DiskPowerHelper.ResolvePhysicalDriveIndex(hw);
                if (driveIdx.HasValue && !DiskPowerHelper.IsPhysicalDriveAwake(driveIdx.Value))
                {
                    reading.IsSleeping = true;
                    readings.Add(reading);
                    return;
                }
            }

            UpdateHardwareRecursive(hw);

            // Warning / Critical / Threshold gibi sabit NVMe uyarı limitleri anlık sıcaklık değildir; kesin olarak dışlanır.
            var tempSensor = GetSensors(hw)
                .Where(s =>
                    s.SensorType == SensorType.Temperature &&
                    !IsThresholdTemperatureSensor(s.Name) &&
                    s.Value.HasValue && s.Value.Value > 0f && s.Value.Value < 120f)
                .OrderByDescending(s =>
                    s.Name.Equals("Temperature", StringComparison.OrdinalIgnoreCase) ? 4 :
                    s.Name.IndexOf("Composite", StringComparison.OrdinalIgnoreCase) >= 0 ? 3 :
                    (s.Name.Equals("Temperature #1", StringComparison.OrdinalIgnoreCase) ||
                     s.Name.Equals("Temperature 1", StringComparison.OrdinalIgnoreCase)) ? 2 : 1)
                .FirstOrDefault();

            float? resolvedTemp = tempSensor?.Value;

            // LibreHardwareMonitor 0°C veya boş döndüğünde Windows'un yerleşik StorNVMe sıcaklığını yedek olarak oku.
            if (!resolvedTemp.HasValue)
            {
                float? winTemp = DiskPowerHelper.TryReadWindowsDeviceTemperature(hw);
                if (winTemp.HasValue)
                {
                    resolvedTemp = winTemp.Value;
                    reading.UsedWindowsFallback = true;
                }
            }

            if (resolvedTemp.HasValue)
            {
                float val = resolvedTemp.Value;
                reading.Temperature = val;
                if (!maxTemp.HasValue || val > maxTemp.Value)
                {
                    maxTemp = val;
                    maxKind = kind;
                }
            }

            readings.Add(reading);
        }

        private static bool IsThresholdTemperatureSensor(string? sensorName)
        {
            if (string.IsNullOrEmpty(sensorName))
                return false;

            return sensorName!.IndexOf("Warning", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   sensorName.IndexOf("Critical", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   sensorName.IndexOf("Threshold", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public string BuildDiagnosticsReport(AppStrings strings, string profileMode, out ThermalProfile cpuProf, out ThermalProfile gpuProf)
        {
            var snap = Poll(forceStorageUpdate: true);
            cpuProf = ThermalProfiles.ResolveCpuProfile(snap.CpuName, profileMode);
            gpuProf = ThermalProfiles.ResolveGpuProfile(snap.GpuName, profileMode);

            var sb = new StringBuilder();
            lock (syncLock)
            {
                if (isDisposed || computer == null)
                    return string.Empty;

                sb.AppendLine($"{strings.DiagnosticsSelectedCpu}: {(snap.CpuTemp.HasValue ? $"{snap.CpuName} → {snap.CpuTemp.Value:0.#} °C" : strings.DiagnosticsNotFound)}");
                sb.AppendLine($"{strings.DiagnosticsSelectedGpu}: {(snap.GpuTemp.HasValue ? $"{snap.GpuName} → {snap.GpuTemp.Value:0.#} °C" : strings.DiagnosticsNotFound)}");

                if (isSecondaryEnabled)
                {
                    string ramStr = snap.RamPercent.HasValue
                        ? (snap.RamUsedGb.HasValue && snap.RamTotalGb.HasValue
                            ? $"{snap.RamPercent.Value:0}% ({snap.RamUsedGb.Value:0.0} / {snap.RamTotalGb.Value:0.0} GB)"
                            : $"{snap.RamPercent.Value:0}%")
                        : strings.DiagnosticsNotFound;
                    sb.AppendLine($"{strings.DiagnosticsSelectedRam}: {ramStr}");

                    sb.AppendLine($"{strings.DiagnosticsActiveDisks}:");
                    if (snap.Disks.Count == 0)
                    {
                        sb.AppendLine("  " + strings.DiagnosticsNotFound);
                    }
                    else
                    {
                        foreach (var d in snap.Disks)
                        {
                            string state = d.IsFilteredOut
                                ? strings.DiagnosticsDiskFiltered
                                : d.IsSleeping
                                    ? strings.DiagnosticsDiskSleeping
                                    : d.Temperature.HasValue
                                        ? (d.UsedWindowsFallback
                                            ? $"{d.Temperature.Value:0.#} °C [{strings.DiagnosticsDiskActive} · Windows NVMe]"
                                            : $"{d.Temperature.Value:0.#} °C [{strings.DiagnosticsDiskActive}]")
                                        : "--";
                            sb.AppendLine($"  • {d.Name} ({d.Kind}): {state}");
                        }
                    }
                }
                else
                {
                    sb.AppendLine($"{strings.DiagnosticsSelectedRam} / {strings.DiagnosticsActiveDisks}: {strings.DiagnosticsModuleOff}");
                }

                sb.AppendLine("========================================");
                sb.AppendLine();

                foreach (var hw in computer.Hardware)
                {
                    sb.AppendLine($"{strings.DiagnosticsHardwareLabel}: {hw.Name}");
                    sb.AppendLine($"{strings.DiagnosticsTypeLabel}: {hw.HardwareType}");

                    bool any = false;
                    foreach (var sensor in GetSensors(hw))
                    {
                        if (sensor.SensorType == SensorType.Temperature)
                        {
                            any = true;
                            string val = sensor.Value.HasValue ? $"{sensor.Value.Value:0.#} °C" : "--";
                            sb.AppendLine($"  • {sensor.Name}: {val}");
                        }
                    }

                    if (!any)
                        sb.AppendLine(strings.DiagnosticsNoTempForHardware);

                    sb.AppendLine("----------------------------------------");
                }
            }

            return sb.ToString();
        }

        private static IEnumerable<ISensor> GetSensors(IHardware hardware)
        {
            foreach (var sensor in hardware.Sensors)
                yield return sensor;

            foreach (var sub in hardware.SubHardware)
            {
                foreach (var sensor in GetSensors(sub))
                    yield return sensor;
            }
        }

        private static void UpdateHardwareRecursive(IHardware hardware)
        {
            hardware.Update();
            foreach (var sub in hardware.SubHardware)
                UpdateHardwareRecursive(sub);
        }

        private static ISensor? SelectCpuSensor(IEnumerable<IHardware> hardwareList)
        {
            var sensors = hardwareList
                .Where(h => h.HardwareType == HardwareType.Cpu)
                .SelectMany(GetSensors)
                .Where(s => s.SensorType == SensorType.Temperature && s.Value.HasValue && s.Value.Value > 0f && s.Value.Value < 150f)
                .ToList();

            return sensors
                .OrderByDescending(s =>
                    s.Name.IndexOf("Tctl/Tdie", StringComparison.OrdinalIgnoreCase) >= 0 ? 4 :
                    s.Name.IndexOf("Package", StringComparison.OrdinalIgnoreCase) >= 0 ? 3 :
                    s.Name.IndexOf("Core Average", StringComparison.OrdinalIgnoreCase) >= 0 ? 2 :
                    s.Name.IndexOf("Core", StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : 0)
                .FirstOrDefault();
        }

        private static (string GpuName, ISensor? Sensor) SelectGpuSensor(IEnumerable<IHardware> hardwareList)
        {
            var orderedGpus = hardwareList
                .Where(h =>
                    h.HardwareType == HardwareType.GpuNvidia ||
                    h.HardwareType == HardwareType.GpuAmd ||
                    h.HardwareType == HardwareType.GpuIntel)
                .OrderByDescending(h =>
                    h.HardwareType == HardwareType.GpuNvidia ? 3 :
                    h.HardwareType == HardwareType.GpuAmd ? 2 : 1);

            foreach (var gpu in orderedGpus)
            {
                var best = GetSensors(gpu)
                    .Where(s => s.SensorType == SensorType.Temperature && s.Value.HasValue && s.Value.Value > 0f && s.Value.Value < 150f)
                    .OrderByDescending(s =>
                        s.Name.Equals("GPU Core", StringComparison.OrdinalIgnoreCase) ? 4 :
                        s.Name.IndexOf("GPU Core", StringComparison.OrdinalIgnoreCase) >= 0 ? 3 :
                        (s.Name.IndexOf("Core", StringComparison.OrdinalIgnoreCase) >= 0 &&
                         s.Name.IndexOf("Hot Spot", StringComparison.OrdinalIgnoreCase) < 0) ? 2 :
                        (s.Name.IndexOf("Hot Spot", StringComparison.OrdinalIgnoreCase) < 0 &&
                         s.Name.IndexOf("Memory", StringComparison.OrdinalIgnoreCase) < 0) ? 1 : 0)
                    .FirstOrDefault();

                if (best != null)
                    return (gpu.Name, best);
            }

            var firstGpu = orderedGpus.FirstOrDefault();
            return (firstGpu?.Name ?? string.Empty, null);
        }

        private void CloseComputerSafe()
        {
            try
            {
                computer?.Close();
            }
            catch
            {
                // Kapatma hatasını yoksay.
            }
            computer = null;
        }

        public void Dispose()
        {
            lock (syncLock)
            {
                if (isDisposed)
                    return;

                isDisposed = true;
                CloseComputerSafe();
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatusEx
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);
    }
}
```

### 3.12. `TempWidgetV4/Services/PawnIoManager.cs`
```csharp
using System.Diagnostics;
using System.Threading.Tasks;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// PawnIO sürücüsünün kurulu olup olmadığını kontrol eder ve gerekirse winget ile kurar.
    /// </summary>
    public static class PawnIoManager
    {
        public static Task<bool> IsInstalledAsync()
        {
            return Task.Run(() =>
            {
                try
                {
                    using var process = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName = "sc.exe",
                            Arguments = "query PawnIO",
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true
                        }
                    };

                    process.Start();
                    process.StandardOutput.ReadToEnd();
                    process.StandardError.ReadToEnd();
                    process.WaitForExit();
                    return process.ExitCode == 0;
                }
                catch
                {
                    return false;
                }
            });
        }

        public static async Task<bool> TryInstallViaWingetAsync()
        {
            await Task.Run(() =>
            {
                try
                {
                    using var process = new Process
                    {
                        StartInfo = new ProcessStartInfo
                        {
                            FileName = "winget",
                            Arguments = "install --id namazso.PawnIO --accept-package-agreements --accept-source-agreements",
                            UseShellExecute = false,
                            CreateNoWindow = false
                        }
                    };

                    process.Start();
                    process.WaitForExit();
                }
                catch
                {
                    // winget kurulu değil veya engellenmiş olabilir.
                }
            });

            return await IsInstalledAsync();
        }
    }
}
```

### 3.13. `TempWidgetV4/Services/StartupTaskManager.cs`
```csharp
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Windows Görev Zamanlayıcı COM API (Schedule.Service) ile UAC sormadan otomatik başlatmayı yönetir.
    /// </summary>
    public static class StartupTaskManager
    {
        private const string StartupTaskName = "TempWidgetV4";

        public static bool IsEnabled()
        {
            object? serviceObj = null;
            object? rootFolderObj = null;
            object? taskObj = null;

            try
            {
                var taskServiceType = Type.GetTypeFromProgID("Schedule.Service");
                if (taskServiceType == null)
                    return false;

                serviceObj = Activator.CreateInstance(taskServiceType);
                if (serviceObj == null)
                    return false;

                dynamic service = serviceObj;
                service.Connect(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                rootFolderObj = service.GetFolder("\\");
                dynamic rootFolder = rootFolderObj;
                taskObj = rootFolder.GetTask(StartupTaskName);
                return taskObj != null;
            }
            catch
            {
                return false;
            }
            finally
            {
                SafeReleaseComObject(taskObj);
                SafeReleaseComObject(rootFolderObj);
                SafeReleaseComObject(serviceObj);
            }
        }

        public static bool Enable(string taskDescription)
        {
            string? exePath = GetCurrentExecutablePath();
            if (string.IsNullOrWhiteSpace(exePath))
                return false;

            object? serviceObj = null;
            object? rootFolderObj = null;
            object? taskDefObj = null;
            object? triggerObj = null;
            object? actionObj = null;

            try
            {
                var taskServiceType = Type.GetTypeFromProgID("Schedule.Service");
                if (taskServiceType == null)
                    return false;

                serviceObj = Activator.CreateInstance(taskServiceType);
                if (serviceObj == null)
                    return false;

                dynamic service = serviceObj;
                service.Connect(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                rootFolderObj = service.GetFolder("\\");
                dynamic rootFolder = rootFolderObj;

                taskDefObj = service.NewTask(0);
                dynamic taskDef = taskDefObj;

                string currentUser = GetCurrentWindowsUser();

                taskDef.RegistrationInfo.Description = taskDescription;
                taskDef.Principal.UserId = currentUser;
                taskDef.Principal.LogonType = 3; // TASK_LOGON_INTERACTIVE_TOKEN
                taskDef.Principal.RunLevel = 1;  // TASK_RUNLEVEL_HIGHEST

                taskDef.Settings.Enabled = true;
                taskDef.Settings.DisallowStartIfOnBatteries = false;
                taskDef.Settings.StopIfGoingOnBatteries = false;
                taskDef.Settings.ExecutionTimeLimit = "PT0S";
                taskDef.Settings.MultipleInstances = 2; // TASK_INSTANCES_IGNORE_NEW

                triggerObj = taskDef.Triggers.Create(9); // TASK_TRIGGER_LOGON
                dynamic trigger = triggerObj;
                trigger.UserId = currentUser;
                trigger.Delay = "PT5S";

                actionObj = taskDef.Actions.Create(0); // TASK_ACTION_EXEC
                dynamic action = actionObj;
                action.Path = exePath;
                action.WorkingDirectory = Path.GetDirectoryName(exePath) ?? string.Empty;

                rootFolder.RegisterTaskDefinition(
                    StartupTaskName,
                    taskDef,
                    6, // TASK_CREATE_OR_UPDATE
                    currentUser,
                    null,
                    3, // TASK_LOGON_INTERACTIVE_TOKEN
                    null);

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                SafeReleaseComObject(actionObj);
                SafeReleaseComObject(triggerObj);
                SafeReleaseComObject(taskDefObj);
                SafeReleaseComObject(rootFolderObj);
                SafeReleaseComObject(serviceObj);
            }
        }

        public static bool Disable()
        {
            object? serviceObj = null;
            object? rootFolderObj = null;

            try
            {
                var taskServiceType = Type.GetTypeFromProgID("Schedule.Service");
                if (taskServiceType == null)
                    return false;

                serviceObj = Activator.CreateInstance(taskServiceType);
                if (serviceObj == null)
                    return false;

                dynamic service = serviceObj;
                service.Connect(Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                rootFolderObj = service.GetFolder("\\");
                dynamic rootFolder = rootFolderObj;
                rootFolder.DeleteTask(StartupTaskName, 0);
                return true;
            }
            catch
            {
                return !IsEnabled();
            }
            finally
            {
                SafeReleaseComObject(rootFolderObj);
                SafeReleaseComObject(serviceObj);
            }
        }

        private static string? GetCurrentExecutablePath()
        {
            try
            {
                string? path = Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrWhiteSpace(path))
                    return path;
            }
            catch
            {
                // MainModule erişilemezse EntryAssembly yoluna dön.
            }

            return Assembly.GetEntryAssembly()?.Location;
        }

        private static string GetCurrentWindowsUser()
        {
            try
            {
                using var identity = WindowsIdentity.GetCurrent();
                if (!string.IsNullOrWhiteSpace(identity.Name))
                    return identity.Name;
            }
            catch
            {
                // Okunamazsa ortam değişkenlerine dön.
            }

            return string.IsNullOrWhiteSpace(Environment.UserDomainName)
                ? Environment.UserName
                : $"{Environment.UserDomainName}\\{Environment.UserName}";
        }

        private static void SafeReleaseComObject(object? comObject)
        {
            if (comObject != null && Marshal.IsComObject(comObject))
            {
                try
                {
                    Marshal.FinalReleaseComObject(comObject);
                }
                catch
                {
                    // COM serbest bırakma hatasını yoksay.
                }
            }
        }
    }
}
```

### 3.14. `TempWidgetV4/Services/FullscreenDetector.cs`
```csharp
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Ön planda tam ekran (Direct3D veya çerçevesiz tam ekran / Borderless Fullscreen)
    /// bir oyun ya da uygulama çalışıp çalışmadığını algılar.
    /// </summary>
    public static class FullscreenDetector
    {
        private const int QunsRunningD3dFullScreen = 3;
        private const uint MonitorDefaultToNearest = 2;
        private const int GwlStyle = -16;
        private const int WsCaption = 0x00C00000;

        public static bool IsFullscreenAppActive(IntPtr ownWindowHandle)
        {
            try
            {
                // 1. Sinyal: Windows'un kendi Direct3D tam ekran oyun bildirimi
                if (SHQueryUserNotificationState(out int state) == 0 && state == QunsRunningD3dFullScreen)
                    return true;

                // 2. Sinyal: Ön plan penceresinin monitörü görev çubuğu dahil tam kaplaması (Borderless Fullscreen)
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero || fg == ownWindowHandle)
                    return false;

                if (!IsWindowVisible(fg) || IsIconic(fg))
                    return false;

                string className = GetWindowClassName(fg);
                if (IsShellOrDesktopClass(className))
                    return false;

                if (!GetWindowRect(fg, out Rect winRect))
                    return false;

                IntPtr monitor = MonitorFromWindow(fg, MonitorDefaultToNearest);
                if (monitor == IntPtr.Zero)
                    return false;

                var monInfo = new MonitorInfo { cbSize = Marshal.SizeOf(typeof(MonitorInfo)) };
                if (!GetMonitorInfo(monitor, ref monInfo))
                    return false;

                Rect mon = monInfo.rcMonitor;
                Rect work = monInfo.rcWork;

                bool coversFullMonitor =
                    winRect.Left <= mon.Left + 2 &&
                    winRect.Top <= mon.Top + 2 &&
                    winRect.Right >= mon.Right - 2 &&
                    winRect.Bottom >= mon.Bottom - 2;

                if (!coversFullMonitor)
                    return false;

                // Görev çubuğu otomatik gizli sistemlerde (rcMonitor == rcWork) normal maksimize pencereleri
                // oyun sanmamak için pencerenin başlık çubuğu (WS_CAPTION) olup olmadığını kontrol et.
                bool taskbarHidden =
                    work.Left == mon.Left &&
                    work.Top == mon.Top &&
                    work.Right == mon.Right &&
                    work.Bottom == mon.Bottom;

                if (taskbarHidden)
                {
                    int style = GetWindowLong(fg, GwlStyle);
                    if ((style & WsCaption) == WsCaption)
                        return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsShellOrDesktopClass(string className)
        {
            return className.Equals("Progman", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("WorkerW", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("Shell_TrayWnd", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("Shell_SecondaryTrayWnd", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("NotifyIconOverflowWindow", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("Windows.UI.Core.CoreWindow", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("TaskListThumbnailWnd", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetWindowClassName(IntPtr hwnd)
        {
            var sb = new StringBuilder(128);
            int len = GetClassName(hwnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString() : string.Empty;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorInfo
        {
            public int cbSize;
            public Rect rcMonitor;
            public Rect rcWork;
            public uint dwFlags;
        }

        [DllImport("shell32.dll")]
        private static extern int SHQueryUserNotificationState(out int pquns);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out Rect lpRect);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfo lpmi);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    }
}
```

### 3.15. `TempWidgetV4/UI/DarkMenuRenderer.cs`
```csharp
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace TempWidgetV4.UI
{
    /// <summary>
    /// Hem ana menüde hem tüm alt menülerde birebir aynı koyu slate arka plan ve hover rengini çizer.
    /// </summary>
    public sealed class DarkMenuRenderer : Forms.ToolStripProfessionalRenderer
    {
        private static readonly Drawing.Color BgColor = Drawing.Color.FromArgb(30, 34, 44);
        private static readonly Drawing.Color HoverColor = Drawing.Color.FromArgb(46, 53, 68);
        private static readonly Drawing.Color HoverBorderColor = Drawing.Color.FromArgb(68, 78, 98);

        public DarkMenuRenderer() : base(new DarkMenuColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderMenuItemBackground(Forms.ToolStripItemRenderEventArgs e)
        {
            var rect = new Drawing.Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
            if (e.Item.Enabled && (e.Item.Selected || e.Item.Pressed))
            {
                using var fill = new Drawing.SolidBrush(HoverColor);
                using var pen = new Drawing.Pen(HoverBorderColor);
                e.Graphics.FillRectangle(fill, rect);
                e.Graphics.DrawRectangle(pen, rect);
            }
            else
            {
                using var fill = new Drawing.SolidBrush(BgColor);
                e.Graphics.FillRectangle(fill, new Drawing.Rectangle(Drawing.Point.Empty, e.Item.Size));
            }
        }

        protected override void OnRenderItemText(Forms.ToolStripItemTextRenderEventArgs e)
        {
            // Grup başlığı olarak kullanılan devre dışı öğeleri zarif soluk gri renkle çiz.
            e.TextColor = e.Item.Enabled
                ? Drawing.Color.FromArgb(240, 242, 248)
                : Drawing.Color.FromArgb(142, 154, 176);

            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(Forms.ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Drawing.Color.FromArgb(180, 188, 204);
            base.OnRenderArrow(e);
        }

        protected override void OnRenderSeparator(Forms.ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using var pen = new Drawing.Pen(Drawing.Color.FromArgb(52, 59, 74));
            e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
        }

        protected override void OnRenderItemCheck(Forms.ToolStripItemImageRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var r = e.ImageRectangle;
            using var pen = new Drawing.Pen(Drawing.Color.FromArgb(240, 242, 248), 1.8f);
            e.Graphics.DrawLines(pen, new[]
            {
                new Drawing.Point(r.Left + 3, r.Top + r.Height / 2),
                new Drawing.Point(r.Left + r.Width / 2 - 1, r.Bottom - 4),
                new Drawing.Point(r.Right - 3, r.Top + 4)
            });
        }
    }

    internal sealed class DarkMenuColorTable : Forms.ProfessionalColorTable
    {
        private static readonly Drawing.Color Bg = Drawing.Color.FromArgb(30, 34, 44);
        private static readonly Drawing.Color Hover = Drawing.Color.FromArgb(46, 53, 68);
        private static readonly Drawing.Color Border = Drawing.Color.FromArgb(58, 65, 82);

        public override Drawing.Color ToolStripDropDownBackground => Bg;
        public override Drawing.Color ImageMarginGradientBegin => Bg;
        public override Drawing.Color ImageMarginGradientMiddle => Bg;
        public override Drawing.Color ImageMarginGradientEnd => Bg;
        public override Drawing.Color MenuBorder => Border;
        public override Drawing.Color MenuItemBorder => Hover;
        public override Drawing.Color MenuItemSelected => Hover;
        public override Drawing.Color MenuItemSelectedGradientBegin => Hover;
        public override Drawing.Color MenuItemSelectedGradientEnd => Hover;
        public override Drawing.Color MenuItemPressedGradientBegin => Hover;
        public override Drawing.Color MenuItemPressedGradientEnd => Hover;
        public override Drawing.Color CheckBackground => Drawing.Color.Transparent;
        public override Drawing.Color CheckSelectedBackground => Drawing.Color.Transparent;
        public override Drawing.Color CheckPressedBackground => Drawing.Color.Transparent;
        public override Drawing.Color SeparatorDark => Drawing.Color.FromArgb(52, 59, 74);
        public override Drawing.Color SeparatorLight => Drawing.Color.FromArgb(52, 59, 74);
    }
}
```

### 3.16. `TempWidgetV4/UI/WidgetDialogs.cs`
```csharp
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using TempWidgetV4.Services;

namespace TempWidgetV4.UI
{
    public sealed class PawnIoPromptResult
    {
        public bool ShouldInstall { get; set; }
        public bool DontAskAgain { get; set; }
    }

    /// <summary>
    /// Standart Windows MessageBox yerine widget'ın koyu #12151C + Nunito tasarım diline uyumlu özel pencereler üretir.
    /// </summary>
    public static class WidgetDialogs
    {
        private static readonly FontFamily UiFont = new FontFamily(new Uri("pack://application:,,,/"), "./Fonts/#Nunito");

        private static readonly SolidColorBrush BgMain = BrushFromHex("#12151C");
        private static readonly SolidColorBrush BgHeader = BrushFromHex("#181C26");
        private static readonly SolidColorBrush BgFooter = BrushFromHex("#151922");
        private static readonly SolidColorBrush BgInset = BrushFromHex("#0C0F15");
        private static readonly SolidColorBrush BorderOuter = BrushFromHex("#364054");
        private static readonly SolidColorBrush BorderInner = BrushFromHex("#283042");
        private static readonly SolidColorBrush TextPrimary = BrushFromHex("#F0F2F8");
        private static readonly SolidColorBrush TextBody = BrushFromHex("#CBD5E1");
        private static readonly SolidColorBrush TextMuted = BrushFromHex("#94A3B8");
        private static readonly SolidColorBrush AccentGreen = BrushFromHex("#3DDC97");
        private static readonly SolidColorBrush AccentBlue = BrushFromHex("#38BDF8");
        private static readonly SolidColorBrush AccentAmber = BrushFromHex("#FBBF24");

        private static SolidColorBrush BrushFromHex(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }

        public static PawnIoPromptResult ShowPawnIoPrompt(Window? owner, AppStrings strings)
        {
            var result = new PawnIoPromptResult();

            var body = new StackPanel { Margin = new Thickness(18, 14, 18, 14) };

            body.Children.Add(new TextBlock
            {
                Text = strings.PawnIoIntro,
                FontFamily = UiFont,
                FontSize = 13,
                Foreground = TextBody,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20,
                Margin = new Thickness(0, 0, 0, 12)
            });

            var infoCard = new Border
            {
                Background = BgHeader,
                BorderBrush = BorderInner,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 12)
            };

            var infoList = new StackPanel();
            infoList.Children.Add(CreateBulletRow(AccentGreen, strings.PawnIoBullet1, new Thickness(0, 0, 0, 6)));
            infoList.Children.Add(CreateBulletRow(AccentBlue, strings.PawnIoBullet2, new Thickness(0)));
            infoCard.Child = infoList;
            body.Children.Add(infoCard);

            var dontAskCheck = new CheckBox
            {
                Content = strings.PawnIoDontAskAgain,
                FontFamily = UiFont,
                FontSize = 12,
                Foreground = TextMuted,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            body.Children.Add(dontAskCheck);

            Window? dialog = null;

            var skipBtn = CreateStyledButton(strings.PawnIoBtnSkip, primary: false);
            skipBtn.Click += (_, _) =>
            {
                result.ShouldInstall = false;
                result.DontAskAgain = dontAskCheck.IsChecked == true;
                dialog?.Close();
            };

            var installBtn = CreateStyledButton(strings.PawnIoBtnInstall, primary: true);
            installBtn.Margin = new Thickness(8, 0, 0, 0);
            installBtn.Click += (_, _) =>
            {
                result.ShouldInstall = true;
                result.DontAskAgain = false;
                dialog?.Close();
            };

            dialog = CreateDialogShell(owner, strings.PawnIoDialogTitle, 440, body, new UIElement[] { skipBtn, installBtn });
            dialog.ShowDialog();
            return result;
        }

        public static bool ShowMessage(
            Window? owner,
            string title,
            string message,
            string primaryButtonText,
            string? secondaryButtonText = null,
            bool isWarning = false)
        {
            bool primaryClicked = false;

            var body = new StackPanel { Margin = new Thickness(18, 16, 18, 16) };

            if (isWarning)
            {
                var bar = new Border
                {
                    Background = BrushFromHex("#241F14"),
                    BorderBrush = BrushFromHex("#5C4818"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(12, 10, 12, 10)
                };
                bar.Child = new TextBlock
                {
                    Text = message,
                    FontFamily = UiFont,
                    FontSize = 13,
                    Foreground = TextPrimary,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 20
                };
                body.Children.Add(bar);
            }
            else
            {
                body.Children.Add(new TextBlock
                {
                    Text = message,
                    FontFamily = UiFont,
                    FontSize = 13,
                    Foreground = TextBody,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 20
                });
            }

            Window? dialog = null;
            var buttons = new System.Collections.Generic.List<UIElement>();

            if (!string.IsNullOrEmpty(secondaryButtonText))
            {
                var secBtn = CreateStyledButton(secondaryButtonText!, primary: false);
                secBtn.Click += (_, _) =>
                {
                    primaryClicked = false;
                    dialog?.Close();
                };
                buttons.Add(secBtn);
            }

            var priBtn = CreateStyledButton(primaryButtonText, primary: true, warningAccent: isWarning);
            if (buttons.Count > 0)
                priBtn.Margin = new Thickness(8, 0, 0, 0);
            priBtn.Click += (_, _) =>
            {
                primaryClicked = true;
                dialog?.Close();
            };
            buttons.Add(priBtn);

            dialog = CreateDialogShell(owner, title, 430, body, buttons.ToArray());
            dialog.ShowDialog();
            return primaryClicked;
        }

        public static void ShowDiagnostics(
            Window? owner,
            AppStrings strings,
            ThermalProfile cpuProf,
            ThermalProfile gpuProf,
            string report)
        {
            var body = new Grid { Margin = new Thickness(16, 14, 16, 14) };
            body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Üst profil bilgi kartları (CPU & GPU algılanan mimari eşikleri)
            var cardsGrid = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            cardsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var cpuCard = CreateProfileCard(
                strings.DiagnosticsCpuProfileLabel,
                cpuProf.ProfileName,
                $"{strings.DiagnosticsWarnShort}: {cpuProf.WarnTemp:0}°C · {strings.DiagnosticsCritShort}: {cpuProf.CriticalTemp:0}°C",
                AccentGreen);
            Grid.SetColumn(cpuCard, 0);

            var gpuCard = CreateProfileCard(
                strings.DiagnosticsGpuProfileLabel,
                gpuProf.ProfileName,
                $"{strings.DiagnosticsWarnShort}: {gpuProf.WarnTemp:0}°C · {strings.DiagnosticsCritShort}: {gpuProf.CriticalTemp:0}°C",
                AccentBlue);
            Grid.SetColumn(gpuCard, 2);

            cardsGrid.Children.Add(cpuCard);
            cardsGrid.Children.Add(gpuCard);
            Grid.SetRow(cardsGrid, 0);

            // Kaydırılabilir salt okunur rapor alanı
            var reportBox = new TextBox
            {
                Text = report,
                IsReadOnly = true,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11.5,
                Background = BgInset,
                Foreground = TextBody,
                BorderBrush = BorderInner,
                BorderThickness = new Thickness(1),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                TextWrapping = TextWrapping.NoWrap,
                Padding = new Thickness(10),
                Height = 290
            };
            Grid.SetRow(reportBox, 1);

            body.Children.Add(cardsGrid);
            body.Children.Add(reportBox);

            Window? dialog = null;

            var copyBtn = CreateStyledButton(strings.ButtonCopy, primary: false);
            copyBtn.Click += (_, _) =>
            {
                try
                {
                    Clipboard.SetText(report);
                    copyBtn.Content = strings.ButtonCopied;
                }
                catch
                {
                    // Pano erişim hatasını yoksay.
                }
            };

            var closeBtn = CreateStyledButton(strings.ButtonClose, primary: true);
            closeBtn.Margin = new Thickness(8, 0, 0, 0);
            closeBtn.Click += (_, _) => dialog?.Close();

            dialog = CreateDialogShell(owner, strings.DiagnosticsWindowTitle, 520, body, new UIElement[] { copyBtn, closeBtn });
            dialog.ShowDialog();
        }

        private static Border CreateProfileCard(string label, string profileName, string thresholds, SolidColorBrush accent)
        {
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontFamily = UiFont,
                FontSize = 10.5,
                Foreground = TextMuted
            });
            sp.Children.Add(new TextBlock
            {
                Text = profileName,
                FontFamily = UiFont,
                FontSize = 12.5,
                FontWeight = FontWeights.Bold,
                Foreground = accent,
                Margin = new Thickness(0, 2, 0, 2),
                TextTrimming = TextTrimming.CharacterEllipsis
            });
            sp.Children.Add(new TextBlock
            {
                Text = thresholds,
                FontFamily = UiFont,
                FontSize = 11,
                Foreground = TextBody
            });

            return new Border
            {
                Background = BgHeader,
                BorderBrush = BorderInner,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 8, 10, 8),
                Child = sp
            };
        }

        private static UIElement CreateBulletRow(SolidColorBrush dotColor, string text, Thickness margin)
        {
            var grid = new Grid { Margin = margin };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var dot = new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = dotColor,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 6, 9, 0)
            };
            Grid.SetColumn(dot, 0);

            var tb = new TextBlock
            {
                Text = text,
                FontFamily = UiFont,
                FontSize = 12,
                Foreground = TextBody,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 18
            };
            Grid.SetColumn(tb, 1);

            grid.Children.Add(dot);
            grid.Children.Add(tb);
            return grid;
        }

        private static Button CreateStyledButton(string text, bool primary, bool warningAccent = false)
        {
            var bg = primary
                ? (warningAccent ? AccentAmber : AccentGreen)
                : BrushFromHex("#1E2433");
            var fg = primary
                ? BrushFromHex("#0B1118")
                : TextBody;
            var border = primary
                ? Brushes.Transparent
                : BorderOuter;

            var btn = new Button
            {
                Content = text,
                FontFamily = UiFont,
                FontSize = 12,
                FontWeight = primary ? FontWeights.Bold : FontWeights.SemiBold,
                Foreground = fg,
                Background = bg,
                BorderBrush = border,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(16, 7, 16, 7),
                Cursor = Cursors.Hand
            };

            // Yuvarlak köşeli, sade koyu buton şablonu
            var template = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "BtnBorder";
            bd.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            bd.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            bd.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(7));
            bd.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));

            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);

            template.VisualTree = bd;

            var hoverTrigger = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.88));
            template.Triggers.Add(hoverTrigger);

            btn.Template = template;
            return btn;
        }

        private static Window CreateDialogShell(
            Window? owner,
            string title,
            double width,
            UIElement bodyContent,
            UIElement[] footerButtons)
        {
            var window = new Window
            {
                Title = title,
                Width = width,
                SizeToContent = SizeToContent.Height,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ShowInTaskbar = false,
                Topmost = true
            };

            if (owner != null && owner.IsLoaded)
                window.Owner = owner;

            var rootGrid = new Grid();
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Özel sürüklenebilir başlık çubuğu
            var headerBorder = new Border
            {
                Background = BgHeader,
                BorderBrush = BorderInner,
                BorderThickness = new Thickness(0, 0, 0, 1),
                CornerRadius = new CornerRadius(11, 11, 0, 0),
                Padding = new Thickness(14, 10, 10, 10)
            };
            headerBorder.MouseLeftButtonDown += (_, e) =>
            {
                if (e.ButtonState == MouseButtonState.Pressed)
                {
                    try { window.DragMove(); } catch { }
                }
            };

            var headerGrid = new Grid();
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var miniBadge = CreateMiniIcon();
            miniBadge.Margin = new Thickness(0, 0, 9, 0);
            Grid.SetColumn(miniBadge, 0);

            var titleText = new TextBlock
            {
                Text = title,
                FontFamily = UiFont,
                FontSize = 12.5,
                FontWeight = FontWeights.Bold,
                Foreground = TextPrimary,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(titleText, 1);

            var closeX = new Button
            {
                Content = "✕",
                FontSize = 12,
                Foreground = TextMuted,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(6, 2, 6, 2),
                Cursor = Cursors.Hand
            };
            closeX.Click += (_, _) => window.Close();
            Grid.SetColumn(closeX, 2);

            headerGrid.Children.Add(miniBadge);
            headerGrid.Children.Add(titleText);
            headerGrid.Children.Add(closeX);
            headerBorder.Child = headerGrid;
            Grid.SetRow(headerBorder, 0);

            // Gövde
            Grid.SetRow(bodyContent, 1);

            // Alt buton alanı
            var footerBorder = new Border
            {
                Background = BgFooter,
                BorderBrush = BorderInner,
                BorderThickness = new Thickness(0, 1, 0, 0),
                CornerRadius = new CornerRadius(0, 0, 11, 11),
                Padding = new Thickness(14, 10, 14, 10)
            };

            var btnPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            foreach (var b in footerButtons)
                btnPanel.Children.Add(b);

            footerBorder.Child = btnPanel;
            Grid.SetRow(footerBorder, 2);

            rootGrid.Children.Add(headerBorder);
            rootGrid.Children.Add(bodyContent);
            rootGrid.Children.Add(footerBorder);

            var outerFrame = new Border
            {
                Background = BgMain,
                BorderBrush = BorderOuter,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Margin = new Thickness(12),
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Black,
                    BlurRadius = 18,
                    ShadowDepth = 4,
                    Opacity = 0.55
                },
                Child = rootGrid
            };

            window.Content = outerFrame;
            window.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape)
                    window.Close();
            };

            return window;
        }

        private static Canvas CreateMiniIcon()
        {
            var c = new Canvas { Width = 18, Height = 18, VerticalAlignment = VerticalAlignment.Center };
            c.Children.Add(new Rectangle
            {
                Width = 18,
                Height = 18,
                RadiusX = 4.5,
                RadiusY = 4.5,
                Fill = BgMain,
                Stroke = BrushFromHex("#4A5568"),
                StrokeThickness = 1.2
            });
            c.Children.Add(new Line
            {
                X1 = 4,
                Y1 = 14,
                X2 = 14,
                Y2 = 4,
                Stroke = BrushFromHex("#62708B"),
                StrokeThickness = 1
            });
            var cpuDot = new Ellipse { Width = 4.8, Height = 4.8, Fill = BrushFromHex("#FF9F43") };
            Canvas.SetLeft(cpuDot, 3.6);
            Canvas.SetTop(cpuDot, 3.6);
            c.Children.Add(cpuDot);

            var gpuDot = new Ellipse { Width = 4.8, Height = 4.8, Fill = AccentGreen };
            Canvas.SetLeft(gpuDot, 9.6);
            Canvas.SetTop(gpuDot, 9.6);
            c.Children.Add(gpuDot);

            return c;
        }
    }
}
```

### 3.17. `TempWidgetV4/MainWindow.xaml`
```xml
<Window x:Class="TempWidgetV4.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="TempWidgetV4"
        SizeToContent="WidthAndHeight"
        WindowStyle="None"
        AllowsTransparency="True"
        Background="Transparent"
        ResizeMode="NoResize"
        ShowInTaskbar="False"
        Topmost="True"
        MouseEnter="Window_MouseEnter"
        MouseLeave="Window_MouseLeave">

    <Window.Resources>
        <FontFamily x:Key="WidgetFont">pack://application:,,,/Fonts/#Nunito</FontFamily>

        <!-- Widget tasarım diline birebir uyumlu, yuvarlak köşeli koyu detay ipucu (ToolTip) -->
        <Style TargetType="ToolTip">
            <Setter Property="OverridesDefaultStyle" Value="True"/>
            <Setter Property="HasDropShadow" Value="True"/>
            <Setter Property="Placement" Value="Mouse"/>
            <Setter Property="FontFamily" Value="{StaticResource WidgetFont}"/>
            <Setter Property="FontSize" Value="11.5"/>
            <Setter Property="Foreground" Value="#E2E8F0"/>
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="ToolTip">
                        <Border Background="#F212151C"
                                BorderBrush="#664A5568"
                                BorderThickness="1"
                                CornerRadius="10"
                                Padding="10,7"
                                SnapsToDevicePixels="True">
                            <Border.Effect>
                                <DropShadowEffect Color="Black" BlurRadius="14" ShadowDepth="3" Opacity="0.5"/>
                            </Border.Effect>
                            <ContentPresenter/>
                        </Border>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
    </Window.Resources>

    <Grid x:Name="OuterRoot" Background="Transparent" SnapsToDevicePixels="True">
    <StackPanel x:Name="RootStack"
                Orientation="Vertical"
                Background="Transparent"
                SnapsToDevicePixels="True">
        <StackPanel.LayoutTransform>
            <ScaleTransform x:Name="WidgetScaleTransform" ScaleX="1" ScaleY="1"/>
        </StackPanel.LayoutTransform>

        <!-- TEK KART 4 SATIR MODU: Sıcaklıklar üstte (CPU / GPU / DSK), RAM % en altta (76x88) -->
        <Grid x:Name="UnifiedCard" Width="76" Height="88" Visibility="Collapsed">
            <Border x:Name="UnifiedBgLayer"
                    Background="#E612151C"
                    BorderBrush="#554A5568"
                    BorderThickness="1"
                    CornerRadius="12"
                    SnapsToDevicePixels="True"/>

            <Grid x:Name="UnifiedContentLayer" Margin="8,5,8,5">
                <Grid.RowDefinitions>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="1"/>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="1"/>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="1"/>
                    <RowDefinition Height="*"/>
                </Grid.RowDefinitions>

                <Grid Grid.Row="0">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="*"/>
                        <ColumnDefinition Width="10"/>
                    </Grid.ColumnDefinitions>
                    <TextBlock Grid.Column="0" Text="CPU" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#99CBD5E1" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="1" x:Name="UnifiedCpuText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13" FontWeight="Bold" Foreground="#4ADE80" HorizontalAlignment="Right" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="2" x:Name="UnifiedCpuUnit" Text="°" FontFamily="{StaticResource WidgetFont}" FontSize="11" FontWeight="Bold" Foreground="#4ADE80" Opacity="0.80" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="1,0,0,1" Visibility="Collapsed"/>
                </Grid>

                <Border Grid.Row="1" Background="#3262708B"/>

                <Grid Grid.Row="2">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="*"/>
                        <ColumnDefinition Width="10"/>
                    </Grid.ColumnDefinitions>
                    <TextBlock Grid.Column="0" Text="GPU" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#99CBD5E1" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="1" x:Name="UnifiedGpuText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13" FontWeight="Bold" Foreground="#4ADE80" HorizontalAlignment="Right" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="2" x:Name="UnifiedGpuUnit" Text="°" FontFamily="{StaticResource WidgetFont}" FontSize="11" FontWeight="Bold" Foreground="#4ADE80" Opacity="0.80" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="1,0,0,1" Visibility="Collapsed"/>
                </Grid>

                <Border Grid.Row="3" Background="#3262708B"/>

                <Grid Grid.Row="4">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="*"/>
                        <ColumnDefinition Width="10"/>
                    </Grid.ColumnDefinitions>
                    <TextBlock Grid.Column="0" Text="DSK" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#99CBD5E1" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="1" x:Name="UnifiedDiskText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13" FontWeight="Bold" Foreground="#4ADE80" HorizontalAlignment="Right" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="2" x:Name="UnifiedDiskUnit" Text="°" FontFamily="{StaticResource WidgetFont}" FontSize="11" FontWeight="Bold" Foreground="#4ADE80" Opacity="0.80" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="1,0,0,1" Visibility="Collapsed"/>
                </Grid>

                <Border Grid.Row="5" Background="#3262708B"/>

                <Grid Grid.Row="6">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="*"/>
                        <ColumnDefinition Width="10"/>
                    </Grid.ColumnDefinitions>
                    <TextBlock Grid.Column="0" Text="RAM" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#99CBD5E1" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="1" x:Name="UnifiedRamText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13" FontWeight="Bold" Foreground="#4ADE80" HorizontalAlignment="Right" VerticalAlignment="Center"/>
                    <TextBlock Grid.Column="2" x:Name="UnifiedRamUnit" Text="%" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#4ADE80" Opacity="0.75" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="1,1,0,0" Visibility="Collapsed"/>
                </Grid>
            </Grid>
        </Grid>

        <!-- 1. MODÜL: Ana CPU / GPU Kartı (Sabit 76x76 — Dil birliği için zarif ° birimli) -->
        <Grid x:Name="PrimaryCard" Width="76" Height="76">
            <Border x:Name="PrimaryBgLayer"
                    Background="#E612151C"
                    BorderBrush="#554A5568"
                    BorderThickness="1"
                    CornerRadius="12"
                    SnapsToDevicePixels="True"/>

            <Grid x:Name="PrimaryContentLayer" Margin="5">
                <Line X1="10" Y1="56" X2="56" Y2="10"
                      Stroke="#4462708B"
                      StrokeThickness="1"
                      SnapsToDevicePixels="True"/>

                <TextBlock Text="CPU"
                           FontFamily="{StaticResource WidgetFont}"
                           FontSize="8.5"
                           FontWeight="SemiBold"
                           Foreground="#99CBD5E1"
                           HorizontalAlignment="Left"
                           VerticalAlignment="Top"
                           Margin="2,1,0,0"/>

                <StackPanel Orientation="Horizontal"
                            HorizontalAlignment="Left"
                            VerticalAlignment="Top"
                            Margin="3,10,0,0">
                    <TextBlock x:Name="CpuTempText"
                               Text="--"
                               FontFamily="{StaticResource WidgetFont}"
                               FontSize="19"
                               FontWeight="Bold"
                               Foreground="#4ADE80"/>
                    <TextBlock x:Name="CpuTempUnit"
                               Text="°"
                               FontFamily="{StaticResource WidgetFont}"
                               FontSize="11.5"
                               FontWeight="Bold"
                               Foreground="#4ADE80"
                               Opacity="0.82"
                               VerticalAlignment="Top"
                               Margin="0,1,0,0"
                               Visibility="Collapsed"/>
                </StackPanel>

                <StackPanel Orientation="Horizontal"
                            HorizontalAlignment="Right"
                            VerticalAlignment="Bottom"
                            Margin="0,0,3,10">
                    <TextBlock x:Name="GpuTempText"
                               Text="--"
                               FontFamily="{StaticResource WidgetFont}"
                               FontSize="19"
                               FontWeight="Bold"
                               Foreground="#4ADE80"/>
                    <TextBlock x:Name="GpuTempUnit"
                               Text="°"
                               FontFamily="{StaticResource WidgetFont}"
                               FontSize="11.5"
                               FontWeight="Bold"
                               Foreground="#4ADE80"
                               Opacity="0.82"
                               VerticalAlignment="Top"
                               Margin="0,1,0,0"
                               Visibility="Collapsed"/>
                </StackPanel>

                <TextBlock Text="GPU"
                           FontFamily="{StaticResource WidgetFont}"
                           FontSize="8.5"
                           FontWeight="SemiBold"
                           Foreground="#99CBD5E1"
                           HorizontalAlignment="Right"
                           VerticalAlignment="Bottom"
                           Margin="0,0,2,1"/>
            </Grid>
        </Grid>

        <!-- 2. MODÜL: İsteğe Bağlı RAM % & En Sıcak Disk Kartı -->
        <Grid x:Name="SecondaryCard"
              Width="76"
              Height="46"
              Visibility="Collapsed"
              Margin="0,6,0,0">
            <Border x:Name="SecondaryBgLayer"
                    Background="#E612151C"
                    BorderBrush="#554A5568"
                    BorderThickness="1"
                    CornerRadius="12"
                    SnapsToDevicePixels="True"/>

            <Grid x:Name="SecondaryContentLayer">

                <!-- Stil 1A: İkiz Diyagonal Kare (76x76) — DSK sol üst (1. renk), RAM sağ alt (2. renk) -->
                <Grid x:Name="SecTwinGrid" Margin="5" Visibility="Collapsed">
                    <Line X1="10" Y1="56" X2="56" Y2="10"
                          Stroke="#4462708B"
                          StrokeThickness="1"
                          SnapsToDevicePixels="True"/>

                    <TextBlock Text="DSK"
                               FontFamily="{StaticResource WidgetFont}"
                               FontSize="8.5"
                               FontWeight="SemiBold"
                               Foreground="#99CBD5E1"
                               HorizontalAlignment="Left"
                               VerticalAlignment="Top"
                               Margin="2,1,0,0"/>

                    <StackPanel Orientation="Horizontal"
                                HorizontalAlignment="Left"
                                VerticalAlignment="Top"
                                Margin="3,10,0,0">
                        <TextBlock x:Name="TwinDiskText"
                                   Text="--"
                                   FontFamily="{StaticResource WidgetFont}"
                                   FontSize="18.5"
                                   FontWeight="Bold"
                                   Foreground="#4ADE80"/>
                        <TextBlock x:Name="TwinDiskUnit"
                                   Text="°"
                                   FontFamily="{StaticResource WidgetFont}"
                                   FontSize="11.5"
                                   FontWeight="Bold"
                                   Foreground="#4ADE80"
                                   Opacity="0.82"
                                   VerticalAlignment="Top"
                                   Margin="0,1,0,0"
                                   Visibility="Collapsed"/>
                    </StackPanel>

                    <StackPanel Orientation="Horizontal"
                                HorizontalAlignment="Right"
                                VerticalAlignment="Bottom"
                                Margin="0,0,3,10">
                        <TextBlock x:Name="TwinRamText"
                                   Text="--"
                                   FontFamily="{StaticResource WidgetFont}"
                                   FontSize="18.5"
                                   FontWeight="Bold"
                                   Foreground="#4ADE80"/>
                        <TextBlock x:Name="TwinRamUnit"
                                   Text="%"
                                   FontFamily="{StaticResource WidgetFont}"
                                   FontSize="9.5"
                                   FontWeight="SemiBold"
                                   Foreground="#4ADE80"
                                   Opacity="0.82"
                                   VerticalAlignment="Bottom"
                                   Margin="1,0,0,3"
                                   Visibility="Collapsed"/>
                    </StackPanel>

                    <TextBlock Text="RAM"
                               FontFamily="{StaticResource WidgetFont}"
                               FontSize="8.5"
                               FontWeight="SemiBold"
                               Foreground="#99CBD5E1"
                               HorizontalAlignment="Right"
                               VerticalAlignment="Bottom"
                               Margin="0,0,2,1"/>
                </Grid>

                <!-- Stil 1B (Dikey): Kompakt Kart (76x46) -->
                <Grid x:Name="SecCompactVertGrid" Margin="8,4,8,4" Visibility="Visible">
                    <Grid.RowDefinitions>
                        <RowDefinition Height="*"/>
                        <RowDefinition Height="1"/>
                        <RowDefinition Height="*"/>
                    </Grid.RowDefinitions>

                    <Grid Grid.Row="0">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="10"/>
                        </Grid.ColumnDefinitions>
                        <TextBlock Grid.Column="0" Text="DSK" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#99CBD5E1" VerticalAlignment="Center"/>
                        <TextBlock Grid.Column="1" x:Name="CompactVertDiskText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13.5" FontWeight="Bold" Foreground="#4ADE80" HorizontalAlignment="Right" VerticalAlignment="Center"/>
                        <TextBlock Grid.Column="2" x:Name="CompactVertDiskUnit" Text="°" FontFamily="{StaticResource WidgetFont}" FontSize="11" FontWeight="Bold" Foreground="#4ADE80" Opacity="0.80" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="1,0,0,1" Visibility="Collapsed"/>
                    </Grid>

                    <Border Grid.Row="1" Background="#3862708B"/>

                    <Grid Grid.Row="2">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="10"/>
                        </Grid.ColumnDefinitions>
                        <TextBlock Grid.Column="0" Text="RAM" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#99CBD5E1" VerticalAlignment="Center"/>
                        <TextBlock Grid.Column="1" x:Name="CompactVertRamText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13.5" FontWeight="Bold" Foreground="#4ADE80" HorizontalAlignment="Right" VerticalAlignment="Center"/>
                        <TextBlock Grid.Column="2" x:Name="CompactVertRamUnit" Text="%" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#4ADE80" Opacity="0.75" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="1,1,0,0" Visibility="Collapsed"/>
                    </Grid>
                </Grid>

                <!-- Stil 1B (Yatay): Kompakt Kart (56x76) -->
                <Grid x:Name="SecCompactHorizGrid" Margin="6,5,6,5" Visibility="Collapsed">
                    <Grid.RowDefinitions>
                        <RowDefinition Height="*"/>
                        <RowDefinition Height="1"/>
                        <RowDefinition Height="*"/>
                    </Grid.RowDefinitions>

                    <StackPanel Grid.Row="0" VerticalAlignment="Center" HorizontalAlignment="Center">
                        <TextBlock Text="DSK" FontFamily="{StaticResource WidgetFont}" FontSize="8" FontWeight="SemiBold" Foreground="#99CBD5E1" HorizontalAlignment="Center"/>
                        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center" Margin="0,-1,0,0">
                            <TextBlock x:Name="CompactHorizDiskText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13.5" FontWeight="Bold" Foreground="#4ADE80"/>
                            <TextBlock x:Name="CompactHorizDiskUnit" Text="°" FontFamily="{StaticResource WidgetFont}" FontSize="10.5" FontWeight="Bold" Foreground="#4ADE80" Opacity="0.80" VerticalAlignment="Top" Visibility="Collapsed"/>
                        </StackPanel>
                    </StackPanel>

                    <Border Grid.Row="1" Width="32" Background="#3862708B" HorizontalAlignment="Center"/>

                    <StackPanel Grid.Row="2" VerticalAlignment="Center" HorizontalAlignment="Center">
                        <TextBlock Text="RAM" FontFamily="{StaticResource WidgetFont}" FontSize="8" FontWeight="SemiBold" Foreground="#99CBD5E1" HorizontalAlignment="Center"/>
                        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center" Margin="0,-1,0,0">
                            <TextBlock x:Name="CompactHorizRamText" Text="--" FontFamily="{StaticResource WidgetFont}" FontSize="13.5" FontWeight="Bold" Foreground="#4ADE80"/>
                            <TextBlock x:Name="CompactHorizRamUnit" Text="%" FontFamily="{StaticResource WidgetFont}" FontSize="8.5" FontWeight="SemiBold" Foreground="#4ADE80" Opacity="0.75" VerticalAlignment="Bottom" Margin="1,0,0,2" Visibility="Collapsed"/>
                        </StackPanel>
                    </StackPanel>
                </Grid>

            </Grid>
        </Grid>

    </StackPanel>

    <!-- 4 Köşe Akıcı Ölçeklendirme Tutamaçları (1.0x - 2.0x; normalde görünmez, fare gelince belirir) -->
    <!-- Sol Üst -->
    <Border x:Name="GripTL" Tag="TL" Width="13" Height="13" HorizontalAlignment="Left" VerticalAlignment="Top"
            Background="Transparent" Cursor="SizeNWSE"
            MouseEnter="ResizeGrip_MouseEnter" MouseLeave="ResizeGrip_MouseLeave"
            MouseLeftButtonDown="ResizeGrip_MouseLeftButtonDown" MouseMove="ResizeGrip_MouseMove" MouseLeftButtonUp="ResizeGrip_MouseLeftButtonUp">
        <Canvas Width="11" Height="11" Opacity="0" IsHitTestVisible="False">
            <Line X1="2" Y1="7" X2="7" Y2="2" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
            <Line X1="2" Y1="4" X2="4" Y2="2" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
        </Canvas>
    </Border>

    <!-- Sağ Üst -->
    <Border x:Name="GripTR" Tag="TR" Width="13" Height="13" HorizontalAlignment="Right" VerticalAlignment="Top"
            Background="Transparent" Cursor="SizeNESW"
            MouseEnter="ResizeGrip_MouseEnter" MouseLeave="ResizeGrip_MouseLeave"
            MouseLeftButtonDown="ResizeGrip_MouseLeftButtonDown" MouseMove="ResizeGrip_MouseMove" MouseLeftButtonUp="ResizeGrip_MouseLeftButtonUp">
        <Canvas Width="11" Height="11" Opacity="0" IsHitTestVisible="False">
            <Line X1="4" Y1="2" X2="9" Y2="7" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
            <Line X1="7" Y1="2" X2="9" Y2="4" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
        </Canvas>
    </Border>

    <!-- Sol Alt -->
    <Border x:Name="GripBL" Tag="BL" Width="13" Height="13" HorizontalAlignment="Left" VerticalAlignment="Bottom"
            Background="Transparent" Cursor="SizeNESW"
            MouseEnter="ResizeGrip_MouseEnter" MouseLeave="ResizeGrip_MouseLeave"
            MouseLeftButtonDown="ResizeGrip_MouseLeftButtonDown" MouseMove="ResizeGrip_MouseMove" MouseLeftButtonUp="ResizeGrip_MouseLeftButtonUp">
        <Canvas Width="11" Height="11" Opacity="0" IsHitTestVisible="False">
            <Line X1="2" Y1="4" X2="7" Y2="9" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
            <Line X1="2" Y1="7" X2="4" Y2="9" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
        </Canvas>
    </Border>

    <!-- Sağ Alt -->
    <Border x:Name="GripBR" Tag="BR" Width="13" Height="13" HorizontalAlignment="Right" VerticalAlignment="Bottom"
            Background="Transparent" Cursor="SizeNWSE"
            MouseEnter="ResizeGrip_MouseEnter" MouseLeave="ResizeGrip_MouseLeave"
            MouseLeftButtonDown="ResizeGrip_MouseLeftButtonDown" MouseMove="ResizeGrip_MouseMove" MouseLeftButtonUp="ResizeGrip_MouseLeftButtonUp">
        <Canvas Width="11" Height="11" Opacity="0" IsHitTestVisible="False">
            <Line X1="4" Y1="9" X2="9" Y2="4" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
            <Line X1="7" Y1="9" X2="9" Y2="7" Stroke="#CBD5E1" StrokeThickness="1.2" StrokeStartLineCap="Round" StrokeEndLineCap="Round"/>
        </Canvas>
    </Border>
    </Grid>
</Window>
```

### 3.18. `TempWidgetV4/MainWindow.xaml.cs`
```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Win32;
using TempWidgetV4.Models;
using TempWidgetV4.Services;
using TempWidgetV4.UI;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace TempWidgetV4
{
    public partial class MainWindow : Window
    {
        private const int GwlExStyle = -20;
        private const int WsExTransparent = 0x00000020;
        private const int WsExToolWindow = 0x00000080;
        private const double ContentOpacityBoost = 0.30;
        private const double TwoDigitFontSize = 19.0;
        private const double ThreeDigitFontSize = 15.5;
        private const double ModuleGap = 6.0;
        private const double MinScale = 1.0;
        private const double MaxScale = 2.0;

        // Dinamik renk paleti ve sade 3 estetik tema
        private static readonly SolidColorBrush BrushGreen = FreezeBrush("#4ADE80");
        private static readonly SolidColorBrush BrushAmber = FreezeBrush("#FBBF24");
        private static readonly SolidColorBrush BrushRed = FreezeBrush("#F87171");
        private static readonly SolidColorBrush BrushNeutralSecondary = FreezeBrush("#CBD5E1");
        private static readonly SolidColorBrush BorderNormal = FreezeBrush("#554A5568");
        private static readonly SolidColorBrush BorderCritical = FreezeBrush("#E6EF4444");

        private sealed class StaticTheme
        {
            public string Key { get; }
            public string CpuHex { get; }
            public string GpuHex { get; }
            public SolidColorBrush CpuBrush { get; }
            public SolidColorBrush GpuBrush { get; }

            public StaticTheme(string key, string cpuHex, string gpuHex)
            {
                Key = key;
                CpuHex = cpuHex;
                GpuHex = gpuHex;
                CpuBrush = FreezeBrush(cpuHex);
                GpuBrush = FreezeBrush(gpuHex);
            }
        }

        private static readonly StaticTheme[] AestheticThemes =
        {
            new StaticTheme("OrangeGreen", "#FF9F43", "#3DDC97"),
            new StaticTheme("BlueOrange", "#38BDF8", "#FB923C"),
            new StaticTheme("BluePurple", "#42B8FF", "#B18AFF")
        };

        private readonly CancellationTokenSource pollCts = new CancellationTokenSource();
        private readonly WidgetSettings settings;
        private readonly HardwareMonitorService hardwareService;
        private readonly Task pollTask;

        private Forms.NotifyIcon? trayIcon;
        private Forms.ContextMenuStrip? sharedMenu;
        private Action? refreshMenuTexts;
        private AppStrings strings = AppStrings.FromSetting("Auto");

        private string currentLanguageSetting = "Auto";
        private double normalOpacity = 0.45;
        private bool hoverEnabled = true;
        private bool clickThrough;
        private bool autoGameLock = true;
        private bool isAutoLockedNow;
        private bool IsEffectivelyClickThrough => clickThrough || isAutoLockedNow;
        private string currentThemeKey = "Dynamic";
        private bool criticalBorderAlert = true;
        private string thermalProfileMode = "Auto";
        private string secondaryPosition = "Off";
        private string secondaryStyle = "Compact";
        private bool ssdNvmeOnly;
        private double widgetScale = 1.0;

        // 4 köşeden akıcı ölçeklendirme durumu
        private bool isResizing;
        private Border? activeResizeGrip;
        private string activeResizeCorner = "BR";
        private Drawing.Point resizeStartScreenPt;
        private double resizeStartScale = 1.0;
        private double resizeBaseWidth = 76.0;
        private double resizeBaseHeight = 76.0;
        private double resizeAnchorLeft;
        private double resizeAnchorTop;
        private double resizeAnchorRight;
        private double resizeAnchorBottom;

        private HardwareSnapshot lastSnapshot = new HardwareSnapshot();
        private ThermalProfile activeCpuProfile = ThermalProfiles.ResolveCpuProfile(null, "Auto");
        private ThermalProfile activeGpuProfile = ThermalProfiles.ResolveGpuProfile(null, "Auto");
        private bool isContextMenuOpen;
        private volatile bool isClosing;

        public MainWindow()
        {
            InitializeComponent();

            settings = WidgetSettings.Load();
            ApplyLoadedSettings();

            // Donanım açılışı arka planda yapılır; pencere 0 ms'de anında etkileşime hazır açılır.
            hardwareService = new HardwareMonitorService(IsSecondaryMetricsActive(), ssdNvmeOnly);

            InitializeTrayAndMenu();
            ApplyLanguage(currentLanguageSetting, save: false);

            SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
            Loaded += MainWindow_Loaded;
            pollTask = Task.Run(() => PollLoopAsync(pollCts.Token));
        }

        private static SolidColorBrush FreezeBrush(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        /// <summary>
        /// WinForms menülerinde tek '&' klavye kısayolu olarak yutulduğu için '&&' şeklinde kaçış uygular.
        /// </summary>
        private static string EscapeMenuText(string text)
        {
            return text.Replace("&", "&&");
        }

        private bool IsSecondaryOff()
        {
            return string.Equals(secondaryPosition, "Off", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsUnifiedMode()
        {
            return string.Equals(secondaryPosition, "Unified", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsSecondaryMetricsActive()
        {
            return !IsSecondaryOff();
        }

        private void ApplyLoadedSettings()
        {
            currentLanguageSetting = AppStrings.NormalizeLanguageSetting(settings.Language);
            strings = AppStrings.FromSetting(currentLanguageSetting);

            Topmost = settings.Topmost;
            hoverEnabled = settings.HoverEnabled;
            normalOpacity = Clamp(settings.NormalOpacity, 0.20, 1.0);
            clickThrough = settings.ClickThrough;
            autoGameLock = settings.AutoGameLock ?? true;
            currentThemeKey = NormalizeThemeKey(settings.ColorTheme);
            criticalBorderAlert = settings.CriticalBorderAlert;
            thermalProfileMode = NormalizeProfileMode(settings.ThermalProfileMode);
            secondaryPosition = NormalizeSecondaryPosition(settings.SecondaryPosition);
            secondaryStyle = NormalizeSecondaryStyle(settings.SecondaryStyle);
            ssdNvmeOnly = settings.SsdNvmeOnly;
            ApplyScale(settings.Scale <= 0 ? 1.0 : settings.Scale, save: false);

            ApplySecondaryLayout(preserveAnchor: false);

            if (settings.Left.HasValue && settings.Top.HasValue &&
                IsPositionOnScreen(settings.Left.Value, settings.Top.Value))
            {
                WindowStartupLocation = WindowStartupLocation.Manual;
                Left = settings.Left.Value;
                Top = settings.Top.Value;
            }
            else
            {
                ResetPosition(save: false);
            }

            AnimateLayersOpacity(fullBright: false, durationMs: 0);
        }

        private static string NormalizeThemeKey(string? key)
        {
            if (string.Equals(key, "Dynamic", StringComparison.OrdinalIgnoreCase))
                return "Dynamic";

            foreach (var t in AestheticThemes)
            {
                if (t.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
                    return t.Key;
            }

            return "Dynamic";
        }

        private static string NormalizeProfileMode(string? mode)
        {
            if (string.Equals(mode, "Cool", StringComparison.OrdinalIgnoreCase)) return "Cool";
            if (string.Equals(mode, "Hot", StringComparison.OrdinalIgnoreCase)) return "Hot";
            return "Auto";
        }

        private static string NormalizeSecondaryPosition(string? pos)
        {
            if (string.Equals(pos, "Unified", StringComparison.OrdinalIgnoreCase)) return "Unified";
            if (string.Equals(pos, "Bottom", StringComparison.OrdinalIgnoreCase)) return "Bottom";
            if (string.Equals(pos, "Top", StringComparison.OrdinalIgnoreCase)) return "Top";
            if (string.Equals(pos, "Right", StringComparison.OrdinalIgnoreCase)) return "Right";
            if (string.Equals(pos, "Left", StringComparison.OrdinalIgnoreCase)) return "Left";
            return "Off";
        }

        private static string NormalizeSecondaryStyle(string? style)
        {
            return string.Equals(style, "Twin", StringComparison.OrdinalIgnoreCase) ? "Twin" : "Compact";
        }

        private void ApplySecondaryLayout(bool preserveAnchor)
        {
            GetPrimaryOffset(out double oldOx, out double oldOy);
            double anchorX = Left + oldOx;
            double anchorY = Top + oldOy;

            RootStack.Children.Clear();

            if (IsUnifiedMode())
            {
                RootStack.Orientation = Orientation.Vertical;
                UnifiedCard.Visibility = Visibility.Visible;
                PrimaryCard.Visibility = Visibility.Collapsed;
                SecondaryCard.Visibility = Visibility.Collapsed;
                RootStack.Children.Add(UnifiedCard);
                RootStack.Children.Add(PrimaryCard);
                RootStack.Children.Add(SecondaryCard);
            }
            else if (IsSecondaryOff())
            {
                RootStack.Orientation = Orientation.Vertical;
                UnifiedCard.Visibility = Visibility.Collapsed;
                PrimaryCard.Visibility = Visibility.Visible;
                SecondaryCard.Visibility = Visibility.Collapsed;
                RootStack.Children.Add(UnifiedCard);
                RootStack.Children.Add(PrimaryCard);
                RootStack.Children.Add(SecondaryCard);
            }
            else
            {
                bool isHorizontal = secondaryPosition == "Left" || secondaryPosition == "Right";
                bool isTwin = secondaryStyle == "Twin";

                RootStack.Orientation = isHorizontal ? Orientation.Horizontal : Orientation.Vertical;
                UnifiedCard.Visibility = Visibility.Collapsed;
                PrimaryCard.Visibility = Visibility.Visible;
                SecondaryCard.Visibility = Visibility.Visible;

                if (isTwin)
                {
                    SecondaryCard.Width = 76;
                    SecondaryCard.Height = 76;
                    SecTwinGrid.Visibility = Visibility.Visible;
                    SecCompactVertGrid.Visibility = Visibility.Collapsed;
                    SecCompactHorizGrid.Visibility = Visibility.Collapsed;
                }
                else if (isHorizontal)
                {
                    SecondaryCard.Width = 56;
                    SecondaryCard.Height = 76;
                    SecTwinGrid.Visibility = Visibility.Collapsed;
                    SecCompactVertGrid.Visibility = Visibility.Collapsed;
                    SecCompactHorizGrid.Visibility = Visibility.Visible;
                }
                else
                {
                    SecondaryCard.Width = 76;
                    SecondaryCard.Height = 46;
                    SecTwinGrid.Visibility = Visibility.Collapsed;
                    SecCompactVertGrid.Visibility = Visibility.Visible;
                    SecCompactHorizGrid.Visibility = Visibility.Collapsed;
                }

                RootStack.Children.Add(UnifiedCard);

                if (secondaryPosition == "Bottom")
                {
                    SecondaryCard.Margin = new Thickness(0, ModuleGap, 0, 0);
                    RootStack.Children.Add(PrimaryCard);
                    RootStack.Children.Add(SecondaryCard);
                }
                else if (secondaryPosition == "Top")
                {
                    SecondaryCard.Margin = new Thickness(0, 0, 0, ModuleGap);
                    RootStack.Children.Add(SecondaryCard);
                    RootStack.Children.Add(PrimaryCard);
                }
                else if (secondaryPosition == "Right")
                {
                    SecondaryCard.Margin = new Thickness(ModuleGap, 0, 0, 0);
                    RootStack.Children.Add(PrimaryCard);
                    RootStack.Children.Add(SecondaryCard);
                }
                else // Left
                {
                    SecondaryCard.Margin = new Thickness(0, 0, ModuleGap, 0);
                    RootStack.Children.Add(SecondaryCard);
                    RootStack.Children.Add(PrimaryCard);
                }
            }

            if (preserveAnchor && IsLoaded)
            {
                GetPrimaryOffset(out double newOx, out double newOy);
                double targetLeft = anchorX - newOx;
                double targetTop = anchorY - newOy;

                var wa = SystemParameters.WorkArea;
                GetExpectedSize(out double expW, out double expH);
                if (targetLeft < SystemParameters.VirtualScreenLeft) targetLeft = wa.Left + 12;
                if (targetTop < SystemParameters.VirtualScreenTop) targetTop = wa.Top + 12;
                if (targetLeft + expW > SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth)
                    targetLeft = wa.Right - expW - 12;
                if (targetTop + expH > SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight)
                    targetTop = wa.Bottom - expH - 12;

                Left = targetLeft;
                Top = targetTop;
            }
        }

        private void ApplyScale(double scale, bool save = true)
        {
            widgetScale = Math.Round(Clamp(scale, MinScale, MaxScale), 3);
            WidgetScaleTransform.ScaleX = widgetScale;
            WidgetScaleTransform.ScaleY = widgetScale;

            if (save)
                SaveSettings();
        }

        private void GetPrimaryOffset(out double ox, out double oy)
        {
            ox = 0;
            oy = 0;
            if (IsSecondaryOff() || IsUnifiedMode())
                return;

            bool isTwin = secondaryStyle == "Twin";
            if (secondaryPosition == "Top")
                oy = ((isTwin ? 76 : 46) + ModuleGap) * widgetScale;
            else if (secondaryPosition == "Left")
                ox = ((isTwin ? 76 : 56) + ModuleGap) * widgetScale;
        }

        private void GetUnscaledSize(out double width, out double height)
        {
            if (IsUnifiedMode())
            {
                width = 76;
                height = 88;
                return;
            }

            if (IsSecondaryOff())
            {
                width = 76;
                height = 76;
                return;
            }

            bool isTwin = secondaryStyle == "Twin";
            if (secondaryPosition == "Left" || secondaryPosition == "Right")
            {
                width = 76 + ModuleGap + (isTwin ? 76 : 56);
                height = 76;
            }
            else
            {
                width = 76;
                height = 76 + ModuleGap + (isTwin ? 76 : 46);
            }
        }

        private void GetExpectedSize(out double width, out double height)
        {
            GetUnscaledSize(out double baseW, out double baseH);
            width = baseW * widgetScale;
            height = baseH * widgetScale;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await CheckAndPromptPawnIoAsync();
            }
            catch
            {
                // Beklenmedik hatada widget çalışmaya devam etsin.
            }
        }

        private async Task CheckAndPromptPawnIoAsync()
        {
            if (settings.SuppressPawnIoPrompt)
                return;

            if (await PawnIoManager.IsInstalledAsync())
                return;

            if (isClosing)
                return;

            var promptResult = WidgetDialogs.ShowPawnIoPrompt(this, strings);

            if (promptResult.DontAskAgain)
            {
                settings.SuppressPawnIoPrompt = true;
                SaveSettings();
                return;
            }

            if (!promptResult.ShouldInstall)
                return;

            bool installed = await PawnIoManager.TryInstallViaWingetAsync();
            if (isClosing)
                return;

            if (installed)
            {
                await Task.Run(() =>
                {
                    hardwareService.Reopen();
                    var snap = hardwareService.Poll(forceStorageUpdate: true);
                    DispatchSnapshot(snap);
                });

                WidgetDialogs.ShowMessage(
                    this,
                    strings.PawnIoInstalledTitle,
                    strings.PawnIoInstalledMessage,
                    strings.ButtonOk);
            }
            else
            {
                bool openSite = WidgetDialogs.ShowMessage(
                    this,
                    strings.PawnIoManualTitle,
                    strings.PawnIoManualMessage,
                    strings.ButtonOpenSite,
                    strings.ButtonClose,
                    isWarning: true);

                if (openSite)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo("https://pawnio.eu") { UseShellExecute = true });
                    }
                    catch
                    {
                        // Tarayıcı açılamazsa yoksay.
                    }
                }
            }
        }

        private async Task PollLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && !isClosing)
            {
                var snap = hardwareService.Poll();
                if (!token.IsCancellationRequested && !isClosing)
                    DispatchSnapshot(snap);

                try
                {
                    await Task.Delay(1000, token).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        private void DispatchSnapshot(HardwareSnapshot snap)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (isClosing)
                    return;

                lastSnapshot = snap;
                UpdateAutoGameLockState();
                RenderSnapshot();
            }));
        }

        private void RenderSnapshot()
        {
            activeCpuProfile = ThermalProfiles.ResolveCpuProfile(lastSnapshot.CpuName, thermalProfileMode);
            activeGpuProfile = ThermalProfiles.ResolveGpuProfile(lastSnapshot.GpuName, thermalProfileMode);

            bool isDynamic = currentThemeKey == "Dynamic";
            StaticTheme? staticTheme = isDynamic
                ? null
                : AestheticThemes.FirstOrDefault(t => t.Key == currentThemeKey) ?? AestheticThemes[0];

            ThermalLevel cpuLevel = lastSnapshot.CpuTemp.HasValue
                ? activeCpuProfile.Evaluate(lastSnapshot.CpuTemp.Value)
                : ThermalLevel.Normal;
            ThermalLevel gpuLevel = lastSnapshot.GpuTemp.HasValue
                ? activeGpuProfile.Evaluate(lastSnapshot.GpuTemp.Value)
                : ThermalLevel.Normal;
            ThermalLevel ramLevel = lastSnapshot.RamPercent.HasValue
                ? ThermalProfiles.RamUsageProfile.Evaluate(lastSnapshot.RamPercent.Value)
                : ThermalLevel.Normal;
            ThermalProfile diskProfile = ThermalProfiles.GetDiskProfile(lastSnapshot.MaxDiskKind);
            ThermalLevel diskLevel = lastSnapshot.MaxDiskTemp.HasValue
                ? diskProfile.Evaluate(lastSnapshot.MaxDiskTemp.Value)
                : ThermalLevel.Normal;

            var cpuBrush = ResolveMetricBrush(cpuLevel, isDynamic, staticTheme?.CpuBrush ?? BrushGreen);
            var gpuBrush = ResolveMetricBrush(gpuLevel, isDynamic, staticTheme?.GpuBrush ?? BrushGreen);
            // Estetik temalarda 2. modül aynı 2 tema rengini (DSK -> 1. renk, RAM -> 2. renk) kullanır.
            var diskBrush = ResolveMetricBrush(diskLevel, isDynamic, staticTheme?.CpuBrush ?? BrushGreen);
            var ramBrush = ResolveMetricBrush(ramLevel, isDynamic, staticTheme?.GpuBrush ?? BrushGreen);

            string cpuNum = lastSnapshot.CpuTemp.HasValue ? $"{Math.Round(lastSnapshot.CpuTemp.Value):0}" : "--";
            string gpuNum = lastSnapshot.GpuTemp.HasValue ? $"{Math.Round(lastSnapshot.GpuTemp.Value):0}" : "--";
            string ramNum = lastSnapshot.RamPercent.HasValue ? $"{Math.Round(lastSnapshot.RamPercent.Value):0}" : "--";
            string diskNum = lastSnapshot.MaxDiskTemp.HasValue ? $"{Math.Round(lastSnapshot.MaxDiskTemp.Value):0}" : "--";

            // Tek Kart 4 Satır Modu (76x88 — sabit birim sütunlu)
            if (IsUnifiedMode())
            {
                SetRowMetric(UnifiedCpuText, UnifiedCpuUnit, cpuNum, lastSnapshot.CpuTemp.HasValue, cpuBrush);
                SetRowMetric(UnifiedGpuText, UnifiedGpuUnit, gpuNum, lastSnapshot.GpuTemp.HasValue, gpuBrush);
                SetRowMetric(UnifiedDiskText, UnifiedDiskUnit, diskNum, lastSnapshot.MaxDiskTemp.HasValue, diskBrush);
                SetRowMetric(UnifiedRamText, UnifiedRamUnit, ramNum, lastSnapshot.RamPercent.HasValue, ramBrush);

                bool anyCritical = criticalBorderAlert &&
                    (cpuLevel == ThermalLevel.Critical || gpuLevel == ThermalLevel.Critical ||
                     ramLevel == ThermalLevel.Critical || diskLevel == ThermalLevel.Critical);
                ApplyCardBorderState(UnifiedBgLayer, anyCritical);
            }
            else
            {
                // 1. Kart: CPU & GPU (° birimi ile dil birliği)
                UpdatePrimaryTempText(CpuTempText, CpuTempUnit, lastSnapshot.CpuTemp);
                UpdatePrimaryTempText(GpuTempText, GpuTempUnit, lastSnapshot.GpuTemp);
                CpuTempText.Foreground = cpuBrush;
                CpuTempUnit.Foreground = cpuBrush;
                GpuTempText.Foreground = gpuBrush;
                GpuTempUnit.Foreground = gpuBrush;

                bool primaryCritical = criticalBorderAlert && (cpuLevel == ThermalLevel.Critical || gpuLevel == ThermalLevel.Critical);
                ApplyCardBorderState(PrimaryBgLayer, primaryCritical);

                // 2. Kart: RAM % & En Sıcak Disk
                if (!IsSecondaryOff())
                {
                    TwinRamText.Text = ramNum;
                    TwinRamText.FontSize = ramNum.Length >= 3 ? 15.5 : 18.5;
                    TwinRamUnit.Visibility = lastSnapshot.RamPercent.HasValue ? Visibility.Visible : Visibility.Collapsed;
                    TwinRamText.Foreground = ramBrush;
                    TwinRamUnit.Foreground = ramBrush;

                    TwinDiskText.Text = diskNum;
                    TwinDiskText.FontSize = diskNum.Length >= 3 ? 15.5 : 18.5;
                    TwinDiskUnit.Visibility = lastSnapshot.MaxDiskTemp.HasValue ? Visibility.Visible : Visibility.Collapsed;
                    TwinDiskText.Foreground = diskBrush;
                    TwinDiskUnit.Foreground = diskBrush;

                    SetRowMetric(CompactVertDiskText, CompactVertDiskUnit, diskNum, lastSnapshot.MaxDiskTemp.HasValue, diskBrush);
                    SetRowMetric(CompactVertRamText, CompactVertRamUnit, ramNum, lastSnapshot.RamPercent.HasValue, ramBrush);
                    SetRowMetric(CompactHorizDiskText, CompactHorizDiskUnit, diskNum, lastSnapshot.MaxDiskTemp.HasValue, diskBrush);
                    SetRowMetric(CompactHorizRamText, CompactHorizRamUnit, ramNum, lastSnapshot.RamPercent.HasValue, ramBrush);

                    bool secondaryCritical = criticalBorderAlert && (ramLevel == ThermalLevel.Critical || diskLevel == ThermalLevel.Critical);
                    ApplyCardBorderState(SecondaryBgLayer, secondaryCritical);
                }
            }

            UpdateWidgetTooltip();
        }

        private static void SetRowMetric(TextBlock valueTb, TextBlock unitTb, string valueText, bool hasValue, SolidColorBrush brush)
        {
            valueTb.Text = valueText;
            valueTb.Foreground = brush;
            unitTb.Foreground = brush;
            unitTb.Visibility = hasValue ? Visibility.Visible : Visibility.Collapsed;
        }

        private SolidColorBrush ResolveMetricBrush(ThermalLevel level, bool isDynamic, SolidColorBrush staticBrush)
        {
            if (isDynamic)
            {
                if (level == ThermalLevel.Critical) return BrushRed;
                if (level == ThermalLevel.Warning) return BrushAmber;
                return BrushGreen;
            }

            if (criticalBorderAlert && level == ThermalLevel.Critical)
                return BrushRed;

            return staticBrush;
        }

        private static void ApplyCardBorderState(Border bgLayer, bool isCritical)
        {
            bgLayer.BorderBrush = isCritical ? BorderCritical : BorderNormal;
            bgLayer.BorderThickness = isCritical ? new Thickness(1.3) : new Thickness(1);
        }

        private static void UpdatePrimaryTempText(TextBlock target, TextBlock unitTarget, float? temp)
        {
            if (!temp.HasValue)
            {
                target.FontSize = TwoDigitFontSize;
                target.Text = "--";
                unitTarget.Visibility = Visibility.Collapsed;
                return;
            }

            int rounded = (int)Math.Round(temp.Value);
            target.FontSize = rounded >= 100 ? ThreeDigitFontSize : TwoDigitFontSize;
            target.Text = rounded.ToString(CultureInfo.InvariantCulture);
            unitTarget.Visibility = Visibility.Visible;
        }

        private void UpdateWidgetTooltip()
        {
            // Yalnızca RAM GB detayı ve tek tek disk sıcaklıklarını göster (CPU/GPU zaten ekranda).
            if (!IsSecondaryMetricsActive())
            {
                RootStack.ToolTip = null;
                return;
            }

            var panel = new StackPanel { Orientation = Orientation.Vertical };
            bool anyRow = false;

            if (lastSnapshot.Disks.Count > 0)
            {
                foreach (var d in lastSnapshot.Disks)
                {
                    if (d.IsFilteredOut) continue;
                    string shortName = d.Name.Length > 26 ? d.Name.Substring(0, 26) + "…" : d.Name;
                    string rightVal = d.IsSleeping
                        ? strings.TooltipSleepingSuffix
                        : d.Temperature.HasValue ? $"{d.Temperature.Value:0}°C" : "--";

                    panel.Children.Add(CreateTooltipRow(shortName, rightVal, isMuted: d.IsSleeping));
                    anyRow = true;
                }
            }

            if (lastSnapshot.RamPercent.HasValue)
            {
                if (anyRow)
                {
                    panel.Children.Add(new Border
                    {
                        Height = 1,
                        Background = FreezeBrush("#3362708B"),
                        Margin = new Thickness(0, 4, 0, 4)
                    });
                }

                string ramVal = lastSnapshot.RamUsedGb.HasValue && lastSnapshot.RamTotalGb.HasValue
                    ? $"{lastSnapshot.RamPercent.Value:0}%  ({lastSnapshot.RamUsedGb.Value:0.0} / {lastSnapshot.RamTotalGb.Value:0.0} GB)"
                    : $"{lastSnapshot.RamPercent.Value:0}%";

                panel.Children.Add(CreateTooltipRow("RAM", ramVal, isMuted: false));
                anyRow = true;
            }

            RootStack.ToolTip = anyRow ? panel : null;
        }

        private static UIElement CreateTooltipRow(string leftLabel, string rightValue, bool isMuted)
        {
            var grid = new Grid { Margin = new Thickness(0, 1, 0, 1) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var left = new TextBlock
            {
                Text = leftLabel,
                Foreground = FreezeBrush("#94A3B8"),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(left, 0);

            var right = new TextBlock
            {
                Text = rightValue,
                Foreground = isMuted ? FreezeBrush("#64748B") : FreezeBrush("#F1F5F9"),
                FontWeight = isMuted ? FontWeights.Normal : FontWeights.SemiBold,
                FontSize = 11.5,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(right, 2);

            grid.Children.Add(left);
            grid.Children.Add(right);
            return grid;
        }

        private void ApplyLanguage(string? languageSetting, bool save = true)
        {
            currentLanguageSetting = AppStrings.NormalizeLanguageSetting(languageSetting);
            strings = AppStrings.FromSetting(currentLanguageSetting);

            refreshMenuTexts?.Invoke();
            UpdateTrayTooltip();
            UpdateWidgetTooltip();

            if (save)
                SaveSettings();
        }

        private void ApplyColorTheme(string themeKey, bool save = true)
        {
            currentThemeKey = NormalizeThemeKey(themeKey);
            RenderSnapshot();
            RefreshTrayIconGraphic();

            if (save)
                SaveSettings();
        }

        private void RefreshTrayIconGraphic()
        {
            if (trayIcon == null)
                return;

            string cpuHex = "#FF9F43";
            string gpuHex = "#3DDC97";
            if (currentThemeKey != "Dynamic")
            {
                var st = AestheticThemes.FirstOrDefault(t => t.Key == currentThemeKey) ?? AestheticThemes[0];
                cpuHex = st.CpuHex;
                gpuHex = st.GpuHex;
            }

            var oldIcon = trayIcon.Icon;
            trayIcon.Icon = CreateTrayIcon(cpuHex, gpuHex);
            oldIcon?.Dispose();
        }

        private void SetSecondaryPosition(string pos)
        {
            secondaryPosition = NormalizeSecondaryPosition(pos);
            ApplySecondaryLayout(preserveAnchor: true);
            RenderSnapshot();
            SaveSettings();

            bool active = IsSecondaryMetricsActive();
            bool onlySsd = ssdNvmeOnly;

            // Disk sensör taramasını tamamen arka planda yap; arayüz 1 ms bile donmasın!
            Task.Run(() =>
            {
                hardwareService.ConfigureSecondary(active, onlySsd);
                if (active)
                {
                    var snap = hardwareService.Poll(forceStorageUpdate: true);
                    DispatchSnapshot(snap);
                }
            });
        }

        private void SetSecondaryStyle(string style)
        {
            secondaryStyle = NormalizeSecondaryStyle(style);
            ApplySecondaryLayout(preserveAnchor: true);
            RenderSnapshot();
            SaveSettings();
        }

        private void SetSsdNvmeOnly(bool onlySsd)
        {
            ssdNvmeOnly = onlySsd;
            SaveSettings();

            bool active = IsSecondaryMetricsActive();
            Task.Run(() =>
            {
                hardwareService.ConfigureSecondary(active, onlySsd);
                if (active)
                {
                    var snap = hardwareService.Poll(forceStorageUpdate: true);
                    DispatchSnapshot(snap);
                }
            });
        }

        private void SetThermalProfileMode(string mode)
        {
            thermalProfileMode = NormalizeProfileMode(mode);
            RenderSnapshot();
            SaveSettings();
        }

        private void SetCriticalBorderAlert(bool enabled)
        {
            criticalBorderAlert = enabled;
            RenderSnapshot();
            SaveSettings();
        }

        private void SystemEvents_DisplaySettingsChanged(object? sender, EventArgs e)
        {
            if (isClosing)
                return;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!isClosing && !IsPositionOnScreen(Left, Top))
                    ResetPosition(save: true);
            }));
        }

        private bool IsPositionOnScreen(double left, double top)
        {
            GetExpectedSize(out double w, out double h);
            double vLeft = SystemParameters.VirtualScreenLeft;
            double vTop = SystemParameters.VirtualScreenTop;
            double vRight = vLeft + SystemParameters.VirtualScreenWidth;
            double vBottom = vTop + SystemParameters.VirtualScreenHeight;

            return left >= vLeft - 20 &&
                   top >= vTop - 20 &&
                   left + w <= vRight + 20 &&
                   top + h <= vBottom + 20;
        }

        private void ResetPosition(bool save = true)
        {
            GetExpectedSize(out double w, out _);
            var workArea = SystemParameters.WorkArea;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = workArea.Right - w - 20;
            Top = workArea.Top + 20;

            if (save)
                SaveSettings();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            ApplyWindowExtendedStyles();
        }

        private void ApplyWindowExtendedStyles()
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero)
                return;

            int style = GetWindowLong(hwnd, GwlExStyle);
            style |= WsExToolWindow;

            if (IsEffectivelyClickThrough)
                style |= WsExTransparent;
            else
                style &= ~WsExTransparent;

            SetWindowLong(hwnd, GwlExStyle, style);
            UpdateTrayTooltip();
        }

        private void UpdateAutoGameLockState()
        {
            if (isClosing)
                return;

            var hwnd = new WindowInteropHelper(this).Handle;
            bool shouldAutoLock =
                autoGameLock &&
                !clickThrough &&
                !isContextMenuOpen &&
                !isResizing &&
                hwnd != IntPtr.Zero &&
                FullscreenDetector.IsFullscreenAppActive(hwnd);

            if (shouldAutoLock == isAutoLockedNow)
                return;

            isAutoLockedNow = shouldAutoLock;
            ApplyWindowExtendedStyles();

            if (isAutoLockedNow)
                AnimateLayersOpacity(fullBright: false);
        }

        private void AnimateLayersOpacity(bool fullBright, int durationMs = 140)
        {
            double bgTarget = fullBright ? 1.0 : normalOpacity;
            double contentTarget = fullBright ? 1.0 : Math.Min(1.0, normalOpacity + ContentOpacityBoost);

            UIElement[] bgLayers = { PrimaryBgLayer, SecondaryBgLayer, UnifiedBgLayer };
            UIElement[] contentLayers = { PrimaryContentLayer, SecondaryContentLayer, UnifiedContentLayer };

            if (durationMs <= 0)
            {
                foreach (var el in bgLayers) { el.BeginAnimation(OpacityProperty, null); el.Opacity = bgTarget; }
                foreach (var el in contentLayers) { el.BeginAnimation(OpacityProperty, null); el.Opacity = contentTarget; }
                return;
            }

            var duration = TimeSpan.FromMilliseconds(durationMs);
            var ease = new QuadraticEase { EasingMode = EasingMode.EaseOut };

            foreach (var el in bgLayers)
                el.BeginAnimation(OpacityProperty, new DoubleAnimation(bgTarget, duration) { EasingFunction = ease });
            foreach (var el in contentLayers)
                el.BeginAnimation(OpacityProperty, new DoubleAnimation(contentTarget, duration) { EasingFunction = ease });
        }

        private void SetTopmost(bool enabled)
        {
            Topmost = enabled;
            SaveSettings();
        }

        private void SetClickThrough(bool enabled)
        {
            clickThrough = enabled;
            if (clickThrough)
                isAutoLockedNow = false;

            ApplyWindowExtendedStyles();

            if (IsEffectivelyClickThrough)
                AnimateLayersOpacity(fullBright: false);

            SaveSettings();
        }

        private void SetAutoGameLock(bool enabled)
        {
            autoGameLock = enabled;
            if (!autoGameLock && isAutoLockedNow)
            {
                isAutoLockedNow = false;
                ApplyWindowExtendedStyles();
            }
            else if (autoGameLock)
            {
                UpdateAutoGameLockState();
            }

            SaveSettings();
        }

        private void SetHoverEnabled(bool enabled)
        {
            hoverEnabled = enabled;

            if (hoverEnabled && IsMouseOver && !IsEffectivelyClickThrough)
                AnimateLayersOpacity(fullBright: true);
            else if (!isContextMenuOpen)
                AnimateLayersOpacity(fullBright: false);

            SaveSettings();
        }

        private void SetNormalOpacity(double value)
        {
            normalOpacity = Clamp(value, 0.20, 1.0);

            if (!hoverEnabled || !IsMouseOver || IsEffectivelyClickThrough)
                AnimateLayersOpacity(fullBright: false);

            SaveSettings();
        }

        private async Task<bool> SetStartWithWindowsAsync(bool enabled)
        {
            string desc = strings.StartupTaskDescription;
            bool success = await Task.Run(() => enabled
                ? StartupTaskManager.Enable(desc)
                : StartupTaskManager.Disable());

            if (!success && !isClosing)
            {
                WidgetDialogs.ShowMessage(
                    this,
                    strings.StartupDialogTitle,
                    enabled ? strings.StartupEnableFailed : strings.StartupDisableFailed,
                    strings.ButtonOk,
                    isWarning: true);
            }

            return success;
        }

        private void SaveSettings()
        {
            settings.Left = Left;
            settings.Top = Top;
            settings.NormalOpacity = normalOpacity;
            settings.Topmost = Topmost;
            settings.HoverEnabled = hoverEnabled;
            settings.ClickThrough = clickThrough;
            settings.AutoGameLock = autoGameLock;
            settings.ColorTheme = currentThemeKey;
            settings.CriticalBorderAlert = criticalBorderAlert;
            settings.ThermalProfileMode = thermalProfileMode;
            settings.SecondaryPosition = secondaryPosition;
            settings.SecondaryStyle = secondaryStyle;
            settings.SsdNvmeOnly = ssdNvmeOnly;
            settings.Language = currentLanguageSetting;
            settings.Scale = widgetScale;
            settings.Save();
        }

        // Fare Etkileşimleri & Köşe Ölçeklendirme
        private void Window_MouseEnter(object sender, MouseEventArgs e)
        {
            if (hoverEnabled && !IsEffectivelyClickThrough)
                AnimateLayersOpacity(fullBright: true);
        }

        private void Window_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!isContextMenuOpen && !isResizing)
                AnimateLayersOpacity(fullBright: false);
        }

        private void ResizeGrip_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!IsEffectivelyClickThrough && sender is Border grip && grip.Child is UIElement visual)
                visual.BeginAnimation(OpacityProperty, new DoubleAnimation(0.75, TimeSpan.FromMilliseconds(120)));
        }

        private void ResizeGrip_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!isResizing && sender is Border grip && grip.Child is UIElement visual)
                visual.BeginAnimation(OpacityProperty, new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(150)));
        }

        private void ResizeGrip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (IsEffectivelyClickThrough || !(sender is Border grip))
                return;

            e.Handled = true;
            string corner = grip.Tag as string ?? "BR";
            GetUnscaledSize(out double baseW, out double baseH);
            double curW = baseW * widgetScale;
            double curH = baseH * widgetScale;

            // Herhangi bir köşeye çift tıklama ile karşı köşeyi sabit tutarak 1.0x orijinal boyuta dön.
            if (e.ClickCount == 2)
            {
                double right = Left + curW;
                double bottom = Top + curH;
                ApplyScale(1.0, save: false);

                if (corner == "TL" || corner == "BL")
                    Left = right - baseW;
                if (corner == "TL" || corner == "TR")
                    Top = bottom - baseH;

                SaveSettings();
                return;
            }

            isResizing = true;
            activeResizeGrip = grip;
            activeResizeCorner = corner;
            resizeStartScreenPt = Forms.Control.MousePosition;
            resizeStartScale = widgetScale;
            resizeBaseWidth = baseW;
            resizeBaseHeight = baseH;
            resizeAnchorLeft = Left;
            resizeAnchorTop = Top;
            resizeAnchorRight = Left + curW;
            resizeAnchorBottom = Top + curH;

            grip.CaptureMouse();
        }

        private void ResizeGrip_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isResizing)
                return;

            var now = Forms.Control.MousePosition;
            // DPI ölçeğini dikkate alarak mantıksal piksel farkını hesapla.
            var source = PresentationSource.FromVisual(this);
            double dpiX = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
            double dpiY = source?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;

            double rawDx = (now.X - resizeStartScreenPt.X) / dpiX;
            double rawDy = (now.Y - resizeStartScreenPt.Y) / dpiY;

            // Sol köşelerde sola çekmek (+), üst köşelerde yukarı çekmek (+) büyütür.
            double dx = (activeResizeCorner == "TL" || activeResizeCorner == "BL") ? -rawDx : rawDx;
            double dy = (activeResizeCorner == "TL" || activeResizeCorner == "TR") ? -rawDy : rawDy;

            double scaleX = (resizeBaseWidth * resizeStartScale + dx) / resizeBaseWidth;
            double scaleY = (resizeBaseHeight * resizeStartScale + dy) / resizeBaseHeight;
            double target = (scaleX + scaleY) * 0.5;

            ApplyScale(target, save: false);

            // Karşı köşeyi ekranda sabit tutarak pencere konumunu güncelle.
            double newW = resizeBaseWidth * widgetScale;
            double newH = resizeBaseHeight * widgetScale;

            Left = (activeResizeCorner == "TL" || activeResizeCorner == "BL")
                ? resizeAnchorRight - newW
                : resizeAnchorLeft;

            Top = (activeResizeCorner == "TL" || activeResizeCorner == "TR")
                ? resizeAnchorBottom - newH
                : resizeAnchorTop;
        }

        private void ResizeGrip_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!isResizing)
                return;

            e.Handled = true;
            isResizing = false;
            if (activeResizeGrip != null)
            {
                activeResizeGrip.ReleaseMouseCapture();
                if (!activeResizeGrip.IsMouseOver && activeResizeGrip.Child is UIElement visual)
                    visual.BeginAnimation(OpacityProperty, new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(150)));
                activeResizeGrip = null;
            }

            SaveSettings();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);

            if (!IsEffectivelyClickThrough && !isResizing && e.ButtonState == MouseButtonState.Pressed)
            {
                try
                {
                    DragMove();
                    SaveSettings();
                }
                catch (InvalidOperationException)
                {
                    // Hızlı tıklamada sürükleme iptal olursa yoksay.
                }
            }
        }

        protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseRightButtonUp(e);

            if (!IsEffectivelyClickThrough && sharedMenu != null)
            {
                e.Handled = true;
                ShowSharedContextMenuAtCursor();
            }
        }

        private void ShowSharedContextMenuAtCursor()
        {
            if (sharedMenu == null || isClosing)
                return;

            sharedMenu.Show(Forms.Control.MousePosition);
            if (sharedMenu.Handle != IntPtr.Zero)
                SetForegroundWindow(sharedMenu.Handle);
        }

        // Ortak 11 Satırlık Kompakt Koyu Menü ve Sistem Tepsisi
        private void InitializeTrayAndMenu()
        {
            var darkBg = Drawing.Color.FromArgb(30, 34, 44);
            var lightText = Drawing.Color.FromArgb(240, 242, 248);
            var darkRenderer = new DarkMenuRenderer();

            var menu = new Forms.ContextMenuStrip
            {
                Renderer = darkRenderer,
                BackColor = darkBg,
                ForeColor = lightText,
                Font = new Drawing.Font("Segoe UI", 9.5f)
            };

            void StyleDropDown(Forms.ToolStripMenuItem rootItem)
            {
                // .NET Framework 4.8'de alt menülerin açık mavi varsayılan hover'a düşmesini önlemek için Renderer açıkça atanır.
                rootItem.DropDown.Renderer = darkRenderer;
                rootItem.DropDown.BackColor = darkBg;
                rootItem.DropDown.ForeColor = lightText;
                rootItem.DropDown.Opened += (_, _) => ApplyRoundedCorners(rootItem.DropDown.Handle);
            }

            // 1-3: Davranış
            var topmostItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            topmostItem.Click += (_, _) => Dispatcher.Invoke(() => SetTopmost(topmostItem.Checked));

            var lockItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            lockItem.Click += (_, _) => Dispatcher.Invoke(() => SetClickThrough(lockItem.Checked));

            var autoLockItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            autoLockItem.Click += (_, _) => Dispatcher.Invoke(() => SetAutoGameLock(autoLockItem.Checked));

            var startupItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            startupItem.Click += (_, _) => _ = Dispatcher.InvokeAsync(async () =>
            {
                bool target = startupItem.Checked;
                bool ok = await SetStartWithWindowsAsync(target);
                if (!ok)
                    startupItem.Checked = !target;
            });

            // 4: Hover
            var hoverItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            hoverItem.Click += (_, _) => Dispatcher.Invoke(() => SetHoverEnabled(hoverItem.Checked));

            // 5: Opaklık
            var opacityRoot = new Forms.ToolStripMenuItem();
            StyleDropDown(opacityRoot);
            double[] opacityLevels = { 0.20, 0.30, 0.45, 0.60, 0.80, 1.00 };
            var opacityItems = new List<(Forms.ToolStripMenuItem Item, double Value)>();
            foreach (double level in opacityLevels)
            {
                var opt = new Forms.ToolStripMenuItem();
                double captured = level;
                opt.Click += (_, _) => Dispatcher.Invoke(() => SetNormalOpacity(captured));
                opacityRoot.DropDownItems.Add(opt);
                opacityItems.Add((opt, captured));
            }

            // 6: Renk & Uyarı
            var colorAlertRoot = new Forms.ToolStripMenuItem();
            StyleDropDown(colorAlertRoot);

            var themeItems = new List<(Forms.ToolStripMenuItem Item, string Key)>();
            var dynOpt = new Forms.ToolStripMenuItem();
            dynOpt.Click += (_, _) => Dispatcher.Invoke(() => ApplyColorTheme("Dynamic"));
            colorAlertRoot.DropDownItems.Add(dynOpt);
            themeItems.Add((dynOpt, "Dynamic"));

            colorAlertRoot.DropDownItems.Add(new Forms.ToolStripSeparator());

            foreach (var t in AestheticThemes)
            {
                var opt = new Forms.ToolStripMenuItem();
                string capturedKey = t.Key;
                opt.Click += (_, _) => Dispatcher.Invoke(() => ApplyColorTheme(capturedKey));
                colorAlertRoot.DropDownItems.Add(opt);
                themeItems.Add((opt, capturedKey));
            }

            colorAlertRoot.DropDownItems.Add(new Forms.ToolStripSeparator());

            var critAlertItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            critAlertItem.Click += (_, _) => Dispatcher.Invoke(() => SetCriticalBorderAlert(critAlertItem.Checked));
            colorAlertRoot.DropDownItems.Add(critAlertItem);

            colorAlertRoot.DropDownItems.Add(new Forms.ToolStripSeparator());

            var profHeader = new Forms.ToolStripMenuItem { Enabled = false };
            colorAlertRoot.DropDownItems.Add(profHeader);

            var profAutoItem = new Forms.ToolStripMenuItem();
            profAutoItem.Click += (_, _) => Dispatcher.Invoke(() => SetThermalProfileMode("Auto"));
            var profCoolItem = new Forms.ToolStripMenuItem();
            profCoolItem.Click += (_, _) => Dispatcher.Invoke(() => SetThermalProfileMode("Cool"));
            var profHotItem = new Forms.ToolStripMenuItem();
            profHotItem.Click += (_, _) => Dispatcher.Invoke(() => SetThermalProfileMode("Hot"));
            colorAlertRoot.DropDownItems.AddRange(new Forms.ToolStripItem[] { profAutoItem, profCoolItem, profHotItem });

            // 7: RAM & Disk Modülü (Tek Kart 4 Satır dahil!)
            var secondaryRoot = new Forms.ToolStripMenuItem();
            StyleDropDown(secondaryRoot);

            var posHeader = new Forms.ToolStripMenuItem { Enabled = false };
            secondaryRoot.DropDownItems.Add(posHeader);

            var posItems = new List<(Forms.ToolStripMenuItem Item, string Pos)>();
            foreach (string p in new[] { "Off", "Unified", "Bottom", "Top", "Right", "Left" })
            {
                var opt = new Forms.ToolStripMenuItem();
                string capturedPos = p;
                opt.Click += (_, _) => Dispatcher.Invoke(() => SetSecondaryPosition(capturedPos));
                secondaryRoot.DropDownItems.Add(opt);
                posItems.Add((opt, capturedPos));
            }

            secondaryRoot.DropDownItems.Add(new Forms.ToolStripSeparator());

            var styleHeader = new Forms.ToolStripMenuItem { Enabled = false };
            secondaryRoot.DropDownItems.Add(styleHeader);

            var styleCompactItem = new Forms.ToolStripMenuItem();
            styleCompactItem.Click += (_, _) => Dispatcher.Invoke(() => SetSecondaryStyle("Compact"));
            var styleTwinItem = new Forms.ToolStripMenuItem();
            styleTwinItem.Click += (_, _) => Dispatcher.Invoke(() => SetSecondaryStyle("Twin"));
            secondaryRoot.DropDownItems.AddRange(new Forms.ToolStripItem[] { styleCompactItem, styleTwinItem });

            secondaryRoot.DropDownItems.Add(new Forms.ToolStripSeparator());

            var ssdOnlyItem = new Forms.ToolStripMenuItem { CheckOnClick = true };
            ssdOnlyItem.Click += (_, _) => Dispatcher.Invoke(() => SetSsdNvmeOnly(ssdOnlyItem.Checked));
            secondaryRoot.DropDownItems.Add(ssdOnlyItem);

            // 8: Dil
            var langRoot = new Forms.ToolStripMenuItem();
            StyleDropDown(langRoot);
            var langItems = new List<(Forms.ToolStripMenuItem Item, string Tag)>();
            foreach (string l in new[] { "Auto", "en", "tr" })
            {
                var opt = new Forms.ToolStripMenuItem();
                string capturedLang = l;
                opt.Click += (_, _) => Dispatcher.Invoke(() => ApplyLanguage(capturedLang));
                langRoot.DropDownItems.Add(opt);
                langItems.Add((opt, capturedLang));
            }

            // 9-11: Yardımcı & Çıkış
            var resetItem = new Forms.ToolStripMenuItem();
            resetItem.Click += (_, _) => Dispatcher.Invoke(() => ResetPosition());

            var diagItem = new Forms.ToolStripMenuItem();
            diagItem.Click += (_, _) => Dispatcher.Invoke(ShowSensorDiagnostics);

            var exitItem = new Forms.ToolStripMenuItem();
            exitItem.Click += (_, _) => Dispatcher.Invoke(Close);

            menu.Items.AddRange(new Forms.ToolStripItem[]
            {
                topmostItem,
                lockItem,
                autoLockItem,
                startupItem,
                new Forms.ToolStripSeparator(),
                hoverItem,
                opacityRoot,
                colorAlertRoot,
                secondaryRoot,
                langRoot,
                new Forms.ToolStripSeparator(),
                resetItem,
                diagItem,
                new Forms.ToolStripSeparator(),
                exitItem
            });

            refreshMenuTexts = () =>
            {
                topmostItem.Text = EscapeMenuText(strings.MenuTopmost);
                lockItem.Text = EscapeMenuText(strings.MenuClickThrough);
                autoLockItem.Text = EscapeMenuText(strings.MenuAutoGameLock);
                startupItem.Text = EscapeMenuText(strings.MenuStartWithWindows);
                hoverItem.Text = EscapeMenuText(strings.MenuHover);
                opacityRoot.Text = EscapeMenuText(strings.MenuOpacity);
                colorAlertRoot.Text = EscapeMenuText(strings.MenuColorAndAlerts);
                secondaryRoot.Text = EscapeMenuText(strings.MenuSecondaryModule);
                langRoot.Text = EscapeMenuText(strings.MenuLanguage);
                resetItem.Text = EscapeMenuText(strings.MenuResetPosition);
                diagItem.Text = EscapeMenuText(strings.MenuDiagnostics);
                exitItem.Text = EscapeMenuText(strings.MenuExit);

                foreach (var (item, value) in opacityItems)
                {
                    int bgPct = (int)Math.Round(value * 100);
                    int textPct = (int)Math.Round(Math.Min(1.0, value + ContentOpacityBoost) * 100);
                    item.Text = EscapeMenuText(strings.FormatOpacityOption(bgPct, textPct));
                }

                foreach (var (item, key) in themeItems)
                    item.Text = EscapeMenuText(strings.GetThemeLabel(key));

                critAlertItem.Text = EscapeMenuText(strings.MenuCriticalBorderAlert);
                profHeader.Text = EscapeMenuText(strings.MenuProfileHeader);
                var autoCpu = ThermalProfiles.ResolveCpuProfile(lastSnapshot.CpuName, "Auto");
                profAutoItem.Text = EscapeMenuText(strings.MenuProfileAuto(autoCpu.ProfileName));
                profCoolItem.Text = EscapeMenuText(strings.MenuProfileCool);
                profHotItem.Text = EscapeMenuText(strings.MenuProfileHot);

                posHeader.Text = EscapeMenuText(strings.MenuPositionHeader);
                foreach (var (item, pos) in posItems)
                {
                    string raw = pos switch
                    {
                        "Unified" => strings.MenuPosUnified,
                        "Bottom" => strings.MenuPosBottom,
                        "Top" => strings.MenuPosTop,
                        "Right" => strings.MenuPosRight,
                        "Left" => strings.MenuPosLeft,
                        _ => strings.MenuPosOff
                    };
                    item.Text = EscapeMenuText(raw);
                }

                styleHeader.Text = EscapeMenuText(strings.MenuStyleHeader);
                styleCompactItem.Text = EscapeMenuText(strings.MenuStyleCompact);
                styleTwinItem.Text = EscapeMenuText(strings.MenuStyleTwin);
                ssdOnlyItem.Text = EscapeMenuText(strings.MenuSsdNvmeOnly);

                foreach (var (item, tag) in langItems)
                {
                    string raw = tag switch
                    {
                        "en" => strings.MenuLanguageEnglish,
                        "tr" => strings.MenuLanguageTurkish,
                        _ => strings.MenuLanguageAuto
                    };
                    item.Text = EscapeMenuText(raw);
                }
            };

            menu.Opening += (_, _) =>
            {
                isContextMenuOpen = true;
                refreshMenuTexts?.Invoke();

                topmostItem.Checked = Topmost;
                lockItem.Checked = clickThrough;
                autoLockItem.Checked = autoGameLock;
                startupItem.Checked = StartupTaskManager.IsEnabled();
                hoverItem.Checked = hoverEnabled;

                foreach (var (item, value) in opacityItems)
                    item.Checked = Math.Abs(value - normalOpacity) < 0.01;

                foreach (var (item, key) in themeItems)
                    item.Checked = key.Equals(currentThemeKey, StringComparison.OrdinalIgnoreCase);

                critAlertItem.Checked = criticalBorderAlert;
                profAutoItem.Checked = thermalProfileMode == "Auto";
                profCoolItem.Checked = thermalProfileMode == "Cool";
                profHotItem.Checked = thermalProfileMode == "Hot";

                foreach (var (item, pos) in posItems)
                    item.Checked = pos.Equals(secondaryPosition, StringComparison.OrdinalIgnoreCase);

                bool dualCardMode = !IsSecondaryOff() && !IsUnifiedMode();
                styleCompactItem.Enabled = dualCardMode;
                styleTwinItem.Enabled = dualCardMode;
                styleCompactItem.Checked = secondaryStyle == "Compact";
                styleTwinItem.Checked = secondaryStyle == "Twin";
                ssdOnlyItem.Checked = ssdNvmeOnly;

                foreach (var (item, tag) in langItems)
                    item.Checked = tag.Equals(currentLanguageSetting, StringComparison.OrdinalIgnoreCase);
            };

            menu.Opened += (_, _) => ApplyRoundedCorners(menu.Handle);

            menu.Closed += (_, _) =>
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    isContextMenuOpen = false;
                    if (!isClosing && (!IsMouseOver || !hoverEnabled || IsEffectivelyClickThrough))
                        AnimateLayersOpacity(fullBright: false);
                }));
            };

            sharedMenu = menu;

            trayIcon = new Forms.NotifyIcon
            {
                Visible = true,
                ContextMenuStrip = menu
            };

            RefreshTrayIconGraphic();
            trayIcon.DoubleClick += (_, _) => Dispatcher.Invoke(() => SetClickThrough(!clickThrough));
            UpdateTrayTooltip();
        }

        private void ShowSensorDiagnostics()
        {
            string report = hardwareService.BuildDiagnosticsReport(strings, thermalProfileMode, out var cpuProf, out var gpuProf);
            WidgetDialogs.ShowDiagnostics(this, strings, cpuProf, gpuProf, report);
        }

        private static void ApplyRoundedCorners(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero)
                return;

            try
            {
                int preference = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(hwnd, 33, ref preference, sizeof(int));
            }
            catch
            {
                // Desteklemeyen eski Windows sürümlerinde yoksay.
            }
        }

        private void UpdateTrayTooltip()
        {
            if (trayIcon == null)
                return;

            trayIcon.Text = clickThrough
                ? strings.TrayTooltipLocked
                : isAutoLockedNow
                    ? strings.TrayTooltipAutoLocked
                    : strings.TrayTooltipUnlocked;
        }

        private static Drawing.Icon CreateTrayIcon(string cpuHex, string gpuHex)
        {
            const float size = 32f;
            const float pad = 2f;
            const float width = size - 2f * pad;
            const float cornerDiameter = 12f;

            using var bmp = new Drawing.Bitmap(32, 32);
            using var g = Drawing.Graphics.FromImage(bmp);
            g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Drawing.Color.Transparent);

            using var path = new Drawing.Drawing2D.GraphicsPath();
            path.AddArc(pad, pad, cornerDiameter, cornerDiameter, 180f, 90f);
            path.AddArc(pad + width - cornerDiameter, pad, cornerDiameter, cornerDiameter, 270f, 90f);
            path.AddArc(pad + width - cornerDiameter, pad + width - cornerDiameter, cornerDiameter, cornerDiameter, 0f, 90f);
            path.AddArc(pad, pad + width - cornerDiameter, cornerDiameter, cornerDiameter, 90f, 90f);
            path.CloseFigure();

            using var bgBrush = new Drawing.SolidBrush(Drawing.Color.FromArgb(18, 21, 28));
            using var borderPen = new Drawing.Pen(Drawing.Color.FromArgb(74, 85, 104), 1.6f);
            using var diagPen = new Drawing.Pen(Drawing.Color.FromArgb(160, 98, 112, 139), 1.3f);
            using var cpuBrush = new Drawing.SolidBrush(Drawing.ColorTranslator.FromHtml(cpuHex));
            using var gpuBrush = new Drawing.SolidBrush(Drawing.ColorTranslator.FromHtml(gpuHex));

            g.FillPath(bgBrush, path);
            g.DrawPath(borderPen, path);
            g.DrawLine(diagPen, 7f, 25f, 25f, 7f);
            g.FillEllipse(cpuBrush, 6.5f, 6.5f, 8.5f, 8.5f);
            g.FillEllipse(gpuBrush, 17f, 17f, 8.5f, 8.5f);

            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using var temp = Drawing.Icon.FromHandle(hIcon);
                return (Drawing.Icon)temp.Clone();
            }
            finally
            {
                DestroyIcon(hIcon);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            isClosing = true;
            SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;
            pollCts.Cancel();
            SaveSettings();

            try
            {
                pollTask.Wait(TimeSpan.FromMilliseconds(500));
            }
            catch
            {
                // Kapanış iptalini yoksay.
            }

            hardwareService.Dispose();

            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.ContextMenuStrip?.Dispose();
                trayIcon.Icon?.Dispose();
                trayIcon.Dispose();
                trayIcon = null;
            }

            sharedMenu = null;
            pollCts.Dispose();
            base.OnClosed(e);
        }

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
    }
}
```

---

## 4. Derleme ve Tek Dosya (`~3 MB`) Yayınlama

Gerekli araçlar: **.NET SDK** + **.NET Framework 4.8 Targeting Pack** (Windows x64)

```powershell
dotnet build .\TempWidgetV4\TempWidgetV4.csproj -c Release
```

`Costura.Fody` tüm yönetilen DLL bağımlılıklarını otomatik olarak tek dosyaya gömer. Çıktı: `TempWidgetV4\bin\Release\net48\win-x64\TempWidgetV4.exe` (~3,01 MiB).

---

## 5. Kaldırma (Uninstall)

1. `TempWidgetV4.exe` dosyasını silin.
2. Menüden **Windows ile başlat** tikini kapatın (veya Görev Zamanlayıcı'dan `TempWidgetV4` görevini silin).
3. `%AppData%\TempWidgetV4` klasörünü silin.
4. *(İsteğe bağlı)* PawnIO sürücüsünü kaldırmak için yönetici terminalinde `winget uninstall namazso.PawnIO` çalıştırın.