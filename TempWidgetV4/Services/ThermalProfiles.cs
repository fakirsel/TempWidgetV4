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
