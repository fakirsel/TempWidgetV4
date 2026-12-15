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
