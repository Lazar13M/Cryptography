using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using _19221_ZI.Services;
using _19221_ZI.Helpers;
using _19221_ZI.Models;

namespace _19221_ZI
{
    public partial class Form1 : Form
    {
        private readonly ILogger _logger;
        private readonly CryptoService _cryptoService;
        private readonly FileEncryptionService _fileEncryptionService;
        private readonly NetworkService _networkService;
        private readonly FileSystemWatcherService _fswService;

        private TabControl tabControl;
        private TextBox logsTb;

        private TextBox encSourcePathTb;
        private TextBox encOutputDirTb;
        private TextBox encKeyTb;
        private ComboBox encAlgoCb;
        private Button encryptBtn;
        private Label encStatusLabel;

        private TextBox decSourcePathTb;
        private TextBox decOutputDirTb;
        private TextBox decKeyTb;
        private ComboBox decAlgoCb;
        private Button decryptBtn;
        private TextBox decMetadataTb;
        private Label decStatusLabel;

        private ComboBox netModeCb;
        private TextBox netPortTb;
        private TextBox netHostTb;
        private TextBox netFileTb;
        private TextBox netKeyTb;
        private ComboBox netAlgoCb;
        private Button netActionBtn;
        private Button netBrowseBtn;
        private Label netStatusLabel;

        private TextBox fswWatchDirTb;
        private TextBox fswOutputDirTb;
        private TextBox fswKeyTb;
        private ComboBox fswAlgoCb;
        private Button fswToggleBtn;
        private Label fswStatusLabel;
        private bool _isFswRunning = false;

        public Form1()
        {
            string logPath = CryptoConfig.GetLogsDirectory();
            _logger = new Logger(logPath);

            _cryptoService = new CryptoService(_logger);
            _fileEncryptionService = new FileEncryptionService(_cryptoService, _logger);
            _networkService = new NetworkService(_logger, _fileEncryptionService);
            _fswService = new FileSystemWatcherService(
                _logger,
                _fileEncryptionService,
                CryptoConfig.GetEncryptedFilesDirectory());

            InitializeComponentManual();

            SetupEventHandlers();

            _networkService.FileReceived += OnNetworkFileReceived;
            _fswService.FileDetected += OnFswFileDetected;
        }

