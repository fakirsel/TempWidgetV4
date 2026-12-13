using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using LibreHardwareMonitor.Hardware;
using Microsoft.Win32.SafeHandles;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Fiziksel disk türünü (NVMe / SSD / HDD) algılar ve uyuyan mekanik HDD'leri
    /// uyandırmadan (GetDevicePowerState ile) güç durumlarını kontrol eder.
    /// </summary>
    public static class DiskPowerHelper
    {
        private const uint FileShareRead = 0x00000001;
        private const uint FileShareWrite = 0x00000002;
        private const uint OpenExisting = 3;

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
                name.IndexOf("PRO", StringComparison.OrdinalIgnoreCase) >= 0 && name.IndexOf("Samsung", StringComparison.OrdinalIgnoreCase) >= 0)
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
        private static extern bool GetDevicePowerState(
            SafeFileHandle hDevice,
            [MarshalAs(UnmanagedType.Bool)] out bool pfOn);
    }
}
