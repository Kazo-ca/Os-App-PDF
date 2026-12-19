using Kazo.Os.App.Abstractions;

namespace Kazo.Pdf.Tests;

/// <summary>The app's manifest class, the source of the generated manifest.json (doc/en/plan.md, decision 1).</summary>
public sealed class ManifestTests
{
    private readonly PdfApp _app = new();

    [Fact]
    public void The_app_is_the_Kazo_Pdf_window_app()
    {
        Assert.Equal("ca.kazo.pdf", _app.Id);
        Assert.Equal("Kazo Pdf", _app.Name);
        Assert.Equal("pub.kazo", _app.PublisherId);
        Assert.Equal("productivity", _app.Category);
        Assert.Equal(AppKind.Window, _app.Kind);
        Assert.Equal(typeof(PdfWindow), _app.EntryPoint);
    }

    [Fact]
    public void Several_windows_can_run_at_once()
    {
        Assert.False(_app.SingleInstancePerUser);
    }

    [Fact]
    public void The_window_opens_at_1200_by_820_and_keeps_PdfCraft_minimum()
    {
        WindowOptions window = Assert.IsType<WindowOptions>(_app.Window);
        Assert.Equal(1200, window.DefaultWidth);
        Assert.Equal(820, window.DefaultHeight);
        Assert.Equal(482, window.MinWidth);
        Assert.Equal(560, window.MinHeight);
    }

    [Fact]
    public void The_window_restarts_to_change_screen_because_moving_it_reloads_PdfCraft()
    {
        // Kazo OS ADR 0295: another screen or the computer's desktop is another document, where the
        // iframe would reload, so Kazo OS warns, closes the app and starts it again there.
        WindowOptions window = Assert.IsType<WindowOptions>(_app.Window);
        Assert.True(window.CanChangeScreen);
        Assert.Equal(WindowScreenChange.Restart, window.ScreenChange);
    }

    [Fact]
    public void The_icon_is_declared_as_the_app_icon()
    {
        Assert.Equal(["icons/app.svg"], _app.Icons);
        AssetManifest icon = Assert.Single(_app.Assets, asset => asset.Role == "app-icon");
        Assert.Equal("icons/app.svg", icon.Path);
    }

    [Fact]
    public void Every_default_format_has_a_declared_document_icon()
    {
        // Kazo OS ADR 0293: the File Explorer shows the handler's icon, an image the app declares.
        FileHandler[] editable = [.. _app.FileHandlers.Where(handler => handler.Actions.Contains("edit"))];
        Assert.NotEmpty(editable);
        foreach (FileHandler handler in editable)
        {
            Assert.NotNull(handler.Icon);
            AssetManifest asset = Assert.Single(_app.Assets, asset => asset.Path == handler.Icon);
            Assert.Equal(AssetKind.Image, asset.Kind);
            Assert.Equal("file-icon", asset.Role);
            Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Kazo.Pdf", "wwwroot", handler.Icon)), handler.Icon);
        }

        Assert.DoesNotContain(_app.FileHandlers, handler => !handler.Actions.Contains("edit") && handler.Icon is not null);
    }

    [Fact]
    public void The_window_asks_for_the_dialogs_the_files_and_apps_launch()
    {
        Assert.Equal(
            [
                AppCapabilities.DialogFileOpen,
                AppCapabilities.DialogFileSave,
                AppCapabilities.FileSystemUserHomeRead,
                AppCapabilities.FileSystemUserHomeWrite,
                AppCapabilities.FileSystemPrivateRead,
                AppCapabilities.FileSystemPrivateWrite,
                AppCapabilities.AppsLaunch,
            ],
            _app.Capabilities);
    }

    [Fact]
    public void Kazo_Pdf_is_the_default_app_of_PDF()
    {
        FileHandler handler = Assert.Single(_app.FileHandlers, candidate => candidate.Extensions.Contains(".pdf"));
        Assert.Equal("application/pdf", handler.MediaType);
        Assert.Contains("open", handler.Actions);
        Assert.Contains("edit", handler.Actions);
    }

    [Fact]
    public void Only_PDF_is_associated()
    {
        // Q3 = B: the OS viewers and editor stay the only apps of images and text files.
        FileHandler handler = Assert.Single(_app.FileHandlers);
        Assert.Equal([".pdf"], handler.Extensions);
    }
}