        private void InitializeComponentManual()
        {
            this.Text = "Crypto File Manager - Project 2025/2026";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.Font = new Font("Segoe UI", 9F);

            tabControl = new TabControl { Dock = DockStyle.Fill, Padding = new Point(10, 5) };

            TabPage encTab = new TabPage("Encryption");
            TabPage decTab = new TabPage("Decryption");
            TabPage netTab = new TabPage("Network Exchange");
            TabPage fswTab = new TabPage("File System Watcher");
            TabPage logTab = new TabPage("System Logs");

            tabControl.TabPages.AddRange(new TabPage[] { encTab, decTab, netTab, fswTab, logTab });
            this.Controls.Add(tabControl);

            encTab.BackColor = Color.White;
            AddLabel(encTab, "Source File:", 20, 20);
            encSourcePathTb = AddTextBox(encTab, 140, 20, 600, true);
            Button encBrowseSrc = AddButton(encTab, "Browse...", 750, 19, "encBrowseSrc");

            AddLabel(encTab, "Output Directory:", 20, 60);
            encOutputDirTb = AddTextBox(encTab, 140, 60, 600);
            encOutputDirTb.Text = CryptoConfig.GetEncryptedFilesDirectory();
            Button encBrowseOut = AddButton(encTab, "Browse...", 750, 59, "encBrowseOut");

            AddLabel(encTab, "Secret Key:", 20, 100);
            encKeyTb = AddTextBox(encTab, 140, 100, 400);
            encKeyTb.Text = "MySecretKey2025";

            AddLabel(encTab, "Algorithm:", 20, 140);
            encAlgoCb = AddComboBox(encTab, 140, 140, new[] { "RC4", "XTEA_CBC" });

            encryptBtn = AddButton(encTab, "ENCRYPT FILE", 140, 190, "encryptBtn");
            encryptBtn.Size = new Size(200, 40);
            encryptBtn.BackColor = Color.Teal;

            encStatusLabel = new Label { Location = new Point(20, 250), AutoSize = true, ForeColor = Color.Green, Text = "Ready." };
            encTab.Controls.Add(encStatusLabel);

            decTab.BackColor = Color.White;
            AddLabel(decTab, "Encrypted File:", 20, 20);
            decSourcePathTb = AddTextBox(decTab, 140, 20, 600, true);
            Button decBrowseSrc = AddButton(decTab, "Browse...", 750, 19, "decBrowseSrc");

            AddLabel(decTab, "Output Directory:", 20, 60);
            decOutputDirTb = AddTextBox(decTab, 140, 60, 600);
            decOutputDirTb.Text = CryptoConfig.GetDecryptedFilesDirectory();
            Button decBrowseOut = AddButton(decTab, "Browse...", 750, 59, "decBrowseOut");

            AddLabel(decTab, "Decryption Key:", 20, 100);
            decKeyTb = AddTextBox(decTab, 140, 100, 400);
            decKeyTb.Text = "MySecretKey2025";

            AddLabel(decTab, "Algorithm:", 20, 140);
            decAlgoCb = AddComboBox(decTab, 140, 140, new[] { "RC4", "XTEA_CBC", "AUTO (from metadata)" });
            decAlgoCb.SelectedIndex = 2;

            decryptBtn = AddButton(decTab, "DECRYPT FILE", 140, 190, "decryptBtn");
            decryptBtn.Size = new Size(200, 40);
            decryptBtn.BackColor = Color.Crimson;

            AddLabel(decTab, "File Metadata (Header):", 20, 250);
            decMetadataTb = new TextBox { Location = new Point(20, 270), Width = 800, Height = 200, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
            decTab.Controls.Add(decMetadataTb);

            decStatusLabel = new Label { Location = new Point(360, 200), AutoSize = true, ForeColor = Color.Green, Text = "Ready." };
            decTab.Controls.Add(decStatusLabel);

            netTab.BackColor = Color.White;
            AddLabel(netTab, "Operation Mode:", 20, 20);
            netModeCb = AddComboBox(netTab, 140, 20, new[] { "Server (Receive & Auto-Decrypt)", "Client (Encrypt & Send)" });
            netModeCb.Width = 220;
            netModeCb.SelectedIndex = 0;

            AddLabel(netTab, "Port:", 400, 20);
            netPortTb = AddTextBox(netTab, 440, 20, 80);
            netPortTb.Text = "9999";

            AddLabel(netTab, "Remote Host IP:", 20, 60);
            netHostTb = AddTextBox(netTab, 140, 60, 200);
            netHostTb.Text = "127.0.0.1";
            netHostTb.Enabled = false;

            AddLabel(netTab, "File to Send:", 20, 100);
            netFileTb = AddTextBox(netTab, 140, 100, 500, true);
            netFileTb.Enabled = false;
            netBrowseBtn = AddButton(netTab, "Browse...", 650, 99, "netBrowseSrc");
            netBrowseBtn.Enabled = false;

            AddLabel(netTab, "Shared Key:", 20, 140);
            netKeyTb = AddTextBox(netTab, 140, 140, 400);
            netKeyTb.Text = "MySecretKey2025";

            AddLabel(netTab, "Algorithm:", 20, 180);
            netAlgoCb = AddComboBox(netTab, 140, 180, new[] { "RC4", "XTEA_CBC" });

            netActionBtn = AddButton(netTab, "START SERVER", 140, 230, "netActionBtn");
            netActionBtn.Size = new Size(250, 50);
            netActionBtn.BackColor = Color.DarkSlateBlue;

            netStatusLabel = new Label { Location = new Point(20, 300), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), Text = "Status: Idle" };
            netTab.Controls.Add(netStatusLabel);

            fswTab.BackColor = Color.White;
            AddLabel(fswTab, "Watch Directory:", 20, 20);
            fswWatchDirTb = AddTextBox(fswTab, 140, 20, 600);
            fswWatchDirTb.Text = CryptoConfig.GetWatchDirectory();
            Button fswBrowseWatch = AddButton(fswTab, "Browse...", 750, 19, "fswBrowseWatch");

            AddLabel(fswTab, "Output Directory:", 20, 60);
            fswOutputDirTb = AddTextBox(fswTab, 140, 60, 600);
            fswOutputDirTb.Text = CryptoConfig.GetEncryptedFilesDirectory();

            AddLabel(fswTab, "Encryption Key:", 20, 100);
            fswKeyTb = AddTextBox(fswTab, 140, 100, 400);
            fswKeyTb.Text = "MySecretKey2025";

            AddLabel(fswTab, "Algorithm:", 20, 140);
            fswAlgoCb = AddComboBox(fswTab, 140, 140, new[] { "RC4", "XTEA_CBC" });

            fswToggleBtn = AddButton(fswTab, "START WATCHER", 140, 190, "fswToggleBtn");
            fswToggleBtn.Size = new Size(200, 40);
            fswToggleBtn.BackColor = Color.OrangeRed;

            fswStatusLabel = new Label { Location = new Point(360, 200), AutoSize = true, Text = "Watcher is STOPPED" };
            fswTab.Controls.Add(fswStatusLabel);

            logTab.BackColor = Color.White;
            logsTb = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 9) };
            logTab.Controls.Add(logsTb);

            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
            Button clearLogsBtn = new Button { Text = "Clear Logs", Dock = DockStyle.Right, Width = 100 };
            clearLogsBtn.Click += (s, e) => { logsTb.Clear(); _logger.ClearLogs(); };
            bottomPanel.Controls.Add(clearLogsBtn);
            logTab.Controls.Add(bottomPanel);
        }

        private void AddLabel(TabPage tab, string text, int x, int y)
        {
            tab.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
        }

        private TextBox AddTextBox(TabPage tab, int x, int y, int w, bool readOnly = false)
        {
            var tb = new TextBox { Location = new Point(x, y), Width = w, ReadOnly = readOnly };
            tab.Controls.Add(tb);
            return tb;
        }

        private ComboBox AddComboBox(TabPage tab, int x, int y, string[] items)
        {
            var cb = new ComboBox { Location = new Point(x, y), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(items);
            cb.SelectedIndex = 1;
            tab.Controls.Add(cb);
            return cb;
        }

        private Button AddButton(TabPage tab, string text, int x, int y, string name)
        {
            var btn = new Button { Text = text, Location = new Point(x, y), Name = name, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.SteelBlue, Cursor = Cursors.Hand, AutoSize = true };
            tab.Controls.Add(btn);
            return btn;
        }

        private void SetupEventHandlers()
        {
            var browseEncSrc = (Button)tabControl.TabPages[0].Controls["encBrowseSrc"];
            browseEncSrc.Click += (s, e) => SelectFile(encSourcePathTb);

            var browseEncOut = (Button)tabControl.TabPages[0].Controls["encBrowseOut"];
            browseEncOut.Click += (s, e) => SelectFolder(encOutputDirTb);

            encryptBtn.Click += async (s, e) =>
            {
                try
                {
                    if (!ValidateInput(encSourcePathTb.Text, encKeyTb.Text)) return;

                    string outputDir = encOutputDirTb.Text;
                    if (!Directory.Exists(outputDir))
                        Directory.CreateDirectory(outputDir);

                    string originalFileName = Path.GetFileName(encSourcePathTb.Text);
                    string outputFile = Path.Combine(outputDir, $"ENC_{originalFileName}.enc");

                    var algo = GetSelectedAlgo(encAlgoCb);

                    encStatusLabel.Text = "Encrypting...";
                    encStatusLabel.ForeColor = Color.Orange;

                    await Task.Run(() => _fileEncryptionService.EncryptAndSaveFile(
                        encSourcePathTb.Text, outputFile, encKeyTb.Text, algo));

                    encStatusLabel.Text = $"Success! Saved: {outputFile}";
                    encStatusLabel.ForeColor = Color.Green;
                    UpdateLogs();
                }
                catch (Exception ex)
                {
                    encStatusLabel.Text = $"Error: {ex.Message}";
                    encStatusLabel.ForeColor = Color.Red;
                    MessageBox.Show("Error: " + ex.Message);
                }
            };

            var browseDecSrc = (Button)tabControl.TabPages[1].Controls["decBrowseSrc"];
            browseDecSrc.Click += (s, e) => SelectFile(decSourcePathTb);

            var browseDecOut = (Button)tabControl.TabPages[1].Controls["decBrowseOut"];
            browseDecOut.Click += (s, e) => SelectFolder(decOutputDirTb);

            decryptBtn.Click += async (s, e) =>
            {
                try
                {
                    if (!ValidateInput(decSourcePathTb.Text, decKeyTb.Text)) return;

                    string outputDir = decOutputDirTb.Text;
                    if (!Directory.Exists(outputDir))
                        Directory.CreateDirectory(outputDir);

                    string encFileName = Path.GetFileName(decSourcePathTb.Text);
                    string originalName = encFileName;

                    if (originalName.EndsWith(".enc", StringComparison.OrdinalIgnoreCase))
                        originalName = originalName.Substring(0, originalName.Length - 4);

                    if (originalName.StartsWith("ENC_", StringComparison.OrdinalIgnoreCase))
                        originalName = originalName.Substring(4);

                    string outputPath = Path.Combine(outputDir, $"DEC_{originalName}");

                    decStatusLabel.Text = "Decrypting...";
                    decStatusLabel.ForeColor = Color.Orange;

                    FileMetadata metadata = null;

                    CryptoService.EncryptionMethod algo;

                    if (decAlgoCb.SelectedIndex == 2)
                    {
                        algo = await Task.Run(() => ReadAlgorithmFromMetadata(decSourcePathTb.Text));
                        decStatusLabel.Text = $"Auto-detected algorithm: {algo}";
                    }
                    else
                    {
                        algo = GetSelectedAlgo(decAlgoCb);
                    }

                    await Task.Run(() =>
                    {
                        metadata = _fileEncryptionService.DecryptAndSaveFile(
                            decSourcePathTb.Text, outputPath, decKeyTb.Text, algo);
                    });

                    decMetadataTb.Text = metadata?.ToJson();
                    decStatusLabel.Text = $"Success! Saved: {outputPath}";
                    decStatusLabel.ForeColor = Color.Green;
                    UpdateLogs();
                }
                catch (InvalidOperationException ex) when (ex.Message.Contains("key"))
                {
                    decStatusLabel.Text = "Error: Wrong decryption key!";
                    decStatusLabel.ForeColor = Color.Red;
                    MessageBox.Show("Decryption failed. The provided key is incorrect.\nPlease check the key and try again.",
                        "Wrong Key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    UpdateLogs();
                }
                catch (Exception ex)
                {
                    decStatusLabel.Text = $"Error: {ex.Message}";
                    decStatusLabel.ForeColor = Color.Red;
                    MessageBox.Show("Error: " + ex.Message);
                    UpdateLogs();
                }
            };

            netModeCb.SelectedIndexChanged += (s, e) =>
            {
                bool isServer = netModeCb.SelectedIndex == 0;
                netHostTb.Enabled = !isServer;
                netFileTb.Enabled = !isServer;
                netBrowseBtn.Enabled = !isServer;

                netActionBtn.Text = isServer ? "START SERVER" : "SEND FILE";
                netActionBtn.BackColor = isServer ? Color.DarkSlateBlue : Color.SeaGreen;
                netStatusLabel.Text = "Status: Idle";
                netStatusLabel.ForeColor = Color.Black;
            };

            var browseNetSrc = (Button)tabControl.TabPages[2].Controls["netBrowseSrc"];
            browseNetSrc.Click += (s, e) => SelectFile(netFileTb);

            netActionBtn.Click += async (s, e) =>
            {
                int port;
                if (!int.TryParse(netPortTb.Text, out port)) { MessageBox.Show("Invalid Port"); return; }
                string key = netKeyTb.Text;
                if (key.Length < 8) { MessageBox.Show("Key too short (min 8 chars)"); return; }

                if (netModeCb.SelectedIndex == 0)
                {
                    if (netActionBtn.Text == "STOP SERVER")
                    {
                        _networkService.StopServer();
                        netActionBtn.Text = "START SERVER";
                        netStatusLabel.Text = "Server Stopped.";
                        netStatusLabel.ForeColor = Color.Red;
                    }
                    else
                    {
                        _networkService.StartServer(port, key);
                        netActionBtn.Text = "STOP SERVER";
                        netStatusLabel.Text = $"Server Running on port {port}. Waiting...";
                        netStatusLabel.ForeColor = Color.Green;
                    }
                }
                else
                {
                    if (!File.Exists(netFileTb.Text)) { MessageBox.Show("Select a file first."); return; }

                    try
                    {
                        netStatusLabel.Text = "Encrypting and Sending...";
                        netStatusLabel.ForeColor = Color.Orange;
                        netActionBtn.Enabled = false;

                        await _networkService.SendFileAsync(
                            netHostTb.Text, port, netFileTb.Text, key,
                            GetSelectedAlgo(netAlgoCb), _cryptoService);

                        netStatusLabel.Text = "File Sent & Server Confirmed!";
                        netStatusLabel.ForeColor = Color.Green;
                        MessageBox.Show("File sent successfully!");
                        UpdateLogs();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Send Error: " + ex.Message);
                        netStatusLabel.Text = "Error: " + ex.Message;
                        netStatusLabel.ForeColor = Color.Red;
                    }
                    finally { netActionBtn.Enabled = true; }
                }
            };

            var browseFswWatch = (Button)tabControl.TabPages[3].Controls["fswBrowseWatch"];
            browseFswWatch.Click += (s, e) => SelectFolder(fswWatchDirTb);

            fswToggleBtn.Click += (s, e) =>
            {
                if (_isFswRunning)
                {
                    _fswService.Stop();
                    _isFswRunning = false;
                    fswToggleBtn.Text = "START WATCHER";
                    fswToggleBtn.BackColor = Color.OrangeRed;
                    fswStatusLabel.Text = "Watcher Stopped";
                }
                else
                {
                    string watchDir = fswWatchDirTb.Text;
                    string outputDir = fswOutputDirTb.Text;
                    string fswKey = fswKeyTb.Text;

                    if (string.IsNullOrWhiteSpace(fswKey) || fswKey.Length < 8)
                    {
                        MessageBox.Show("Key must be at least 8 characters.");
                        return;
                    }

                    if (!Directory.Exists(watchDir))
                        Directory.CreateDirectory(watchDir);

                    if (!Directory.Exists(outputDir))
                        Directory.CreateDirectory(outputDir);

                    var fswAlgo = GetSelectedAlgo(fswAlgoCb);
                    _fswService.Configure(outputDir, fswKey, fswAlgo);
                    _fswService.Start(watchDir);

                    _isFswRunning = true;
                    fswToggleBtn.Text = "STOP WATCHER";
                    fswToggleBtn.BackColor = Color.Gray;
                    fswStatusLabel.Text = $"Watching: {watchDir}";
                }
                UpdateLogs();
            };
        }

        private CryptoService.EncryptionMethod ReadAlgorithmFromMetadata(string encryptedFilePath)
        {
            try
            {
                using (var fs = new FileStream(encryptedFilePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] lengthBytes = new byte[4];
                    fs.Read(lengthBytes, 0, 4);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(lengthBytes);
                    int metadataLength = BitConverter.ToInt32(lengthBytes, 0);

                    byte[] metadataBytes = new byte[metadataLength];
                    fs.Read(metadataBytes, 0, metadataLength);
                    string metadataJson = System.Text.Encoding.UTF8.GetString(metadataBytes);
                    var metadata = FileMetadata.FromJson(metadataJson);

                    if (Enum.TryParse<CryptoService.EncryptionMethod>(metadata.EncryptionAlgorithm, out var algo))
                    {
                        return algo;
                    }
                }
            }
            catch { }

            return CryptoService.EncryptionMethod.XTEA_CBC;
        }

        private void OnNetworkFileReceived(object sender, (string remoteAddress, string fileName) e)
        {
            this.Invoke(new Action(() =>
            {
                logsTb.AppendText($"[NETWORK] Received: {e.fileName}\n");
                MessageBox.Show($"File received!\nSaved: {e.fileName}", "Success");
                UpdateLogs();
            }));
        }

        private void OnFswFileDetected(object sender, string filePath)
        {
            this.Invoke(new Action(() =>
            {
                string fileName = Path.GetFileName(filePath);
                logsTb.AppendText($"[FSW] Detected: {fileName}\r\n");
                fswStatusLabel.Text = $"Detected: {fileName}";
                MessageBox.Show($"New file detected:\n{fileName}", "FSW - File Detected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateLogs();
            }));
        }

        private void UpdateLogs()
        {
            var logs = _logger.GetLogs();
            logsTb.Text = string.Join(Environment.NewLine, logs);
            if (logsTb.Text.Length > 0)
            {
                logsTb.SelectionStart = logsTb.Text.Length;
                logsTb.ScrollToCaret();
            }
        }

        private void SelectFile(TextBox tb)
        {
            using (var ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK) tb.Text = ofd.FileName;
            }
        }

        private void SelectFolder(TextBox tb)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK) tb.Text = fbd.SelectedPath;
            }
        }

        private bool ValidateInput(string path, string key)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show("Invalid file path.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(key) || key.Length < 8)
            {
                MessageBox.Show("Key must be at least 8 characters.");
                return false;
            }
            return true;
        }

        private CryptoService.EncryptionMethod GetSelectedAlgo(ComboBox cb)
        {
            return cb.SelectedIndex == 0 ? CryptoService.EncryptionMethod.RC4 : CryptoService.EncryptionMethod.XTEA_CBC;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _networkService.Dispose();
            _fswService.Dispose();
            base.OnFormClosing(e);
        }
    }
}