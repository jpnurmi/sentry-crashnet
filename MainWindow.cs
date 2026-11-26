using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace Sentry.Crash;

internal sealed class MainWindow : Window
{
    private const double ControlHeight = 32;
    private const double ButtonWidth = 100;

    private readonly TextBox _dsn = Input("https://<key>@<org>.ingest.sentry.io/<project>");
    private readonly TextBox _crashReporter = Input("/path/to/crash-reporter");
    private readonly Button _browse = new()
    {
        Content = "…",
        Width = 28,
        Margin = new Thickness(2),
        Padding = new Thickness(0),
        Background = Brushes.Transparent,
        BorderThickness = new Thickness(0),
        VerticalAlignment = VerticalAlignment.Stretch,
        HorizontalContentAlignment = HorizontalAlignment.Center,
        VerticalContentAlignment = VerticalAlignment.Center
    };
    private readonly Button _init = ActionButton("Initialize");
    private readonly StackPanel _crashes = new() { Orientation = Orientation.Horizontal, Spacing = 8, IsEnabled = false };

    public MainWindow()
    {
        var isAot = !RuntimeFeature.IsDynamicCodeSupported;
        Title = $"Sentry Crash .NET ({(isAot ? "AOT" : "JIT")})";
        Width = 520;
        MinWidth = 420;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var settings = Settings.Load();
        _dsn.Text = settings.Dsn ?? Environment.GetEnvironmentVariable("SENTRY_DSN");
        _crashReporter.Text = settings.CrashReporterPath;

        ToolTip.SetTip(_browse, "Browse");
        _crashReporter.InnerRightContent = _browse;
        _browse.Click += async (_, _) => await BrowseAsync();

        _init.HorizontalAlignment = HorizontalAlignment.Right;
        _init.Classes.Add("accent");
        _init.Click += (_, _) => Initialize();
        _dsn.TextChanged += (_, _) => UpdateInitialize();
        UpdateInitialize();

#pragma warning disable CS0618
        _crashes.Children.Add(CrashButton("Managed", "Unhandled exception on the UI thread", CrashType.Managed));
        _crashes.Children.Add(CrashButton("Background", "Unhandled exception on a background thread", CrashType.ManagedBackgroundThread));
        var native = CrashButton("Native", isAot ? "Native crash" : "Native crashes require Native AOT", CrashType.Native);
#pragma warning restore CS0618
        native.IsEnabled = isAot;
        ToolTip.SetShowOnDisabled(native, true);
        _crashes.Children.Add(native);

        Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 12,
            Children =
            {
                Field("DSN", _dsn),
                Field("Crash reporter", _crashReporter),
                _init,
                new Separator { Margin = new Thickness(0) },
                Field("Crash", _crashes)
            }
        };
    }

    private static TextBox Input(string placeholder) => new()
    {
        PlaceholderText = placeholder,
        Height = ControlHeight,
        VerticalContentAlignment = VerticalAlignment.Center
    };

    private static Button ActionButton(string text) => new()
    {
        Content = text,
        Width = ButtonWidth,
        Height = ControlHeight,
        HorizontalContentAlignment = HorizontalAlignment.Center
    };

    private static StackPanel Field(string caption, Control control) => new()
    {
        Spacing = 4,
        Children = { new TextBlock { Text = caption }, control }
    };

    private async Task BrowseAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select the crash reporter"
        });
        if (files.Count > 0 && files[0].TryGetLocalPath() is { } path)
        {
            _crashReporter.Text = path;
        }
    }

    private void UpdateInitialize() => _init.IsEnabled = !string.IsNullOrWhiteSpace(_dsn.Text);

    private void Initialize()
    {
        var settings = new Settings(NullIfEmpty(_dsn.Text), NullIfEmpty(_crashReporter.Text));
        settings.Save();

        SentrySdk.Init(options =>
        {
            options.Dsn = settings.Dsn;
            options.Debug = true;
            options.CrashReporterPath = settings.CrashReporterPath;
        });

        _dsn.IsEnabled = false;
        _crashReporter.IsEnabled = false;
        _browse.IsEnabled = false;
        _init.IsEnabled = false;
        _crashes.IsEnabled = true;
    }

#pragma warning disable CS0618
    private static Button CrashButton(string text, string tip, CrashType type)
    {
        var button = ActionButton(text);
        ToolTip.SetTip(button, tip);
        button.Click += (_, _) => SentrySdk.CauseCrash(type);
        return button;
    }
#pragma warning restore CS0618

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
