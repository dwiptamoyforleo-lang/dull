using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace DULL;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private const uint SpiSetDesktopWallpaper = 0x0014;
    private const uint SpifUpdateIniFile = 0x01;
    private const uint SpifSendChange = 0x02;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfo(
        uint action, uint param, string? value, uint winIni);

    private readonly string appFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DULL");
    private readonly string wallpaperPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "DULL-Wallpaper.bmp");
    private readonly string backupPath;

    public MainForm()
    {
        backupPath = Path.Combine(appFolder, "previous-wallpaper.txt");
        Text = "DULL";
        ClientSize = new Size(440, 270);
        MinimumSize = new Size(456, 309);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(248, 246, 239);
        ForeColor = Color.FromArgb(25, 25, 25);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var heading = new Label {
            Text = "DULL", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            ForeColor = Color.FromArgb(190, 35, 43), Dock = DockStyle.Top, Height = 65
        };
        var description = new Label {
            Text = "A deliberately dull little desktop prank.\nChoose when to apply the wallpaper.",
            AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top, Height = 58
        };
        var apply = MakeButton("Apply wallpaper and exit", Color.FromArgb(190, 35, 43), Color.White);
        apply.Click += (_, _) => ApplyWallpaperAndExit();

        var restore = MakeButton("Restore previous wallpaper", Color.FromArgb(30, 30, 30), Color.White);
        restore.Click += (_, _) => RestoreWallpaper();

        var cancel = MakeButton("Cancel", Color.FromArgb(225, 222, 214), Color.FromArgb(30, 30, 30));
        cancel.Click += (_, _) => Close();

        var buttons = new FlowLayoutPanel {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(0, 12, 0, 0)
        };
        buttons.Controls.Add(apply);
        buttons.Controls.Add(restore);
        buttons.Controls.Add(cancel);

        Controls.Add(buttons);
        Controls.Add(description);
        Controls.Add(heading);
    }

    private static Button MakeButton(string text, Color back, Color fore) => new() {
        Text = text, Width = 280, Height = 38, Margin = new Padding(0, 5, 0, 5),
        BackColor = back, ForeColor = fore, FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand
    };

    private void ApplyWallpaperAndExit()
    {
        var answer = MessageBox.Show(
            "This will change the Windows desktop wallpaper to the DULL design, then close DULL. Continue?",
            "Confirm wallpaper change", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer != DialogResult.Yes) return;

        try
        {
            Directory.CreateDirectory(appFolder);
            Directory.CreateDirectory(Path.GetDirectoryName(wallpaperPath)!);
            SaveCurrentWallpaper();
            CreateLowQualityWallpaper(wallpaperPath);

            if (!SystemParametersInfo(SpiSetDesktopWallpaper, 0, wallpaperPath,
                    SpifUpdateIniFile | SpifSendChange))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("The wallpaper could not be changed.\n\n" + ex.Message,
                "DULL", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveCurrentWallpaper()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop");
        var current = key?.GetValue("WallPaper") as string;
        if (!string.IsNullOrWhiteSpace(current))
            File.WriteAllText(backupPath, current);
    }

    private void RestoreWallpaper()
    {
        if (!File.Exists(backupPath))
        {
            MessageBox.Show("No previous wallpaper backup was found.",
                "DULL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var previous = File.ReadAllText(backupPath);
        if (string.IsNullOrWhiteSpace(previous) || !File.Exists(previous))
        {
            MessageBox.Show("The previous wallpaper file is no longer available.",
                "DULL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Restore the wallpaper that was active before DULL?",
                "Restore wallpaper", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        if (SystemParametersInfo(SpiSetDesktopWallpaper, 0, previous,
                SpifUpdateIniFile | SpifSendChange))
            MessageBox.Show("Previous wallpaper restored.", "DULL",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            MessageBox.Show("Windows could not restore the wallpaper.",
                "DULL", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private static void CreateLowQualityWallpaper(string path)
    {
        const int smallWidth = 48;
        const int smallHeight = 27;
        using var tiny = new Bitmap(smallWidth, smallHeight);
        for (int y = 0; y < smallHeight; y++)
        for (int x = 0; x < smallWidth; x++)
        {
            double t = (double)x / (smallWidth - 1);
            double glow = Math.Max(0, 1.0 - Math.Abs(t - 0.52) * 2.0);
            int r = (int)(12 + 205 * glow);
            int g = (int)(4 + 12 * glow);
            int b = (int)(8 + 18 * glow);
            if (y < 4 || y > 22) { r = Math.Min(255, r + 18); g += 3; b += 3; }
            tiny.SetPixel(x, y, Color.FromArgb(r, g, b));
        }

        using var full = new Bitmap(1920, 1080);
        using (var graphics = Graphics.FromImage(full))
        {
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.DrawImage(tiny, new Rectangle(0, 0, full.Width, full.Height));
            using var brush = new SolidBrush(Color.FromArgb(170, 0, 0, 0));
            graphics.FillRectangle(brush, 0, 0, full.Width, full.Height);
            using var font = new Font("Arial", 76, FontStyle.Bold, GraphicsUnit.Pixel);
            using var textBrush = new SolidBrush(Color.FromArgb(230, 245, 245, 245));
            var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            graphics.DrawString("DULL", font, textBrush,
                new RectangleF(0, 0, full.Width, full.Height), format);
        }
        full.Save(path, ImageFormat.Bmp);
    }
}
