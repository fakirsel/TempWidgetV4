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
