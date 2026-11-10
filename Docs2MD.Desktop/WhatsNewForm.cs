namespace Docs2MD;

using Markdig;
using Microsoft.Web.WebView2.WinForms;

/// <summary>Modal dialog that renders the bundled CHANGELOG.md — the in-app "What's New".</summary>
internal sealed class WhatsNewForm : Form
{
    private static readonly MarkdownPipeline Pipeline =
        new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

    public WhatsNewForm()
    {
        Text          = $"What's New — Docs2MD {AppInfo.Version}";
        Size          = new Size(740, 780);
        MinimumSize   = new Size(440, 400);
        StartPosition = FormStartPosition.CenterParent;
        BackColor     = Color.White;
        try { Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!); } catch { /* keep default icon */ }

        var web = new WebView2 { Dock = DockStyle.Fill };
        Controls.Add(web);

        Load += async (_, _) =>
        {
            try
            {
                await web.EnsureCoreWebView2Async();
                web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                web.CoreWebView2.Settings.IsZoomControlEnabled          = false;
                web.NavigateToString(Wrap(Markdown.ToHtml(AppInfo.Changelog, Pipeline)));
            }
            catch { /* an empty dialog is fine if WebView2 can't initialise */ }
        };
    }

    private static string Wrap(string body) => $$"""
        <!DOCTYPE html><html><head><meta charset="utf-8"><style>
        * { box-sizing: border-box; }
        body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 14px; color: #1a2233;
               margin: 0; padding: 20px 28px 40px; line-height: 1.6; background: #fff; }
        h1 { font-size: 20px; color: #1b3560; border-bottom: 2px solid #e2e8f0; padding-bottom: 8px; }
        h2 { font-size: 16px; color: #0f62ae; margin-top: 26px; }
        h3 { font-size: 13px; text-transform: uppercase; letter-spacing: .6px; color: #2e7d32; margin-top: 16px; }
        a { color: #0f62ae; }
        ul { padding-left: 20px; } li { margin: 5px 0; }
        code { background: #eef2f8; padding: 1px 5px; border-radius: 3px; font-size: 12.5px; color: #0a3d7a; }
        strong { color: #1b3560; }
        </style></head><body>{{body}}</body></html>
        """;

    protected override void Dispose(bool disposing)
    {
        if (disposing) Controls.OfType<WebView2>().FirstOrDefault()?.Dispose();
        base.Dispose(disposing);
    }
}
