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
