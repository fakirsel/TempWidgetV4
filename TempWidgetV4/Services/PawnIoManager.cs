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
