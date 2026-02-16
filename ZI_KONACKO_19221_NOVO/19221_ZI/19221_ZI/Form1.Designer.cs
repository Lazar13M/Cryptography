namespace _19221_ZI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Main tab control
            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            // Tab 1: Encryption
            TabPage encryptionTab = new TabPage("Encryption");
            encryptionTab.Name = "encryptionTab";

            // Tab 2: Decryption
            TabPage decryptionTab = new TabPage("Decryption");
            decryptionTab.Name = "decryptionTab";

            // Tab 3: Network
            TabPage networkTab = new TabPage("Network");
            networkTab.Name = "networkTab";

            // Tab 4: FSW
            TabPage fswTab = new TabPage("File System Watcher");
            fswTab.Name = "fswTab";

            // Tab 5: Logs
            TabPage logsTab = new TabPage("Logs");
            logsTab.Name = "logsTab";

            SetupEncryptionTab(encryptionTab);
            SetupDecryptionTab(decryptionTab);
            SetupNetworkTab(networkTab);
            SetupFSWTab(fswTab);
            SetupLogsTab(logsTab);

            tabControl.TabPages.Add(encryptionTab);
            tabControl.TabPages.Add(decryptionTab);
            tabControl.TabPages.Add(networkTab);
            tabControl.TabPages.Add(fswTab);
            tabControl.TabPages.Add(logsTab);

            this.Controls.Add(tabControl);

            // Apply visual styles: form background and font
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // Create a ToolTip and apply global control styles
            ToolTip appToolTip = new ToolTip(this.components);
            ApplyGlobalStyles(tabControl, appToolTip);

            this.Text = "Crypto File Manager - RC4, XTEA-CBC, BLAKE";
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupEncryptionTab(TabPage tab)
        {
            // Source file selection
            Label sourceLabel = new Label { Text = "Source File:", Location = new System.Drawing.Point(10, 20), Width = 100 };
            TextBox sourcePathTb = new TextBox { Location = new System.Drawing.Point(120, 20), Width = 400, ReadOnly = true, Name = "sourcePathTb" };
            Button browseSourceBtn = new Button { Text = "Browse...", Location = new System.Drawing.Point(530, 20), Width = 80 };
            // browseSourceBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Output directory
            Label outputLabel = new Label { Text = "Output Dir:", Location = new System.Drawing.Point(10, 60), Width = 100 };
            TextBox outputDirTb = new TextBox { Location = new System.Drawing.Point(120, 60), Width = 400, Name = "outputDirTb" };
            outputDirTb.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "encrypted_files");
            Button browseOutputBtn = new Button { Text = "Browse...", Location = new System.Drawing.Point(530, 60), Width = 80 };
            // browseOutputBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Encryption key
            Label keyLabel = new Label { Text = "Encryption Key:", Location = new System.Drawing.Point(10, 100), Width = 100 };
            TextBox keyTb = new TextBox { Location = new System.Drawing.Point(120, 100), Width = 490, UseSystemPasswordChar = false, Name = "keyTb" };
            keyTb.Text = "MySecureKey123";

            // Algorithm selection
            Label algoLabel = new Label { Text = "Algorithm:", Location = new System.Drawing.Point(10, 140), Width = 100 };
            ComboBox algoCb = new ComboBox { Location = new System.Drawing.Point(120, 140), Width = 200, Name = "algoCb", DropDownStyle = ComboBoxStyle.DropDownList };
            algoCb.Items.AddRange(new string[] { "RC4", "XTEA-CBC" });
            algoCb.SelectedIndex = 1;

            // Encrypt button
            Button encryptBtn = new Button { Text = "Encrypt File", Location = new System.Drawing.Point(120, 180), Width = 150, Height = 40, Name = "encryptBtn" };
            // encryptBtn.Click handler removed; handled in Form1.SetupEventHandlers

            Label statusLabel = new Label { Text = "Ready", Location = new System.Drawing.Point(120, 230), Width = 500, Name = "encryptStatusLabel", ForeColor = System.Drawing.Color.Green };

            tab.Controls.Add(sourceLabel);
            tab.Controls.Add(sourcePathTb);
            tab.Controls.Add(browseSourceBtn);
            tab.Controls.Add(outputLabel);
            tab.Controls.Add(outputDirTb);
            tab.Controls.Add(browseOutputBtn);
            tab.Controls.Add(keyLabel);
            tab.Controls.Add(keyTb);
            tab.Controls.Add(algoLabel);
            tab.Controls.Add(algoCb);
            tab.Controls.Add(encryptBtn);
            tab.Controls.Add(statusLabel);
        }

        private void SetupDecryptionTab(TabPage tab)
        {
            // Encrypted file selection
            Label sourceLabel = new Label { Text = "Encrypted File:", Location = new System.Drawing.Point(10, 20), Width = 100 };
            TextBox sourcePathTb = new TextBox { Location = new System.Drawing.Point(120, 20), Width = 400, ReadOnly = true, Name = "decryptSourceTb" };
            Button browseSourceBtn = new Button { Text = "Browse...", Location = new System.Drawing.Point(530, 20), Width = 80 };
            // browseSourceBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Output directory
            Label outputLabel = new Label { Text = "Output Dir:", Location = new System.Drawing.Point(10, 60), Width = 100 };
            TextBox outputDirTb = new TextBox { Location = new System.Drawing.Point(120, 60), Width = 400, Name = "decryptOutputDirTb" };
            outputDirTb.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "decrypted_files");

            // Decryption key
            Label keyLabel = new Label { Text = "Decryption Key:", Location = new System.Drawing.Point(10, 100), Width = 100 };
            TextBox keyTb = new TextBox { Location = new System.Drawing.Point(120, 100), Width = 490, UseSystemPasswordChar = false, Name = "decryptKeyTb" };
            keyTb.Text = "MySecureKey123";

            // Algorithm selection
            Label algoLabel = new Label { Text = "Algorithm:", Location = new System.Drawing.Point(10, 140), Width = 100 };
            ComboBox algoCb = new ComboBox { Location = new System.Drawing.Point(120, 140), Width = 200, Name = "decryptAlgoCb", DropDownStyle = ComboBoxStyle.DropDownList };
            algoCb.Items.AddRange(new string[] { "RC4", "XTEA-CBC" });
            algoCb.SelectedIndex = 1;

            // Decrypt button
            Button decryptBtn = new Button { Text = "Decrypt File", Location = new System.Drawing.Point(120, 180), Width = 150, Height = 40, Name = "decryptBtn" };
            // decryptBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Metadata display
            Label metadataLabel = new Label { Text = "File Metadata:", Location = new System.Drawing.Point(10, 240), Width = 100 };
            TextBox metadataTb = new TextBox { Location = new System.Drawing.Point(10, 260), Width = 860, Height = 200, Multiline = true, ReadOnly = true, Name = "metadataTb", ScrollBars = ScrollBars.Both };

            Label statusLabel = new Label { Text = "Ready", Location = new System.Drawing.Point(120, 230), Width = 500, Name = "decryptStatusLabel", ForeColor = System.Drawing.Color.Green };

            tab.Controls.Add(sourceLabel);
            tab.Controls.Add(sourcePathTb);
            tab.Controls.Add(browseSourceBtn);
            tab.Controls.Add(outputLabel);
            tab.Controls.Add(outputDirTb);
            tab.Controls.Add(keyLabel);
            tab.Controls.Add(keyTb);
            tab.Controls.Add(algoLabel);
            tab.Controls.Add(algoCb);
            tab.Controls.Add(decryptBtn);
            tab.Controls.Add(statusLabel);
            tab.Controls.Add(metadataLabel);
            tab.Controls.Add(metadataTb);
        }

        private void SetupNetworkTab(TabPage tab)
        {
            // Mode selection
            Label modeLabel = new Label { Text = "Mode:", Location = new System.Drawing.Point(10, 20), Width = 100 };
            ComboBox modeCb = new ComboBox { Location = new System.Drawing.Point(120, 20), Width = 200, Name = "networkModeCb", DropDownStyle = ComboBoxStyle.DropDownList };
            modeCb.Items.AddRange(new string[] { "Server (Receive)", "Client (Send)" });
            modeCb.SelectedIndex = 0;

            // Server port
            Label portLabel = new Label { Text = "Port:", Location = new System.Drawing.Point(10, 60), Width = 100 };
            TextBox portTb = new TextBox { Location = new System.Drawing.Point(120, 60), Width = 100, Name = "networkPortTb" };
            portTb.Text = "9999";

            // Remote host (for client)
            Label hostLabel = new Label { Text = "Remote Host:", Location = new System.Drawing.Point(10, 100), Width = 100 };
            TextBox hostTb = new TextBox { Location = new System.Drawing.Point(120, 100), Width = 400, Name = "networkHostTb" };
            hostTb.Text = "localhost";

            // File to send (for client)
            Label fileLabel = new Label { Text = "File to Send:", Location = new System.Drawing.Point(10, 140), Width = 100 };
            TextBox fileTb = new TextBox { Location = new System.Drawing.Point(120, 140), Width = 400, ReadOnly = true, Name = "networkFileTb" };
            Button browseSendBtn = new Button { Text = "Browse...", Location = new System.Drawing.Point(530, 140), Width = 80 };
            // browseSendBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Encryption key
            Label keyLabel = new Label { Text = "Encryption Key:", Location = new System.Drawing.Point(10, 180), Width = 100 };
            TextBox keyTb = new TextBox { Location = new System.Drawing.Point(120, 180), Width = 490, UseSystemPasswordChar = false, Name = "networkKeyTb" };
            keyTb.Text = "MySecureKey123";

            // Algorithm
            Label algoLabel = new Label { Text = "Algorithm:", Location = new System.Drawing.Point(10, 220), Width = 100 };
            ComboBox algoCb = new ComboBox { Location = new System.Drawing.Point(120, 220), Width = 200, Name = "networkAlgoCb", DropDownStyle = ComboBoxStyle.DropDownList };
            algoCb.Items.AddRange(new string[] { "RC4", "XTEA-CBC" });
            algoCb.SelectedIndex = 1;

            // Start/Send button
            Button actionBtn = new Button { Text = "Start Server", Location = new System.Drawing.Point(120, 270), Width = 150, Height = 40, Name = "networkActionBtn" };
            // actionBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Status
            Label statusLabel = new Label { Text = "Ready", Location = new System.Drawing.Point(120, 320), Width = 500, Name = "networkStatusLabel", ForeColor = System.Drawing.Color.Green };

            tab.Controls.Add(modeLabel);
            tab.Controls.Add(modeCb);
            tab.Controls.Add(portLabel);
            tab.Controls.Add(portTb);
            tab.Controls.Add(hostLabel);
            tab.Controls.Add(hostTb);
            tab.Controls.Add(fileLabel);
            tab.Controls.Add(fileTb);
            tab.Controls.Add(browseSendBtn);
            tab.Controls.Add(keyLabel);
            tab.Controls.Add(keyTb);
            tab.Controls.Add(algoLabel);
            tab.Controls.Add(algoCb);
            tab.Controls.Add(actionBtn);
            tab.Controls.Add(statusLabel);
        }

        private void SetupFSWTab(TabPage tab)
        {
            // Watch directory
            Label watchLabel = new Label { Text = "Watch Directory:", Location = new System.Drawing.Point(10, 20), Width = 100 };
            TextBox watchDirTb = new TextBox { Location = new System.Drawing.Point(120, 20), Width = 400, Name = "fswWatchDirTb" };
            watchDirTb.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "watch");
            Button browseWatchBtn = new Button { Text = "Browse...", Location = new System.Drawing.Point(530, 20), Width = 80 };
            // browseWatchBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Output directory
            Label outputLabel = new Label { Text = "Output Dir:", Location = new System.Drawing.Point(10, 60), Width = 100 };
            TextBox outputDirTb = new TextBox { Location = new System.Drawing.Point(120, 60), Width = 400, Name = "fswOutputDirTb" };
            outputDirTb.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "encrypted_files");

            // Encryption key
            Label keyLabel = new Label { Text = "Encryption Key:", Location = new System.Drawing.Point(10, 100), Width = 100 };
            TextBox keyTb = new TextBox { Location = new System.Drawing.Point(120, 100), Width = 490, UseSystemPasswordChar = false, Name = "fswKeyTb" };
            keyTb.Text = "MySecureKey123";

            // Algorithm
            Label algoLabel = new Label { Text = "Algorithm:", Location = new System.Drawing.Point(10, 140), Width = 100 };
            ComboBox algoCb = new ComboBox { Location = new System.Drawing.Point(120, 140), Width = 200, Name = "fswAlgoCb", DropDownStyle = ComboBoxStyle.DropDownList };
            algoCb.Items.AddRange(new string[] { "RC4", "XTEA-CBC" });
            algoCb.SelectedIndex = 1;

            // Start/Stop button
            Button toggleBtn = new Button { Text = "Start Watcher", Location = new System.Drawing.Point(120, 180), Width = 150, Height = 40, Name = "fswToggleBtn" };
            // toggleBtn.Click handler removed; handled in Form1.SetupEventHandlers

            // Status
            Label statusLabel = new Label { Text = "Stopped", Location = new System.Drawing.Point(120, 230), Width = 500, Name = "fswStatusLabel", ForeColor = System.Drawing.Color.Red };

            tab.Controls.Add(watchLabel);
            tab.Controls.Add(watchDirTb);
            tab.Controls.Add(browseWatchBtn);
            tab.Controls.Add(outputLabel);
            tab.Controls.Add(outputDirTb);
            tab.Controls.Add(keyLabel);
            tab.Controls.Add(keyTb);
            tab.Controls.Add(algoLabel);
            tab.Controls.Add(algoCb);
            tab.Controls.Add(toggleBtn);
            tab.Controls.Add(statusLabel);
        }

        private void SetupLogsTab(TabPage tab)
        {
            Label logsLabel = new Label { Text = "Application Logs:", Location = new System.Drawing.Point(10, 10), Width = 200 };
            TextBox logsTb = new TextBox
            {
                Location = new System.Drawing.Point(10, 35),
                Width = 860,
                Height = 530,
                Multiline = true,
                ReadOnly = true,
                Name = "logsTb",
                ScrollBars = ScrollBars.Both
            };

            Button clearBtn = new Button { Text = "Clear Logs", Location = new System.Drawing.Point(10, 570), Width = 80 };
            // clearBtn.Click handler removed; handled in Form1.SetupEventHandlers

            tab.Controls.Add(logsLabel);
            tab.Controls.Add(logsTb);
            tab.Controls.Add(clearBtn);
        }

        // New helper: apply consistent styles across controls
        private void ApplyGlobalStyles(Control root, ToolTip tooltip)
        {
            foreach (var c in GetAllControls(root))
            {
                // Buttons: flat, accent color, white text
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = System.Drawing.Color.FromArgb(45, 125, 220);
                    btn.ForeColor = System.Drawing.Color.White;
                    btn.Cursor = Cursors.Hand;
                    try { btn.FlatAppearance.BorderSize = 0; } catch { }

                    // Add helpful tooltips for common actions
                    if (!string.IsNullOrEmpty(btn.Name))
                    {
                        if (btn.Name.ToLower().Contains("browse")) tooltip.SetToolTip(btn, "Select a file or directory");
                        else if (btn.Name.ToLower().Contains("encrypt")) tooltip.SetToolTip(btn, "Encrypt the selected file");
                        else if (btn.Name.ToLower().Contains("decrypt")) tooltip.SetToolTip(btn, "Decrypt the selected file");
                        else if (btn.Name.ToLower().Contains("start") || btn.Name.ToLower().Contains("toggle") || btn.Name.ToLower().Contains("action")) tooltip.SetToolTip(btn, "Start or perform the action");
                        else if (btn.Name.ToLower().Contains("clear")) tooltip.SetToolTip(btn, "Clear the logs");
                    }
                }

                // Labels: subtle gray color
                if (c is Label lbl)
                {
                    lbl.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
                    lbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                }

                // TextBoxes: consistent font and border
                if (c is TextBox tb)
                {
                    tb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }

                // ComboBoxes: consistent font
                if (c is ComboBox cb)
                {
                    cb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                    cb.FlatStyle = FlatStyle.Flat;
                }

                // TabControl: larger font for tabs
                if (c is TabControl tc)
                {
                    tc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                }

                // Status labels (named) - make them slightly bold
                if (c is Label statusLbl && !string.IsNullOrEmpty(statusLbl.Name) && statusLbl.Name.ToLower().Contains("status"))
                {
                    statusLbl.Font = new System.Drawing.Font(statusLbl.Font, System.Drawing.FontStyle.Bold);
                }
            }
        }

        private IEnumerable<Control> GetAllControls(Control root)
        {
            var stack = new Stack<Control>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                yield return current;
                foreach (Control child in current.Controls)
                    stack.Push(child);
            }
        }
    }
}
