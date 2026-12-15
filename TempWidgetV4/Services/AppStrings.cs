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
