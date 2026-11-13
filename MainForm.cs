using ARKode.Core;
using ARKode.Exporters;
using ARKode.Models;

namespace ARKode
{
    public partial class MainForm : Form
    {
        private ArkModInfo? _currentModInfo;
        private List<SpawnEntry> _currentEntries = new List<SpawnEntry>();

        private TextBox txtModFolder = new TextBox();
        private Button btnBrowse = new Button();
        private Button btnScan = new Button();
        private Button btnGenerate = new Button();

        private Label lblModName = new Label();
        private Label lblGameType = new Label();
        private Label lblStatus = new Label();

        private NumericUpDown numItemQuantity = new NumericUpDown();
        private NumericUpDown numItemQuality = new NumericUpDown();
        private NumericUpDown numDinoLevel = new NumericUpDown();

        private CheckBox chkExcludeBaseAssets = new CheckBox();
        private CheckBox chkExportTxt = new CheckBox();
        private CheckBox chkExportExcel = new CheckBox();

        private DataGridView gridPreview = new DataGridView();

        public MainForm()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "ARKode - ARK Spawn Code Generator";

            ClientSize = new Size(1066, 720);
            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            SizeGripStyle = SizeGripStyle.Hide;

            MinimumSize = Size;
            MaximumSize = Size;

            // Reuse the icon embedded in ARKode.exe; no external icon file needed.
            try
            {
                Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon;
            }
            catch (Exception)
            {
                // The default form icon is fine if no associated icon is available.
            }

            Label title = new Label
            {
                Text = "ARKode",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                AutoSize = true,
                Left = 20,
                Top = 15
            };

            Label folderLabel = new Label
            {
                Text = "Mod Folder:",
                AutoSize = true,
                Left = 24,
                Top = 105
            };

            txtModFolder = new TextBox
            {
                Left = 24,
                Top = 130,
                Width = 760,
                ReadOnly = true
            };

            btnBrowse = new Button
            {
                Text = "Select Folder",
                Left = 800,
                Top = 128,
                Width = 140,
                Height = 28
            };
            btnBrowse.Click += BtnBrowse_Click;

            btnScan = new Button
            {
                Text = "Scan",
                Left = 950,
                Top = 128,
                Width = 100,
                Height = 28,
                Enabled = false
            };
            btnScan.Click += BtnScan_Click;

            lblModName = new Label
            {
                Text = "Mod: -",
                AutoSize = true,
                Left = 24,
                Top = 175
            };

            lblGameType = new Label
            {
                Text = "Type: -",
                AutoSize = true,
                Left = 24,
                Top = 200
            };

            Label itemQuantityLabel = new Label
            {
                Text = "Item Quantity:",
                AutoSize = true,
                Left = 24,
                Top = 245
            };

            numItemQuantity = new NumericUpDown
            {
                Left = 24,
                Top = 270,
                Width = 120,
                Minimum = 1,
                Maximum = 999999,
                Value = 1
            };

            Label itemQualityLabel = new Label
            {
                Text = "Item Quality:",
                AutoSize = true,
                Left = 170,
                Top = 245
            };

            numItemQuality = new NumericUpDown
            {
                Left = 170,
                Top = 270,
                Width = 120,
                Minimum = 1,
                Maximum = 999999,
                Value = 1
            };

            Label dinoLevelLabel = new Label
            {
                Text = "Dino Level:",
                AutoSize = true,
                Left = 316,
                Top = 245
            };

            numDinoLevel = new NumericUpDown
            {
                Left = 316,
                Top = 270,
                Width = 120,
                Minimum = 1,
                Maximum = 999999,
                Value = 120
            };

            chkExportTxt = new CheckBox
            {
                Text = "Generate TXT File",
                Left = 470,
                Top = 270,
                Width = 120,
                Checked = true
            };

            chkExportExcel = new CheckBox
            {
                Text = "Generate Excel File",
                Left = 600,
                Top = 270,
                Width = 170,
                Checked = true
            };

            chkExcludeBaseAssets = new CheckBox
            {
                Text = "Exclude assets with \"Base\" in name",
                Left = 24,
                Top = 305,
                Width = 270,
                Checked = true
            };

            btnGenerate = new Button
            {
                Text = "Generate Files",
                Left = 800,
                Top = 265,
                Width = 250,
                Height = 35,
                Enabled = false
            };
            btnGenerate.Click += BtnGenerate_Click;

            gridPreview = new DataGridView
{
    Left = 24,
    Top = 340,
    Width = 1026,
    Height = 285,
    ReadOnly = true,
    AllowUserToAddRows = false,
    AllowUserToDeleteRows = false,
    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
    ScrollBars = ScrollBars.Both,
    SelectionMode = DataGridViewSelectionMode.FullRowSelect
};

            ConfigureGrid();

            lblStatus = new Label
            {
                Text = "Status: Waiting for folder selection.",
                AutoSize = true,
                Left = 24,
                Top = 645
            };

            Controls.Add(title);
            Controls.Add(folderLabel);
            Controls.Add(txtModFolder);
            Controls.Add(btnBrowse);
            Controls.Add(btnScan);
            Controls.Add(lblModName);
            Controls.Add(lblGameType);
            Controls.Add(itemQuantityLabel);
            Controls.Add(numItemQuantity);
            Controls.Add(itemQualityLabel);
            Controls.Add(numItemQuality);
            Controls.Add(dinoLevelLabel);
            Controls.Add(numDinoLevel);
            Controls.Add(chkExportTxt);
            Controls.Add(chkExportExcel);
            Controls.Add(chkExcludeBaseAssets);
            Controls.Add(btnGenerate);
            Controls.Add(gridPreview);
            Controls.Add(lblStatus);

