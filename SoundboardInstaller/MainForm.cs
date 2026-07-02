using SoundboardInstaller;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoundboardInstaller
{
    public partial class MainForm : Form
    {

        private readonly Color primaryColor = Color.FromArgb(49, 106, 197);
        private readonly Color primaryHover = Color.FromArgb(70, 130, 220);
        private readonly Color successColor = Color.FromArgb(0, 128, 0);
        private readonly Color dangerColor = Color.FromArgb(185, 12, 12);
        private readonly Color dangerHover = Color.FromArgb(210, 40, 40);
        private readonly Color backgroundColor = Color.FromArgb(236, 233, 216);
        private readonly Color cardColor = Color.FromArgb(255, 255, 255);
        private readonly Color textPrimary = Color.Black;
        private readonly Color textSecondary = Color.FromArgb(80, 80, 80);
        private readonly Color borderColor = Color.FromArgb(172, 168, 153);
        private readonly Color accentColor = Color.FromArgb(0, 84, 166);

        private Panel mainPanel;
        private Panel headerPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Panel contentPanel;
        private Label versionLabel;
        private Label installPathLabel;
        private ModernCheckBox createShortcutCheckBox;
        private ModernCheckBox launchAfterInstallCheckBox;
        private Label statusLabel;
        private ModernProgressBar progressBar;
        private ModernButton installButton;
        private ModernButton uninstallButton;

        private string githubVersionUrl = "https://gist.githubusercontent.com/SimbaStudios/5fdd35b75c00933ac318309b2623310a/raw/version.json";
        private string googleDriveDownloadUrl = "";
        private string installPath;
        private string currentVersion = "0.0.0";
        private string latestVersion = "0.0.0";
        private bool isInstalled = false;

        public MainForm()
        {
            InitializeComponent();
            installPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "SoundboardApp/Soundboard");
        }

        private void InitializeComponent()
        {
            var asm = Assembly.GetExecutingAssembly();
            var stream = asm.GetManifestResourceStream("SoundboardInstaller.installer.ico");
            this.Icon = new Icon(stream);
            this.Text = "Soundboard Installer";
            this.Text = "Soundboard Installer";
            this.Size = new Size(760, 540);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = backgroundColor;
            this.Font = new Font("Tahoma", 8.25F);
            this.DoubleBuffered = true;



            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor,
                Padding = new Padding(0)
            };
            this.Controls.Add(mainPanel);


            headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(744, 104),
                BackColor = backgroundColor
            };
            headerPanel.Paint += (s, e) =>
            {
                using (var brush = new LinearGradientBrush(
                    headerPanel.ClientRectangle,
                    Color.FromArgb(0, 84, 166),
                    Color.FromArgb(166, 202, 240),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
                }
                using (var pen = new Pen(Color.FromArgb(0, 45, 120)))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };
            mainPanel.Controls.Add(headerPanel);


            titleLabel = new Label
            {
                Text = "Soundboard Installer",
                Font = new Font("Tahoma", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 18),
                Size = new Size(670, 50),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);


            subtitleLabel = new Label
            {
                Text = "SimbaStudios (>__<)",
                Font = new Font("Tahoma", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(230, 230, 255),
                Location = new Point(26, 69),
                Size = new Size(670, 25),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(subtitleLabel);


            contentPanel = new Panel
            {
                Location = new Point(14, 118),
                Size = new Size(716, 350),
                BackColor = cardColor
            };
            contentPanel.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillRectangle(brush, contentPanel.ClientRectangle);
                }
                using (var pen = new Pen(borderColor))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, contentPanel.Width - 1, contentPanel.Height - 1);
                }
            };
            mainPanel.Controls.Add(contentPanel);


            versionLabel = new Label
            {
                Text = "Checking version...",
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = textSecondary,
                Location = new Point(16, 14),
                Size = new Size(680, 22),
                BackColor = Color.Transparent,
                AutoSize = false
            };
            contentPanel.Controls.Add(versionLabel);


            var divider1 = new Panel
            {
                Location = new Point(16, 42),
                Size = new Size(684, 1),
                BackColor = borderColor
            };
            contentPanel.Controls.Add(divider1);


            var pathSectionLabel = new Label
            {
                Text = "Installation Location",
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 58),
                Size = new Size(716, 22),
                BackColor = accentColor,
                Padding = new Padding(8, 3, 0, 0)
            };
            contentPanel.Controls.Add(pathSectionLabel);

            installPathLabel = new Label
            {
                Text = $"{installPath}",
                Font = new Font("Tahoma", 8.25F, FontStyle.Regular),
                ForeColor = textPrimary,
                Location = new Point(16, 92),
                Size = new Size(684, 28),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Padding = new Padding(8, 6, 8, 6),
                AutoEllipsis = true
            };
            contentPanel.Controls.Add(installPathLabel);


            var divider2 = new Panel
            {
                Location = new Point(16, 134),
                Size = new Size(684, 1),
                BackColor = borderColor
            };
            contentPanel.Controls.Add(divider2);


            var optionsLabel = new Label
            {
                Text = "Installation Options",
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 150),
                Size = new Size(716, 22),
                BackColor = accentColor,
                Padding = new Padding(8, 3, 0, 0)
            };
            contentPanel.Controls.Add(optionsLabel);


            createShortcutCheckBox = new ModernCheckBox
            {
                Location = new Point(24, 188),
                Size = new Size(300, 32),
                Text = "Create desktop shortcut",
                Checked = true,
                PrimaryColor = primaryColor
            };
            contentPanel.Controls.Add(createShortcutCheckBox);

            launchAfterInstallCheckBox = new ModernCheckBox
            {
                Location = new Point(24, 222),
                Size = new Size(300, 32),
                Text = "Launch after installation",
                Checked = true,
                PrimaryColor = primaryColor
            };
            contentPanel.Controls.Add(launchAfterInstallCheckBox);


            statusLabel = new Label
            {
                Text = "Ready to install",
                Font = new Font("Tahoma", 8.25F, FontStyle.Bold),
                ForeColor = textSecondary,
                Location = new Point(16, 270),
                Size = new Size(684, 22),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            contentPanel.Controls.Add(statusLabel);


            progressBar = new ModernProgressBar
            {
                Location = new Point(16, 298),
                Size = new Size(684, 18),
                Value = 0,
                PrimaryColor = primaryColor
            };
            contentPanel.Controls.Add(progressBar);


            installButton = new ModernButton
            {
                Location = new Point(218, 320),
                Size = new Size(140, 26),
                Text = "Install",
                PrimaryColor = primaryColor,
                HoverColor = primaryHover
            };
            installButton.Click += InstallButton_Click;
            contentPanel.Controls.Add(installButton);


            uninstallButton = new ModernButton
            {
                Location = new Point(358, 320),
                Size = new Size(140, 26),
                Text = "Uninstall",
                PrimaryColor = dangerColor,
                HoverColor = dangerHover,
                Visible = false
            };
            uninstallButton.Click += UninstallButton_Click;
            contentPanel.Controls.Add(uninstallButton);


            this.Load += MainForm_Load;
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {

            installPathLabel.Text = $"{installPath}";


            CheckInstallationStatus();

            await CheckVersion();
        }

        private void CheckInstallationStatus()
        {

            string exePath = Path.Combine(installPath, "SoundboardApp.exe");
            isInstalled = File.Exists(exePath);

            if (isInstalled)
            {

                try
                {
                    if (File.Exists(exePath))
                    {
                        var versionInfo = FileVersionInfo.GetVersionInfo(exePath);
                        currentVersion = versionInfo.FileVersion ?? "Unknown";
                    }
                }
                catch
                {
                    currentVersion = "Unknown";
                }


                installButton.Text = "Update / Reinstall";
                uninstallButton.Visible = true;
                installButton.Location = new Point(218, 320);
                statusLabel.Text = "Application is currently installed";
                statusLabel.ForeColor = successColor;
            }
            else
            {

                installButton.Text = "Install";
                uninstallButton.Visible = false;
                installButton.Location = new Point(288, 320);
                statusLabel.Text = "Ready to install";
                statusLabel.ForeColor = textSecondary;
            }
        }

        private async Task CheckVersion()
        {
            try
            {
                statusLabel.Text = "Checking for latest version...";
                statusLabel.ForeColor = textSecondary;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "SoundboardApp-Installer");

                    string json = await client.GetStringAsync(githubVersionUrl);

                    using (JsonDocument doc = JsonDocument.Parse(json))
                    {
                        JsonElement root = doc.RootElement;

                        if (root.TryGetProperty("version", out JsonElement versionElement))
                        {
                            latestVersion = versionElement.GetString() ?? "0.0.0";
                        }

                        if (root.TryGetProperty("downloadUrl", out JsonElement urlElement))
                        {
                            googleDriveDownloadUrl = urlElement.GetString() ?? "";
                        }
                    }

                    if (string.IsNullOrEmpty(googleDriveDownloadUrl))
                    {
                        throw new Exception("Download URL not found in version file");
                    }

                    string versionFile = Path.Combine(installPath, "version.txt");
                    if (File.Exists(versionFile))
                    {
                        currentVersion = File.ReadAllText(versionFile).Trim();
                    }

                    versionLabel.Text = $"Current: v{currentVersion}  |  Latest: v{latestVersion}";

                    if (currentVersion == latestVersion && Directory.Exists(installPath))
                    {
                        statusLabel.Text = "Already up to date!";
                        statusLabel.ForeColor = successColor;
                        installButton.Text = "Reinstall";
                        uninstallButton.Visible = true;
                        installButton.Location = new Point(218, 320);
                    }
                    else if (Directory.Exists(installPath))
                    {
                        statusLabel.Text = "Update available!";
                        statusLabel.ForeColor = primaryColor;
                        installButton.Text = "Update";
                        uninstallButton.Visible = true;
                        installButton.Location = new Point(218, 320);
                    }
                    else
                    {
                        statusLabel.Text = "Ready to install";
                        statusLabel.ForeColor = textSecondary;
                        installButton.Text = "Install";
                        uninstallButton.Visible = false;
                        installButton.Location = new Point(288, 320);
                    }
                }
            }
            catch (Exception ex)
            {
                versionLabel.Text = "Could not check version";
                statusLabel.Text = $"Error: {ex.Message}";
                statusLabel.ForeColor = Color.FromArgb(239, 68, 68);
                MessageBox.Show($"Failed to check version: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void InstallButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(googleDriveDownloadUrl))
            {
                MessageBox.Show("Download URL not available. Please check version first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            installButton.Enabled = false;

            try
            {
                await DownloadAndInstall();

                if (createShortcutCheckBox.Checked)
                {
                    statusLabel.Text = "Creating desktop shortcut...";
                    CreateDesktopShortcut();
                }

                progressBar.Value = 100;
                statusLabel.Text = "Installation completed successfully!";
                statusLabel.ForeColor = successColor;

                for (int i = 0; i < 3; i++)
                {
                    await Task.Delay(200);
                    statusLabel.Visible = false;
                    await Task.Delay(200);
                    statusLabel.Visible = true;
                }

                if (launchAfterInstallCheckBox.Checked)
                {
                    LaunchApplication();
                }


                CheckInstallationStatus();

                await Task.Delay(1500);
                this.Close();
            }
            catch (Exception ex)
            {
                progressBar.Value = 0;
                statusLabel.Text = $"Installation failed: {ex.Message}";
                statusLabel.ForeColor = Color.FromArgb(239, 68, 68);
                MessageBox.Show($"Installation failed:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                installButton.Enabled = true;
            }
        }

        private async Task DownloadAndInstall()
        {
            string tempZipPath = Path.Combine(Path.GetTempPath(), "soundboard_download.zip");

            try
            {
                string fileId = GoogleDriveDownloader.ExtractFileId(googleDriveDownloadUrl);

                statusLabel.Text = "Downloading";
                progressBar.Value = 0;

                await GoogleDriveDownloader.DownloadFile(fileId, tempZipPath, (bytesRead, totalBytes) =>
                {
                    if (totalBytes > 0)
                    {
                        int percentage = (int)((bytesRead * 50) / totalBytes);
                        this.Invoke((MethodInvoker)delegate
                        {
                            progressBar.Value = percentage;
                            statusLabel.Text = $"Downloading... {percentage * 2}%";
                        });
                    }
                });

                statusLabel.Text = "Verifying download...";
                progressBar.Value = 55;

                try
                {
                    using (var zip = ZipFile.OpenRead(tempZipPath))
                    {
                        if (zip.Entries.Count == 0)
                        {
                            throw new Exception("The zip file is empty");
                        }
                    }
                }
                catch (InvalidDataException)
                {
                    throw new Exception("The downloaded file is not a valid zip file.\n\nPlease verify:\n1. Your Google Drive URL is correct\n2. The file uploaded to Google Drive is a valid .zip file\n3. The file is shared as 'Anyone with the link'");
                }

                statusLabel.Text = "Extracting files...";
                progressBar.Value = 60;

                if (!Directory.Exists(installPath))
                {
                    Directory.CreateDirectory(installPath);
                }

                string tempExtractPath = Path.Combine(Path.GetTempPath(), "soundboard_extract_" + Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempExtractPath);

                try
                {
                    ZipFile.ExtractToDirectory(tempZipPath, tempExtractPath);

                    string exePath = FindExecutable(tempExtractPath, "SoundboardApp.exe");

                    if (string.IsNullOrEmpty(exePath))
                    {
                        var exeFiles = Directory.GetFiles(tempExtractPath, "*.exe", SearchOption.AllDirectories);
                        if (exeFiles.Length > 0)
                        {
                            exePath = exeFiles[0];
                            MessageBox.Show($"Could not find SoundboardApp.exe, but found: {Path.GetFileName(exePath)}\n\nUsing this executable instead.",
                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            throw new Exception("No executable (.exe) file found in the zip archive. Please verify your zip file contains the application.");
                        }
                    }

                    string sourceFolder = Path.GetDirectoryName(exePath);

                    if (Directory.Exists(installPath) && File.Exists(Path.Combine(installPath, "SoundboardApp.exe")))
                    {
                        statusLabel.Text = "Creating rollback backup...";
                        progressBar.Value = 75;
                        string backupPath = CreateRollbackBackup();
                        Console.WriteLine($"Rollback backup created: {backupPath}");
                    }

                    statusLabel.Text = "Copying files to Documents folder...";

                    CopyDirectory(sourceFolder, installPath, true);

                    progressBar.Value = 90;
                    statusLabel.Text = "Finalizing installation...";

                    try
                    {
                        File.WriteAllText(Path.Combine(installPath, "version.txt"), latestVersion);
                    }
                    catch
                    {
                    }
                }
                finally
                {
                    try
                    {
                        if (Directory.Exists(tempExtractPath))
                        {
                            Directory.Delete(tempExtractPath, true);
                        }
                    }
                    catch
                    {
                    }
                }
            }
            finally
            {
                if (File.Exists(tempZipPath))
                {
                    File.Delete(tempZipPath);
                }
            }
        }

        private void CreateDesktopShortcut()
        {
            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string shortcutPath = Path.Combine(desktopPath, "SoundboardApp.lnk");
                string targetPath = Path.Combine(installPath, "SoundboardApp.exe");

                if (!File.Exists(targetPath))
                {
                    var exeFiles = Directory.GetFiles(installPath, "*.exe", SearchOption.TopDirectoryOnly);
                    if (exeFiles.Length > 0)
                    {
                        targetPath = exeFiles[0];
                        string exeName = Path.GetFileNameWithoutExtension(exeFiles[0]);
                        shortcutPath = Path.Combine(desktopPath, exeName + ".lnk");
                    }
                    else
                    {
                        MessageBox.Show("Could not find executable to create shortcut.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                dynamic shell = Activator.CreateInstance(shellType);
                var shortcut = shell.CreateShortcut(shortcutPath);
                shortcut.TargetPath = targetPath;
                shortcut.WorkingDirectory = installPath;
                shortcut.Description = Path.GetFileNameWithoutExtension(targetPath);
                shortcut.Save();

                statusLabel.Text = "Desktop shortcut created!";
                statusLabel.ForeColor = successColor;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create desktop shortcut: {ex.Message}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LaunchApplication()
        {
            try
            {
                string exePath = Path.Combine(installPath, "SoundboardApp.exe");

                if (!File.Exists(exePath))
                {
                    var exeFiles = Directory.GetFiles(installPath, "*.exe", SearchOption.TopDirectoryOnly);
                    if (exeFiles.Length > 0)
                    {
                        exePath = exeFiles[0];
                    }
                }

                if (File.Exists(exePath))
                {
                    Process.Start(exePath);
                }
                else
                {
                    MessageBox.Show("Could not find the application executable to launch.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not launch application: {ex.Message}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void UninstallButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to uninstall SoundboardApp?\n\nThis will remove all application files from your system.",
                "Confirm Uninstall",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            uninstallButton.Enabled = false;
            installButton.Enabled = false;

            try
            {
                statusLabel.Text = "Uninstalling application...";
                statusLabel.ForeColor = textSecondary;
                progressBar.Value = 0;


                progressBar.Value = 20;
                statusLabel.Text = "Removing desktop shortcut...";
                try
                {
                    string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string shortcutPath = Path.Combine(desktopPath, "SoundboardApp.lnk");
                    if (File.Exists(shortcutPath))
                    {
                        File.Delete(shortcutPath);
                    }
                }
                catch { }

                await Task.Delay(500);


                progressBar.Value = 50;
                statusLabel.Text = "Removing application files...";

                if (Directory.Exists(installPath))
                {
                    try
                    {
                        Directory.Delete(installPath, true);
                    }
                    catch (Exception ex)
                    {

                        try
                        {
                            var process = new Process
                            {
                                StartInfo = new ProcessStartInfo
                                {
                                    FileName = "cmd.exe",
                                    Arguments = $"/C rd /s /q \"{installPath}\"",
                                    UseShellExecute = false,
                                    CreateNoWindow = true
                                }
                            };
                            process.Start();
                            process.WaitForExit();
                        }
                        catch
                        {
                            throw new Exception($"Could not remove installation directory: {ex.Message}");
                        }
                    }
                }

                progressBar.Value = 100;
                statusLabel.Text = "Uninstallation completed successfully!";
                statusLabel.ForeColor = successColor;


                for (int i = 0; i < 3; i++)
                {
                    await Task.Delay(200);
                    statusLabel.Visible = false;
                    await Task.Delay(200);
                    statusLabel.Visible = true;
                }


                isInstalled = false;
                currentVersion = "0.0.0";
                uninstallButton.Visible = false;
                installButton.Location = new Point(288, 320);
                installButton.Text = "Install";
                installButton.Enabled = true;
                versionLabel.Text = $"Latest: v{latestVersion}";

                await Task.Delay(1500);
                statusLabel.Text = "Ready to install";
                statusLabel.ForeColor = textSecondary;
                progressBar.Value = 0;
            }
            catch (Exception ex)
            {
                progressBar.Value = 0;
                statusLabel.Text = $"Uninstallation failed: {ex.Message}";
                statusLabel.ForeColor = Color.FromArgb(239, 68, 68);
                MessageBox.Show($"Uninstallation failed:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                uninstallButton.Enabled = true;
                installButton.Enabled = true;
            }
        }

        private string FindExecutable(string directory, string exeName)
        {
            var files = Directory.GetFiles(directory, exeName, SearchOption.AllDirectories);
            return files.Length > 0 ? files[0] : null;
        }

        private string CreateRollbackBackup()
        {
            string rollbackFolder = GetRollbackFolder();
            string version = GetInstalledVersionForBackup();
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string zipPath = Path.Combine(rollbackFolder, $"SoundboardApp_{MakeSafeFileName(version)}_{stamp}.zip");

            if (File.Exists(zipPath))
                File.Delete(zipPath);

            using (var archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (string filePath in Directory.GetFiles(installPath, "*", SearchOption.AllDirectories))
                {
                    if (ShouldSkipRollbackFile(filePath, rollbackFolder))
                        continue;

                    string relativePath = filePath.Substring(installPath.Length)
                        .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    archive.CreateEntryFromFile(filePath, relativePath, CompressionLevel.Optimal);
                }
            }

            return zipPath;
        }

        private string GetRollbackFolder()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "SoundboardApp",
                "Rollbacks");
            Directory.CreateDirectory(folder);
            return folder;
        }

        private string GetInstalledVersionForBackup()
        {
            string versionFile = Path.Combine(installPath, "version.txt");
            if (File.Exists(versionFile))
            {
                string version = File.ReadAllText(versionFile).Trim();
                if (!string.IsNullOrWhiteSpace(version))
                    return version;
            }

            string exePath = Path.Combine(installPath, "SoundboardApp.exe");
            if (File.Exists(exePath))
            {
                try
                {
                    var info = FileVersionInfo.GetVersionInfo(exePath);
                    if (!string.IsNullOrWhiteSpace(info.FileVersion))
                        return info.FileVersion;
                }
                catch
                {

                }
            }

            return string.IsNullOrWhiteSpace(currentVersion) ? "unknown" : currentVersion;
        }

        private bool ShouldSkipRollbackFile(string filePath, string rollbackFolder)
        {
            string full = Path.GetFullPath(filePath);
            string rollbackFull = Path.GetFullPath(rollbackFolder);

            if (full.StartsWith(rollbackFull, StringComparison.OrdinalIgnoreCase))
                return true;

            string name = Path.GetFileName(filePath);
            return name.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase) ||
                   name.EndsWith(".log", StringComparison.OrdinalIgnoreCase);
        }

        private string MakeSafeFileName(string value)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                value = value.Replace(c, '_');
            return string.IsNullOrWhiteSpace(value) ? "unknown" : value;
        }

        private void CopyDirectory(string sourceDir, string destDir, bool overwrite)
        {
            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, overwrite);
            }

            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectory(subDir, destSubDir, overwrite);
            }
        }
    }

    #region Modern Custom Controls

    public class ModernButton : Control
    {
        private bool isHovered = false;
        public Color PrimaryColor { get; set; } = Color.FromArgb(79, 70, 229);
        public Color HoverColor { get; set; } = Color.FromArgb(99, 90, 249);

        public ModernButton()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw |
                         ControlStyles.UserPaint, true);
            this.BackColor = Color.Transparent;
            this.ForeColor = Color.Black;
            this.Font = new Font("Tahoma", 8.25F);
            this.Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            this.Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.None;

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color top = !Enabled
                ? Color.FromArgb(220, 220, 220)
                : isHovered ? Color.White : Color.FromArgb(255, 254, 251);
            Color bottom = !Enabled
                ? Color.FromArgb(205, 205, 205)
                : isHovered ? Color.FromArgb(232, 229, 216) : Color.FromArgb(208, 206, 196);

            using (var brush = new LinearGradientBrush(ClientRectangle, top, bottom, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, r);
            }

            using (var light = new Pen(Color.White))
            using (var dark = new Pen(Color.FromArgb(128, 126, 116)))
            {
                e.Graphics.DrawLine(light, 0, 0, Width - 2, 0);
                e.Graphics.DrawLine(light, 0, 0, 0, Height - 2);
                e.Graphics.DrawLine(dark, Width - 1, 0, Width - 1, Height - 1);
                e.Graphics.DrawLine(dark, 0, Height - 1, Width - 1, Height - 1);
            }

            Color textColor = Enabled ? Color.Black : Color.Gray;
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }
    }

    public class ModernProgressBar : Control
    {
        private int _value = 0;
        public Color PrimaryColor { get; set; } = Color.FromArgb(79, 70, 229);

        public int Value
        {
            get => _value;
            set
            {
                _value = Math.Max(0, Math.Min(100, value));
                this.Invalidate();
            }
        }

        public ModernProgressBar()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw |
                         ControlStyles.UserPaint, true);
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.None;

            Rectangle border = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var bgBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(bgBrush, border);
            }
            using (var pen = new Pen(Color.FromArgb(128, 126, 116)))
            {
                e.Graphics.DrawRectangle(pen, border);
            }

            if (_value > 0)
            {
                int progressWidth = Math.Max(0, Math.Min(Width - 2, (int)((Width - 2) * (_value / 100.0))));
                Rectangle progressRect = new Rectangle(1, 1, progressWidth, Height - 2);
                using (var progressBrush = new LinearGradientBrush(progressRect, Color.FromArgb(0, 220, 0), Color.FromArgb(0, 120, 0), LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(progressBrush, progressRect);
                }
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (bounds.Width < diameter || bounds.Height < diameter)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }
    }

    public class ModernCheckBox : Control
    {
        private bool _checked = false;
        private bool isHovered = false;
        public Color PrimaryColor { get; set; } = Color.FromArgb(79, 70, 229);

        public bool Checked
        {
            get => _checked;
            set
            {
                _checked = value;
                this.Invalidate();
            }
        }

        public ModernCheckBox()
        {
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw |
                         ControlStyles.UserPaint, true);
            this.BackColor = Color.Transparent;
            this.Font = new Font("Tahoma", 8.25F);
            this.ForeColor = Color.Black;
            this.Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            this.Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            this.Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            _checked = !_checked;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.None;

            Rectangle checkRect = new Rectangle(0, (this.Height - 16) / 2, 16, 16);

            using (var bgBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(bgBrush, checkRect);
            }
            using (var pen = new Pen(isHovered ? PrimaryColor : Color.FromArgb(128, 126, 116)))
            {
                e.Graphics.DrawRectangle(pen, checkRect);
            }
            if (_checked)
            {
                using (var pen = new Pen(Color.FromArgb(0, 84, 166), 2))
                {
                    e.Graphics.DrawLines(pen, new Point[]
                    {
                        new Point(checkRect.X + 3, checkRect.Y + 8),
                        new Point(checkRect.X + 6, checkRect.Y + 12),
                        new Point(checkRect.X + 13, checkRect.Y + 4)
                    });
                }
            }

            Rectangle textRect = new Rectangle(24, 0, this.Width - 24, this.Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }
    }

    #endregion
}
