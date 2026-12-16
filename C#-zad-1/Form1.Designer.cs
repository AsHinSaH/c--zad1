using System.Windows.Forms;

namespace C__zad_1
{
    partial class Form1
    {
        // Metoda projektanta tworzy kontrolki, rozmieszcza je w oknie i ustawia ich właściwości.
        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.folderBar = new System.Windows.Forms.TableLayoutPanel();
            this.folderCaption = new System.Windows.Forms.Label();
            this.folders = new System.Windows.Forms.ComboBox();
            this.addFolder = new System.Windows.Forms.Button();
            this.removeFolder = new System.Windows.Forms.Button();
            this.refresh = new System.Windows.Forms.Button();
            this.autoRefreshFiles = new System.Windows.Forms.CheckBox();
            this.searchBar = new System.Windows.Forms.TableLayoutPanel();
            this.searchCaption = new System.Windows.Forms.Label();
            this.phrase = new System.Windows.Forms.TextBox();
            this.matchCase = new System.Windows.Forms.CheckBox();
            this.useRegex = new System.Windows.Forms.CheckBox();
            this.searchFile = new System.Windows.Forms.Button();
            this.searchAll = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.split = new System.Windows.Forms.SplitContainer();
            this.tabs = new System.Windows.Forms.TabControl();
            this.filesTab = new System.Windows.Forms.TabPage();
            this.files = new System.Windows.Forms.DataGridView();
            this.resultsTab = new System.Windows.Forms.TabPage();
            this.resultsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.results = new System.Windows.Forms.DataGridView();
            this.resultLineText = new System.Windows.Forms.RichTextBox();
            this.resultBar = new System.Windows.Forms.TableLayoutPanel();
            this.resultInfo = new System.Windows.Forms.Label();
            this.previousResult = new System.Windows.Forms.Button();
            this.nextResult = new System.Windows.Forms.Button();
            this.showResultLine = new System.Windows.Forms.Button();
            this.exportResults = new System.Windows.Forms.Button();
            this.viewer = new System.Windows.Forms.TableLayoutPanel();
            this.fileInfo = new System.Windows.Forms.Label();
            this.autoRefreshPreview = new System.Windows.Forms.CheckBox();
            this.preview = new System.Windows.Forms.RichTextBox();
            this.pageBar = new System.Windows.Forms.TableLayoutPanel();
            this.pageInfo = new System.Windows.Forms.Label();
            this.fullLine = new System.Windows.Forms.Button();
            this.previousPage = new System.Windows.Forms.Button();
            this.nextPage = new System.Windows.Forms.Button();
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.status = new System.Windows.Forms.ToolStripStatusLabel();
            this.details = new System.Windows.Forms.ToolStripStatusLabel();
            this.layout.SuspendLayout();
            this.folderBar.SuspendLayout();
            this.searchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            this.tabs.SuspendLayout();
            this.filesTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.files)).BeginInit();
            this.resultsTab.SuspendLayout();
            this.resultsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.results)).BeginInit();
            this.resultBar.SuspendLayout();
            this.viewer.SuspendLayout();
            this.pageBar.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.SuspendLayout();
            //
            // layout
            //
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.folderBar, 0, 0);
            this.layout.Controls.Add(this.searchBar, 0, 1);
            this.layout.Controls.Add(this.split, 0, 2);
            this.layout.Controls.Add(this.statusBar, 0, 3);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Margin = new System.Windows.Forms.Padding(8);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(30, 20, 30, 0);
            this.layout.RowCount = 4;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layout.Size = new System.Drawing.Size(2400, 1550);
            this.layout.TabIndex = 0;
            //
            // folderBar
            //
            this.folderBar.AutoSize = true;
            this.folderBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.folderBar.ColumnCount = 6;
            this.folderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.folderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.folderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.folderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.folderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.folderBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.folderBar.Controls.Add(this.folderCaption, 0, 0);
            this.folderBar.Controls.Add(this.folders, 1, 0);
            this.folderBar.Controls.Add(this.addFolder, 2, 0);
            this.folderBar.Controls.Add(this.removeFolder, 3, 0);
            this.folderBar.Controls.Add(this.refresh, 4, 0);
            this.folderBar.Controls.Add(this.autoRefreshFiles, 5, 0);
            this.folderBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.folderBar.Location = new System.Drawing.Point(30, 20);
            this.folderBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.folderBar.Name = "folderBar";
            this.folderBar.RowCount = 1;
            this.folderBar.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.folderBar.Size = new System.Drawing.Size(2340, 67);
            this.folderBar.TabIndex = 0;
            //
            // folderCaption
            //
            this.folderCaption.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.folderCaption.AutoSize = true;
            this.folderCaption.Location = new System.Drawing.Point(8, 13);
            this.folderCaption.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.folderCaption.Name = "folderCaption";
            this.folderCaption.Size = new System.Drawing.Size(117, 41);
            this.folderCaption.TabIndex = 0;
            this.folderCaption.Text = "Foldery";
            //
            // folders
            //
            this.folders.AccessibleName = "Dodane foldery";
            this.folders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.folders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.folders.Location = new System.Drawing.Point(141, 8);
            this.folders.Margin = new System.Windows.Forms.Padding(8);
            this.folders.Name = "folders";
            this.folders.Size = new System.Drawing.Size(1415, 49);
            this.folders.TabIndex = 1;
            //
            // addFolder
            //
            this.addFolder.AutoSize = true;
            this.addFolder.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.addFolder.Location = new System.Drawing.Point(1572, 8);
            this.addFolder.Margin = new System.Windows.Forms.Padding(8);
            this.addFolder.Name = "addFolder";
            this.addFolder.Size = new System.Drawing.Size(193, 51);
            this.addFolder.TabIndex = 2;
            this.addFolder.Text = "Dodaj folder";
            //
            // removeFolder
            //
            this.removeFolder.AutoSize = true;
            this.removeFolder.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.removeFolder.Location = new System.Drawing.Point(1781, 8);
            this.removeFolder.Margin = new System.Windows.Forms.Padding(8);
            this.removeFolder.Name = "removeFolder";
            this.removeFolder.Size = new System.Drawing.Size(96, 51);
            this.removeFolder.TabIndex = 3;
            this.removeFolder.Text = "Usuń";
            //
            // refresh
            //
            this.refresh.AutoSize = true;
            this.refresh.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.refresh.Location = new System.Drawing.Point(1893, 8);
            this.refresh.Margin = new System.Windows.Forms.Padding(8);
            this.refresh.Name = "refresh";
            this.refresh.Size = new System.Drawing.Size(141, 51);
            this.refresh.TabIndex = 4;
            this.refresh.Text = "Odśwież";
            //
            // autoRefreshFiles
            //
            this.autoRefreshFiles.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.autoRefreshFiles.AutoSize = true;
            this.autoRefreshFiles.Location = new System.Drawing.Point(2050, 11);
            this.autoRefreshFiles.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.autoRefreshFiles.Name = "autoRefreshFiles";
            this.autoRefreshFiles.Size = new System.Drawing.Size(282, 45);
            this.autoRefreshFiles.TabIndex = 5;
            this.autoRefreshFiles.Text = "Auto lista";
            //
            // searchBar
            //
            this.searchBar.AutoSize = true;
            this.searchBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.searchBar.ColumnCount = 7;
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.searchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.searchBar.Controls.Add(this.searchCaption, 0, 0);
            this.searchBar.Controls.Add(this.phrase, 1, 0);
            this.searchBar.Controls.Add(this.matchCase, 2, 0);
            this.searchBar.Controls.Add(this.useRegex, 3, 0);
            this.searchBar.Controls.Add(this.searchFile, 4, 0);
            this.searchBar.Controls.Add(this.searchAll, 5, 0);
            this.searchBar.Controls.Add(this.cancel, 6, 0);
            this.searchBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchBar.Location = new System.Drawing.Point(30, 99);
            this.searchBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.searchBar.Name = "searchBar";
            this.searchBar.RowCount = 1;
            this.searchBar.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.searchBar.Size = new System.Drawing.Size(2340, 67);
            this.searchBar.TabIndex = 1;
            //
            // searchCaption
            //
            this.searchCaption.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.searchCaption.AutoSize = true;
            this.searchCaption.Location = new System.Drawing.Point(8, 13);
            this.searchCaption.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.searchCaption.Name = "searchCaption";
            this.searchCaption.Size = new System.Drawing.Size(101, 41);
            this.searchCaption.TabIndex = 0;
            this.searchCaption.Text = "Szukaj";
            //
            // phrase
            //
            this.phrase.AccessibleName = "Szukana fraza";
            this.phrase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.phrase.Location = new System.Drawing.Point(125, 8);
            this.phrase.Margin = new System.Windows.Forms.Padding(8);
            this.phrase.MaxLength = 2048;
            this.phrase.Name = "phrase";
            this.phrase.Size = new System.Drawing.Size(1451, 47);
            this.phrase.TabIndex = 1;
            //
            // matchCase
            //
            this.matchCase.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.matchCase.AutoSize = true;
            this.matchCase.Location = new System.Drawing.Point(1592, 11);
            this.matchCase.Margin = new System.Windows.Forms.Padding(8);
            this.matchCase.Name = "matchCase";
            this.matchCase.Size = new System.Drawing.Size(233, 45);
            this.matchCase.TabIndex = 2;
            this.matchCase.Text = "Wielkość liter";
            //
            // useRegex
            //
            this.useRegex.AccessibleName = "Wyrażenia regularne";
            this.useRegex.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.useRegex.AutoSize = true;
            this.useRegex.Margin = new System.Windows.Forms.Padding(8);
            this.useRegex.Name = "useRegex";
            this.useRegex.TabIndex = 3;
            this.useRegex.Text = "Regex";
            //
            // searchFile
            //
            this.searchFile.AutoSize = true;
            this.searchFile.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.searchFile.Location = new System.Drawing.Point(1841, 8);
            this.searchFile.Margin = new System.Windows.Forms.Padding(8);
            this.searchFile.Name = "searchFile";
            this.searchFile.Size = new System.Drawing.Size(128, 51);
            this.searchFile.TabIndex = 4;
            this.searchFile.Text = "W pliku";
            //
            // searchAll
            //
            this.searchAll.AutoSize = true;
            this.searchAll.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.searchAll.Location = new System.Drawing.Point(1985, 8);
            this.searchAll.Margin = new System.Windows.Forms.Padding(8);
            this.searchAll.Name = "searchAll";
            this.searchAll.Size = new System.Drawing.Size(219, 51);
            this.searchAll.TabIndex = 5;
            this.searchAll.Text = "We wszystkich";
            //
            // cancel
            //
            this.cancel.AutoSize = true;
            this.cancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.cancel.Location = new System.Drawing.Point(2220, 8);
            this.cancel.Margin = new System.Windows.Forms.Padding(8);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(112, 51);
            this.cancel.TabIndex = 6;
            this.cancel.Text = "Anuluj";
            //
            // split
            //
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.split.Location = new System.Drawing.Point(38, 186);
            this.split.Margin = new System.Windows.Forms.Padding(8);
            this.split.MinimumSize = new System.Drawing.Size(0, 502);
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // split.Panel1
            //
            this.split.Panel1.Controls.Add(this.tabs);
            this.split.Panel1MinSize = 100;
            //
            // split.Panel2
            //
            this.split.Panel2.Controls.Add(this.viewer);
            this.split.Panel2MinSize = 95;
            this.split.Size = new System.Drawing.Size(2324, 1302);
            this.split.SplitterDistance = 205;
            this.split.SplitterWidth = 15;
            this.split.TabIndex = 2;
            //
            // tabs
            //
            this.tabs.Controls.Add(this.filesTab);
            this.tabs.Controls.Add(this.resultsTab);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Margin = new System.Windows.Forms.Padding(8);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(2324, 205);
            this.tabs.TabIndex = 0;
            //
            // filesTab
            //
            this.filesTab.Controls.Add(this.files);
            this.filesTab.Location = new System.Drawing.Point(10, 58);
            this.filesTab.Margin = new System.Windows.Forms.Padding(8);
            this.filesTab.Name = "filesTab";
            this.filesTab.Size = new System.Drawing.Size(2304, 137);
            this.filesTab.TabIndex = 0;
            this.filesTab.Text = "Pliki";
            //
            // files
            //
            this.files.AccessibleName = "Lista plików";
            this.files.AllowUserToAddRows = false;
            this.files.AllowUserToDeleteRows = false;
            this.files.AllowUserToResizeRows = false;
            this.files.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.files.BackgroundColor = System.Drawing.SystemColors.Window;
            this.files.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.files.Dock = System.Windows.Forms.DockStyle.Fill;
            this.files.Location = new System.Drawing.Point(0, 0);
            this.files.Margin = new System.Windows.Forms.Padding(8);
            this.files.MultiSelect = false;
            this.files.Name = "files";
            this.files.ReadOnly = true;
            this.files.RowHeadersVisible = false;
            this.files.RowHeadersWidth = 102;
            this.files.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.files.Size = new System.Drawing.Size(2304, 137);
            this.files.TabIndex = 0;
            //
            // resultsTab
            //
            this.resultsTab.Controls.Add(this.resultsLayout);
            this.resultsTab.Location = new System.Drawing.Point(10, 58);
            this.resultsTab.Margin = new System.Windows.Forms.Padding(8);
            this.resultsTab.Name = "resultsTab";
            this.resultsTab.Size = new System.Drawing.Size(2304, 137);
            this.resultsTab.TabIndex = 1;
            this.resultsTab.Text = "Wyniki";
            //
            // resultsLayout
            //
            this.resultsLayout.ColumnCount = 1;
            this.resultsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resultsLayout.Controls.Add(this.results, 0, 0);
            this.resultsLayout.Controls.Add(this.resultLineText, 0, 0);
            this.resultsLayout.Controls.Add(this.resultBar, 0, 1);
            this.resultsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultsLayout.Location = new System.Drawing.Point(0, 0);
            this.resultsLayout.Margin = new System.Windows.Forms.Padding(8);
            this.resultsLayout.Name = "resultsLayout";
            this.resultsLayout.RowCount = 2;
            this.resultsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resultsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.resultsLayout.Size = new System.Drawing.Size(2304, 137);
            this.resultsLayout.TabIndex = 0;
            //
            // results
            //
            this.results.AccessibleName = "Wyniki wyszukiwania";
            this.results.AllowUserToAddRows = false;
            this.results.AllowUserToDeleteRows = false;
            this.results.AllowUserToResizeRows = false;
            this.results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.results.BackgroundColor = System.Drawing.SystemColors.Window;
            this.results.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.results.Dock = System.Windows.Forms.DockStyle.Fill;
            this.results.Location = new System.Drawing.Point(8, -220);
            this.results.Margin = new System.Windows.Forms.Padding(8);
            this.results.MultiSelect = false;
            this.results.Name = "results";
            this.results.ReadOnly = true;
            this.results.RowHeadersVisible = false;
            this.results.RowHeadersWidth = 102;
            this.results.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.results.Size = new System.Drawing.Size(2288, 349);
            this.results.TabIndex = 0;
            //
            // resultLineText
            //
            this.resultLineText.AccessibleName = "Pełna treść wybranego wyniku";
            this.resultLineText.DetectUrls = false;
            this.resultLineText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultLineText.Location = new System.Drawing.Point(8, 8);
            this.resultLineText.Margin = new System.Windows.Forms.Padding(8);
            this.resultLineText.Name = "resultLineText";
            this.resultLineText.ReadOnly = true;
            this.resultLineText.Size = new System.Drawing.Size(2288, 1);
            this.resultLineText.TabIndex = 0;
            this.resultLineText.Text = "";
            this.resultLineText.Visible = false;
            //
            // resultBar
            //
            this.resultBar.AutoSize = true;
            this.resultBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.resultBar.ColumnCount = 5;
            this.resultBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.resultBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.resultBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.resultBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.resultBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.resultBar.Controls.Add(this.resultInfo, 0, 0);
            this.resultBar.Controls.Add(this.previousResult, 1, 0);
            this.resultBar.Controls.Add(this.nextResult, 2, 0);
            this.resultBar.Controls.Add(this.showResultLine, 3, 0);
            this.resultBar.Controls.Add(this.exportResults, 4, 0);
            this.resultBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultBar.Location = new System.Drawing.Point(0, 137);
            this.resultBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.resultBar.Name = "resultBar";
            this.resultBar.RowCount = 1;
            this.resultBar.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.resultBar.Size = new System.Drawing.Size(2304, 67);
            this.resultBar.TabIndex = 1;
            //
            // resultInfo
            //
            this.resultInfo.AutoEllipsis = true;
            this.resultInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultInfo.Location = new System.Drawing.Point(8, 0);
            this.resultInfo.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.resultInfo.Name = "resultInfo";
            this.resultInfo.Size = new System.Drawing.Size(1288, 67);
            this.resultInfo.TabIndex = 0;
            this.resultInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // previousResult
            //
            this.previousResult.AutoSize = true;
            this.previousResult.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.previousResult.Location = new System.Drawing.Point(1312, 8);
            this.previousResult.Margin = new System.Windows.Forms.Padding(8);
            this.previousResult.Name = "previousResult";
            this.previousResult.Size = new System.Drawing.Size(246, 51);
            this.previousResult.TabIndex = 1;
            this.previousResult.Text = "Poprzedni wynik";
            //
            // nextResult
            //
            this.nextResult.AutoSize = true;
            this.nextResult.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.nextResult.Location = new System.Drawing.Point(1574, 8);
            this.nextResult.Margin = new System.Windows.Forms.Padding(8);
            this.nextResult.Name = "nextResult";
            this.nextResult.Size = new System.Drawing.Size(238, 51);
            this.nextResult.TabIndex = 2;
            this.nextResult.Text = "Następny wynik";
            //
            // showResultLine
            //
            this.showResultLine.AutoSize = true;
            this.showResultLine.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.showResultLine.Location = new System.Drawing.Point(1828, 8);
            this.showResultLine.Margin = new System.Windows.Forms.Padding(8);
            this.showResultLine.Name = "showResultLine";
            this.showResultLine.Size = new System.Drawing.Size(199, 51);
            this.showResultLine.TabIndex = 3;
            this.showResultLine.Text = "Treść wiersza";
            //
            // exportResults
            //
            this.exportResults.AutoSize = true;
            this.exportResults.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.exportResults.Location = new System.Drawing.Point(2043, 8);
            this.exportResults.Margin = new System.Windows.Forms.Padding(8);
            this.exportResults.Name = "exportResults";
            this.exportResults.Size = new System.Drawing.Size(253, 51);
            this.exportResults.TabIndex = 4;
            this.exportResults.Text = "Eksportuj do TXT";
            //
            // viewer
            //
            this.viewer.ColumnCount = 2;
            this.viewer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.viewer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.viewer.Controls.Add(this.fileInfo, 0, 0);
            this.viewer.Controls.Add(this.autoRefreshPreview, 1, 0);
            this.viewer.Controls.Add(this.preview, 0, 1);
            this.viewer.Controls.Add(this.pageBar, 0, 2);
            this.viewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewer.Location = new System.Drawing.Point(0, 0);
            this.viewer.Margin = new System.Windows.Forms.Padding(8);
            this.viewer.Name = "viewer";
            this.viewer.RowCount = 3;
            this.viewer.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.viewer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.viewer.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.viewer.Size = new System.Drawing.Size(2324, 1082);
            this.viewer.TabIndex = 0;
            //
            // fileInfo
            //
            this.fileInfo.AutoEllipsis = true;
            this.fileInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileInfo.Location = new System.Drawing.Point(8, 0);
            this.fileInfo.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.fileInfo.Name = "fileInfo";
            this.fileInfo.Size = new System.Drawing.Size(1950, 62);
            this.fileInfo.TabIndex = 0;
            this.fileInfo.Text = "Wybierz plik z listy";
            this.fileInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // autoRefreshPreview
            //
            this.autoRefreshPreview.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.autoRefreshPreview.AutoSize = true;
            this.autoRefreshPreview.Location = new System.Drawing.Point(1974, 8);
            this.autoRefreshPreview.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.autoRefreshPreview.Name = "autoRefreshPreview";
            this.autoRefreshPreview.Size = new System.Drawing.Size(342, 45);
            this.autoRefreshPreview.TabIndex = 3;
            this.autoRefreshPreview.Text = "Auto podgląd";
            //
            // preview
            //
            this.preview.AccessibleName = "Podgląd pliku";
            this.preview.BackColor = System.Drawing.SystemColors.Window;
            this.viewer.SetColumnSpan(this.preview, 2);
            this.preview.DetectUrls = false;
            this.preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.preview.Font = new System.Drawing.Font("Consolas", 10F);
            this.preview.HideSelection = false;
            this.preview.Location = new System.Drawing.Point(8, 70);
            this.preview.Margin = new System.Windows.Forms.Padding(8);
            this.preview.Name = "preview";
            this.preview.ReadOnly = true;
            this.preview.Size = new System.Drawing.Size(2308, 925);
            this.preview.TabIndex = 1;
            this.preview.Text = "";
            this.preview.WordWrap = false;
            //
            // pageBar
            //
            this.pageBar.AutoSize = true;
            this.pageBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pageBar.ColumnCount = 4;
            this.viewer.SetColumnSpan(this.pageBar, 2);
            this.pageBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.pageBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.pageBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.pageBar.Controls.Add(this.pageInfo, 0, 0);
            this.pageBar.Controls.Add(this.fullLine, 1, 0);
            this.pageBar.Controls.Add(this.previousPage, 2, 0);
            this.pageBar.Controls.Add(this.nextPage, 3, 0);
            this.pageBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageBar.Location = new System.Drawing.Point(0, 1003);
            this.pageBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pageBar.Name = "pageBar";
            this.pageBar.RowCount = 1;
            this.pageBar.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.pageBar.Size = new System.Drawing.Size(2324, 67);
            this.pageBar.TabIndex = 2;
            //
            // pageInfo
            //
            this.pageInfo.AutoEllipsis = true;
            this.pageInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageInfo.Location = new System.Drawing.Point(8, 0);
            this.pageInfo.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.pageInfo.Name = "pageInfo";
            this.pageInfo.Size = new System.Drawing.Size(1557, 67);
            this.pageInfo.TabIndex = 0;
            this.pageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // fullLine
            //
            this.fullLine.AutoSize = true;
            this.fullLine.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.fullLine.Location = new System.Drawing.Point(1581, 8);
            this.fullLine.Margin = new System.Windows.Forms.Padding(8);
            this.fullLine.Name = "fullLine";
            this.fullLine.Size = new System.Drawing.Size(190, 51);
            this.fullLine.TabIndex = 1;
            this.fullLine.Text = "Pełny wiersz";
            //
            // previousPage
            //
            this.previousPage.AutoSize = true;
            this.previousPage.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.previousPage.Location = new System.Drawing.Point(1787, 8);
            this.previousPage.Margin = new System.Windows.Forms.Padding(8);
            this.previousPage.Name = "previousPage";
            this.previousPage.Size = new System.Drawing.Size(268, 51);
            this.previousPage.TabIndex = 2;
            this.previousPage.Text = "Poprzednia strona";
            //
            // nextPage
            //
            this.nextPage.AutoSize = true;
            this.nextPage.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.nextPage.Location = new System.Drawing.Point(2071, 8);
            this.nextPage.Margin = new System.Windows.Forms.Padding(8);
            this.nextPage.Name = "nextPage";
            this.nextPage.Size = new System.Drawing.Size(245, 51);
            this.nextPage.TabIndex = 3;
            this.nextPage.Text = "Następna strona";
            //
            // statusBar
            //
            this.statusBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusBar.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.status,
            this.details});
            this.statusBar.Location = new System.Drawing.Point(30, 1496);
            this.statusBar.Name = "statusBar";
            this.statusBar.Padding = new System.Windows.Forms.Padding(2, 0, 35, 0);
            this.statusBar.Size = new System.Drawing.Size(2340, 54);
            this.statusBar.TabIndex = 3;
            //
            // status
            //
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(2045, 41);
            this.status.Spring = true;
            this.status.Text = "Dodaj folder z plikami TXT.";
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // details
            //
            this.details.IsLink = true;
            this.details.Visible = false;
            this.details.Name = "details";
            this.details.Size = new System.Drawing.Size(258, 41);
            this.details.Text = "Szczegóły błędów";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(240F, 240F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(2400, 1550);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(8);
            this.MinimumSize = new System.Drawing.Size(1752, 968);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Przeglądarka logów";
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.folderBar.ResumeLayout(false);
            this.folderBar.PerformLayout();
            this.searchBar.ResumeLayout(false);
            this.searchBar.PerformLayout();
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.filesTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.files)).EndInit();
            this.resultsTab.ResumeLayout(false);
            this.resultsLayout.ResumeLayout(false);
            this.resultsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.results)).EndInit();
            this.resultBar.ResumeLayout(false);
            this.resultBar.PerformLayout();
            this.viewer.ResumeLayout(false);
            this.viewer.PerformLayout();
            this.pageBar.ResumeLayout(false);
            this.pageBar.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.ResumeLayout(false);
        }

        private TableLayoutPanel layout;
        private TableLayoutPanel folderBar;
        private TableLayoutPanel searchBar;
        private TableLayoutPanel resultsLayout;
        private TableLayoutPanel resultBar;
        private TableLayoutPanel viewer;
        private TableLayoutPanel pageBar;
        private Label folderCaption;
        private Label searchCaption;
        private Label resultInfo;
        private Label fileInfo;
        private Label pageInfo;
        private ComboBox folders;
        private Button addFolder;
        private Button removeFolder;
        private Button refresh;
        private Button searchFile;
        private Button searchAll;
        private Button cancel;
        private Button previousResult;
        private Button nextResult;
        private Button showResultLine;
        private Button exportResults;
        private Button fullLine;
        private Button previousPage;
        private Button nextPage;
        private TextBox phrase;
        private CheckBox matchCase;
        private CheckBox useRegex;
        private CheckBox autoRefreshFiles;
        private CheckBox autoRefreshPreview;
        private SplitContainer split;
        private TabControl tabs;
        private TabPage filesTab;
        private TabPage resultsTab;
        private DataGridView files;
        private DataGridView results;
        private RichTextBox preview;
        private RichTextBox resultLineText;
        private StatusStrip statusBar;
        private ToolStripStatusLabel status;
        private ToolStripStatusLabel details;
    }
}
