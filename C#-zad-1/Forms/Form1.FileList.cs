using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__zad_1
{
    public partial class Form1
    {
        private readonly System.Windows.Forms.Timer fileListRefreshTimer;
        private Catalog catalog = new Catalog();
        private CancellationTokenSource fileListRefreshOperation;

        private async void AddFolder(object sender, EventArgs args)
        {
            using (var dialog = new FolderBrowserDialog
            {
                Description = "Wybierz folder z plikami TXT.",
                ShowNewFolderButton = false
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                string path = dialog.SelectedPath;
                for (int i = 0; i < folders.Items.Count; i++)
                {
                    if (StringComparer.OrdinalIgnoreCase.Equals((string)folders.Items[i], path))
                    {
                        folders.SelectedIndex = i;
                        return;
                    }
                }
                await RefreshFiles(folders.Items.Cast<string>().Concat(new[] { path }).ToArray(),
                    folders.Items.Count, saveFolders: true);
            }
        }

        private async void RemoveFolder(object sender, EventArgs args)
        {
            int index = folders.SelectedIndex;
            string[] paths = folders.Items.Cast<string>().Where((_, i) => i != index).ToArray();
            await RefreshFiles(paths, Math.Min(index, paths.Length - 1), saveFolders: true);
        }

        private Task RefreshFiles()
        {
            return RefreshFiles(folders.Items.Cast<string>().ToArray(), folders.SelectedIndex);
        }

        private Task RefreshFiles(string[] paths, int selectedFolder, bool saveFolders = false)
        {
            Catalog previous = catalog;
            string singleFile = searchPage?.Query.SingleFilePath;
            return Run("Sprawdzanie folderów…", token => LogCatalog.Rescan(paths, previous, singleFile, token), update =>
            {
                if (saveFolders)
                {
                    folders.Items.Clear();
                    folders.Items.AddRange(paths);
                    folders.SelectedIndex = selectedFolder;
                }
                errors.Clear();
                status.Text = $"Pliki: {update.Catalog.Files.Count:N0}   |   Foldery: {paths.Length:N0}";
                ApplyScan(update);
                if (saveFolders || searchPage == null)
                {
                    tabs.SelectedTab = filesTab;
                }
                if (saveFolders)
                {
                    SaveFolders(paths);
                }
            });
        }

        private Task OpenFileRow(int index)
        {
            return index < 0 || index >= catalog.Files.Count || operation != null
                ? Task.CompletedTask
                : OpenPage(catalog.Files[index].Path);
        }

        private async Task RefreshFileListAutomatically()
        {
            if (!autoRefreshFiles.Checked || folders.Items.Count == 0 || operation != null || fileListRefreshOperation != null)
            {
                return;
            }

            string[] paths = folders.Items.Cast<string>().ToArray();
            Catalog previous = catalog;
            string singleFile = searchPage?.Query.SingleFilePath;
            using (var source = new CancellationTokenSource())
            {
                fileListRefreshOperation = source;
                try
                {
                    var update = await Task.Run(() => LogCatalog.Rescan(paths, previous, singleFile, source.Token));
                    if (source.IsCancellationRequested || IsDisposed)
                    {
                        return;
                    }

                    ApplyScan(update);
                    if (update.Changed)
                    {
                        UpdateControls();
                    }
                }
                finally
                {
                    fileListRefreshOperation = null;
                }
            }
        }

        private void ApplyScan(CatalogUpdate update)
        {
            scanErrors = update.Catalog.Errors;
            UpdateErrorLink();
            if (!update.Changed)
            {
                return;
            }

            if (update.ResetResults && searchPage != null)
            {
                InvalidateResults("Lista lub zawartość plików zmieniła się. Ponów wyszukiwanie.");
            }

            UpdateFileList(update.Catalog);
        }

        private void UpdateFileList(Catalog updated)
        {
            string selectedPath = files.SelectedRows.Count > 0
                ? (files.SelectedRows[0].DataBoundItem as LogFile)?.Path
                : null;
            int column = files.CurrentCell?.ColumnIndex ?? 0;
            int firstVisibleRow = files.FirstDisplayedScrollingRowIndex;
            string firstVisiblePath = firstVisibleRow >= 0
                ? (files.Rows[firstVisibleRow].DataBoundItem as LogFile)?.Path
                : null;

            int selectedRow = updated.IndexOf(selectedPath);
            int scrollRow = updated.IndexOf(firstVisiblePath);
            if (currentFile != null && updated.IndexOf(currentFile) < 0)
            {
                previewRefreshOperation?.Cancel();
                previewError = null;
                UpdateErrorLink();
                currentFile = null;
                currentPage = null;
                fragment = null;
                fileInfo.Text = "Wybierz plik z listy";
                pageInfo.Text = string.Empty;
                preview.Clear();
            }
            catalog = updated;
            files.DataSource = updated.Files;
            files.ClearSelection();

            if (selectedRow >= 0)
            {
                files.CurrentCell = files.Rows[selectedRow].Cells[column];
                files.Rows[selectedRow].Selected = true;
            }

            if (scrollRow >= 0 && files.DisplayedRowCount(false) > 0)
            {
                files.FirstDisplayedScrollingRowIndex = scrollRow;
            }
        }
    }
}
