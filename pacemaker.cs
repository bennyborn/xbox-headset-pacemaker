using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

[assembly: AssemblyTitle("Xbox Headset Pacemaker")]
[assembly: AssemblyDescription("Keeps your Xbox wireless headset alive by looping an inaudible tone")]
[assembly: AssemblyProduct("Xbox Headset Pacemaker")]
[assembly: AssemblyCompany("bennyborn")]
[assembly: AssemblyCopyright("Copyright © 2026 bennyborn")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

static class Program {

    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);

    [STAThread]
    static void Main() {

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var wavStream = BuildWav();
        var player = new SoundPlayer(wavStream);
        bool isActive = false;

        var iconOn = BuildIcon(active: true);
        var iconOff = BuildIcon(active: false);

        var appForm = new Form {
            Text = "Xbox Headset Pacemaker",
            ShowInTaskbar = false,
            FormBorderStyle = FormBorderStyle.None,
            Size = new System.Drawing.Size(1, 1),
            Opacity = 0,
            Icon = iconOn
        };
        appForm.Load += delegate { appForm.Hide(); };

        var tray = new NotifyIcon { Icon = iconOn, Text = "Xbox Headset Pacemaker [active]", Visible = true };
        var menu = new ContextMenuStrip();
        var miToggle = new ToolStripMenuItem("Deactivate");
        var miExit = new ToolStripMenuItem("Exit");
        menu.Items.Add(miToggle);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(miExit);
        tray.ContextMenuStrip = menu;

        player.PlayLooping();
        isActive = true;

        miToggle.Click += delegate {

            if( isActive ) {

                player.Stop();
                isActive = false;
                tray.Icon = appForm.Icon = iconOff;
                tray.Text = "Xbox Headset Pacemaker [off]";
                miToggle.Text = "Activate";

            } else {

                wavStream.Position = 0;
                player.PlayLooping();
                isActive = true;
                tray.Icon = appForm.Icon = iconOn;
                tray.Text = "Xbox Headset Pacemaker [active]";
                miToggle.Text = "Deactivate";
            }
        };

        miExit.Click += delegate {
            player.Stop();
            player.Dispose();
            wavStream.Dispose();
            tray.Visible = false;
            tray.Dispose();
            iconOn.Dispose();
            iconOff.Dispose();
            Application.Exit();
        };

        Application.Run(appForm);
    }

    static MemoryStream BuildWav() {

        const int rate = 22050;
        const double amp = 0.01 * 32767;

        var ms = new MemoryStream();
        using( var bw = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true) ) {

            bw.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
            bw.Write(36 + rate * 2);
            bw.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });
            bw.Write(new byte[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
            bw.Write(16);
            bw.Write((short)1); bw.Write((short)1); // PCM, mono
            bw.Write(rate);     bw.Write(rate * 2); // sample rate, byte rate
            bw.Write((short)2); bw.Write((short)16); // block align, bits per sample
            bw.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
            bw.Write(rate * 2);

            for( int i = 0; i < rate; i++ ) {
                short sample = (short)Math.Round(Math.Sin(2 * Math.PI * i / rate) * amp);
                bw.Write(sample);
            }
        }

        ms.Position = 0;
        return ms;
    }

    static Icon BuildIcon( bool active ) {

        using( var bmp = new Bitmap(32, 32) ) {

            using( var g = Graphics.FromImage(bmp) ) {

                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(active ? Color.FromArgb(0x10, 0x7c, 0x10) : Color.Black);

                using( var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("icon_png") ) {
                    if( s == null ) {
                        throw new Exception("Embedded resource 'icon_png' not found. Compile with /resource:icon.png,icon_png");
                    }
                    using( var logo = new Bitmap(s) ) {
                        g.DrawImage(logo, 0, 0, 32, 32);
                    }
                }

                IntPtr handle = bmp.GetHicon();
                var icon = (Icon)Icon.FromHandle(handle).Clone();
                DestroyIcon(handle);
                return icon;
            }
        }
    }
}
