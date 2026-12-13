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
