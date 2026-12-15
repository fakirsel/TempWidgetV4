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