            // Avoid exporting commands generated with outdated numeric/filter settings.
            numItemQuantity.ValueChanged += (_, _) => InvalidateScan();
            numItemQuality.ValueChanged += (_, _) => InvalidateScan();
            numDinoLevel.ValueChanged += (_, _) => InvalidateScan();
            chkExcludeBaseAssets.CheckedChanged += (_, _) => InvalidateScan();
        }

        private void InvalidateScan()
        {
            if (_currentEntries.Count == 0)
                return;

            _currentEntries.Clear();
            gridPreview.Rows.Clear();
            btnGenerate.Enabled = false;
            lblStatus.Text = "Status: Settings changed. Click Scan to refresh the spawn codes.";
        }

        private void ConfigureGrid()
        {
            gridPreview.Columns.Clear();

            gridPreview.Columns.Add("Type", "Type");
            gridPreview.Columns.Add("ClassName", "Class");
            gridPreview.Columns.Add("BlueprintPath", "Blueprint Path");
            gridPreview.Columns.Add("GiveItemCode", "GiveItem");
            gridPreview.Columns.Add("GfiCode", "GFI");
            gridPreview.Columns.Add("WildSpawnCode", "SpawnDino");
            gridPreview.Columns.Add("SummonCode", "Summon");
            gridPreview.Columns.Add("GmSummonCode", "GMSummon");

            gridPreview.Columns["Type"].Width = 80;
            gridPreview.Columns["ClassName"].Width = 230;
            gridPreview.Columns["BlueprintPath"].Width = 360;
            foreach (string name in new[] { "GiveItemCode", "GfiCode", "WildSpawnCode", "SummonCode", "GmSummonCode" })
                gridPreview.Columns[name].Width = 360;
        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();

            dialog.Description = "Select the root folder of your mod";
            dialog.UseDescriptionForTitle = true;

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            txtModFolder.Text = dialog.SelectedPath;

            try
            {
                _currentModInfo = ArkModDetector.Detect(dialog.SelectedPath);

                lblModName.Text = $"Mod: {_currentModInfo.ModName}";
                lblGameType.Text = $"Type: {ArkModDetector.GetGameTypeName(_currentModInfo.GameType)}";

                btnScan.Enabled = true;
                btnGenerate.Enabled = false;

                gridPreview.Rows.Clear();

                lblStatus.Text = "Status: Folder selected. Click Scan to continue.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error Detecting Mod",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnScan_Click(object? sender, EventArgs e)
        {
            if (_currentModInfo == null)
            {
                MessageBox.Show(
                    "Please select the mod folder first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                SpawnCodeScanner scanner = new SpawnCodeScanner();

                _currentEntries = scanner.Scan(
                    _currentModInfo,
                    (int)numItemQuantity.Value,
                    (int)numItemQuality.Value,
                    (int)numDinoLevel.Value,
                    chkExcludeBaseAssets.Checked
                );

                FillPreviewGrid(_currentEntries);

                btnGenerate.Enabled = _currentEntries.Count > 0;

                int engrams = _currentEntries.Count(x => x.Type == SpawnAssetType.Engram);
                int items = _currentEntries.Count(x => x.Type == SpawnAssetType.Item);
                int creatures = _currentEntries.Count(x => x.Type == SpawnAssetType.Creature);

                lblStatus.Text = $"Status: Scan completed successfully. Engrams: {engrams} | Items: {items} | Creatures: {creatures}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error Scanning Assets",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void FillPreviewGrid(List<SpawnEntry> entries)
        {
            gridPreview.Rows.Clear();

            foreach (SpawnEntry entry in entries)
            {
                gridPreview.Rows.Add(
                    entry.Type.ToString(),
                    entry.ClassName,
                    entry.BlueprintPath,
                    entry.GiveItemCode,
                    entry.GfiCode,
                    entry.WildSpawnCode,
                    entry.SummonCode,
                    entry.GmSummonCode
                );
            }
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            if (_currentModInfo == null)
            {
                MessageBox.Show(
                    "Please select the mod folder first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_currentEntries.Count == 0)
            {
                MessageBox.Show(
                    "No assets have been scanned yet.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!chkExportTxt.Checked && !chkExportExcel.Checked)
            {
                MessageBox.Show(
                    "Please select at least one export format.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                List<string> generatedFiles = new List<string>();

                if (chkExportTxt.Checked)
                {
                    string txtPath = Path.Combine(
                        _currentModInfo.RootPath,
                        $"{_currentModInfo.ModName}_SpawnCodes.txt"
                    );

                    TxtExporter.Export(txtPath, _currentModInfo, _currentEntries);
                    generatedFiles.Add(txtPath);
                }

                if (chkExportExcel.Checked)
                {
                    string xlsxPath = Path.Combine(
                        _currentModInfo.RootPath,
                        $"{_currentModInfo.ModName}_SpawnCodes.xlsx"
                    );

                    ExcelExporter.Export(xlsxPath, _currentModInfo, _currentEntries);
                    generatedFiles.Add(xlsxPath);
                }

                lblStatus.Text = "Status: Files generated successfully.";

                MessageBox.Show(
                    "Files generated successfully:\n\n" + string.Join("\n", generatedFiles),
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error Generating Files",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}