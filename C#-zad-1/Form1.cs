using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__zad_1
{
    public partial class Form1 : Form
    {
        private const int AutomaticRefreshSeconds = 10;

        public Form1()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            addFolder.Click += AddFolder;
            removeFolder.Click += RemoveFolder;
            refresh.Click += async (sender, args) => await RefreshFiles();
            folders.SelectedIndexChanged += (sender, args) => UpdateControls();
            phrase.TextChanged += (sender, args) => UpdateSearchButtons();
            phrase.KeyDown += SearchOnEnter;
            searchFile.Click += async (sender, args) => await StartSearch(true);
            searchAll.Click += async (sender, args) => await StartSearch(false);
            cancel.Click += (sender, args) => CancelOperation();
            BindRows(files, OpenFileRow);
            BindRows(results, OpenResult);
            results.CurrentCellChanged += (sender, args) => UpdateControls();
            previousPage.Click += async (sender, args) => await MovePage(-1);
            nextPage.Click += async (sender, args) => await MovePage(1);
            fullLine.Click += async (sender, args) => await ToggleFullLine();
            previousResult.Click += async (sender, args) => await NavigateResults(-1);
            nextResult.Click += async (sender, args) => await NavigateResults(1);
            showResultLine.Click += async (sender, args) => await ToggleResultLine();
            exportResults.Click += ExportResults;
            details.Click += (sender, args) => MessageBox.Show(this, string.Join(Environment.NewLine, CurrentErrors),
                "Szczegóły błędów", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Shown += async (sender, args) => await RestoreFolders();
            fileListRefreshTimer = CreateRefreshTimer(autoRefreshFiles, RefreshFileListAutomatically,
                () => fileListRefreshOperation?.Cancel());
            previewRefreshTimer = CreateRefreshTimer(autoRefreshPreview, RefreshCurrentPreview,
                () => previewRefreshOperation?.Cancel());
            Disposed += (sender, args) =>
            {
                operation?.Cancel();
                fileListRefreshOperation?.Cancel();
                previewRefreshOperation?.Cancel();
                fileListRefreshTimer.Dispose();
                previewRefreshTimer.Dispose();
            };
            UpdateControls();
        }

        private static Timer CreateRefreshTimer(CheckBox option, Func<Task> refreshAction, Action cancelAction)
        {
            option.Text += $" co {AutomaticRefreshSeconds} s";
            var timer = new Timer { Interval = AutomaticRefreshSeconds * 1000 };
            timer.Tick += async (sender, args) => await refreshAction();
            option.CheckedChanged += (sender, args) =>
            {
                timer.Enabled = option.Checked;
                if (!option.Checked)
                {
                    cancelAction();
                }
            };
            return timer;
        }

        private static void BindRows(DataGridView grid, Func<int, Task> open)
        {
            grid.CellClick += async (sender, args) => await open(args.RowIndex);
            grid.KeyDown += async (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter && grid.CurrentCell != null)
                {
                    args.SuppressKeyPress = true;
                    await open(grid.CurrentCell.RowIndex);
                }
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            FitToWorkingArea(Screen.GetWorkingArea(Cursor.Position));
            FitTables();
            base.OnLoad(e);
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            BeginInvoke(new Action(FitTables));
        }

        private void FitTables()
        {
            int available = split.Height - split.SplitterWidth;
            int tableHeight = Math.Min(12 * Font.Height, available / 2);
            split.SplitterDistance = Math.Max(split.Panel1MinSize, Math.Min(tableHeight, available - split.Panel2MinSize));
        }

        private void FitToWorkingArea(Rectangle area)
        {
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            int width = Math.Min(Width, area.Width);
            int height = Math.Min(Height, area.Height);
            Bounds = new Rectangle(area.Left + (area.Width - width) / 2,
                area.Top + (area.Height - height) / 2, width, height);
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F) && phrase.Enabled)
            {
                phrase.Focus();
                phrase.SelectAll();
                return true;
            }

            if (keyData == Keys.Escape && cancel.Enabled)
            {
                cancel.PerformClick();
                return true;
            }

            switch (keyData)
            {
                case Keys.F3 when operation == null && CanMoveResult(1):
                    MoveResultFromShortcut(nextResult);
                    return true;
                case Keys.Shift | Keys.F3 when operation == null && CanMoveResult(-1):
                    MoveResultFromShortcut(previousResult);
                    return true;
                default:
                    return base.ProcessCmdKey(ref message, keyData);
            }
        }

        private void MoveResultFromShortcut(Button button)
        {
            if (resultLineFragment != null)
            {
                ShowResultList();
                UpdateControls();
            }
            tabs.SelectedTab = resultsTab;
            button.PerformClick();
        }
    }
}
