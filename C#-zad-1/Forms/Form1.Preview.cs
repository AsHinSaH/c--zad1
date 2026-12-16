using System;
using System.Threading;
using System.Threading.Tasks;

namespace C__zad_1
{
    public partial class Form1
    {
        private readonly System.Windows.Forms.Timer previewRefreshTimer;
        private CancellationTokenSource previewRefreshOperation;
        private string currentFile;
        private LogPage currentPage;
        private LineFragment fragment;
        private int fragmentLine;

        private Task OpenPage(string path, SearchHit hit = null, int direction = 0)
        {
            LogPage previous = path == currentFile && (hit != null || direction != 0)
                ? currentPage : null;
            return Run("Odczyt pliku…", token => LogReader.LoadPage(path, token, previous, hit, direction),
                page => ShowPage(path, page, hit));
        }

        private void ShowPage(string path, LogPage page, SearchHit hit)
        {
            int matchLength = hit?.MatchText.Length ?? 0;
            if (hit != null && (page == null || page.FileReplaced || page.SelectionLength != matchLength ||
                string.Compare(page.Text, page.Selection, hit.MatchText, 0, matchLength, searchPage.Query.Comparison) != 0))
            {
                InvalidateResults();
                return;
            }
            previewError = null;
            UpdateErrorLink();
            currentFile = path;
            currentPage = page;
            if (page.FileReplaced && searchPage != null)
            {
                InvalidateResults();
            }
            fileInfo.Text = path;
            DisplayPage();
            status.Text = hit == null ? "Podgląd pliku" : $"Wiersz {hit.Line:N0}, kolumna {hit.Column:N0}";
        }

        private void DisplayPage(bool preserveSelection = false)
        {
            fragment = null;
            DisplayPreviewText(currentPage.Text, preserveSelection, currentPage.Selection, currentPage.SelectionLength);
            pageInfo.Text = currentPage.LastLine == 0 ? "Pusty plik"
                : $"Wiersze {currentPage.FirstLine:N0}–{currentPage.LastLine:N0}";
        }

        private void DisplayPreviewText(string text, bool preserveSelection, int selection = 0, int length = 0)
        {
            if (preserveSelection)
            {
                selection = preview.SelectionStart;
                length = preview.SelectionLength;
                if (length > 0 && (selection + length > text.Length ||
                    string.CompareOrdinal(text, selection, preview.SelectedText, 0, length) != 0))
                {
                    length = 0;
                }
            }
            if (preview.Text != text)
            {
                preview.Text = text;
            }
            int start = Math.Min(selection, preview.TextLength);
            preview.Select(start, Math.Min(length, preview.TextLength - start));
            preview.ScrollToCaret();
        }

        private Task MovePage(int direction)
        {
            if (fragment != null)
            {
                FragmentPosition position = direction < 0 ? fragment.Position.Previous : fragment.Next;
                return position == null ? Task.CompletedTask : OpenFragment(fragmentLine, position);
            }
            return OpenPage(currentFile, direction: direction);
        }

        private async Task ToggleFullLine()
        {
            if (fragment != null)
            {
                DisplayPage();
                UpdateControls();
                return;
            }
            int index = preview.GetLineFromCharIndex(preview.SelectionStart);
            if (index >= 0 && index < currentPage.Lines.Count)
            {
                await OpenFragment(index, new FragmentPosition());
            }
        }

        private Task OpenFragment(int index, FragmentPosition position)
        {
            string path = currentFile;
            LogPage page = currentPage;
            return Run("Odczyt wiersza…", token => LogReader.LoadFragment(path, page, index, position, token), value =>
            {
                DisplayFragment(index, value);
                status.Text = "Pełna treść wiersza";
            });
        }

        private void DisplayFragment(int index, LineFragment value, bool preserveSelection = false)
        {
            fragment = value;
            fragmentLine = index;
            DisplayPreviewText(value.Text, preserveSelection);
            pageInfo.Text = value.Describe(currentPage.FirstLine + index);
        }

        private async Task RefreshCurrentPreview()
        {
            if (!autoRefreshPreview.Checked || currentPage == null || operation != null || previewRefreshOperation != null)
            {
                return;
            }

            string path = currentFile;
            LogPage previousPage = currentPage;
            LineFragment previousFragment = fragment;
            int lineIndex = fragmentLine;
            using (var source = new CancellationTokenSource())
            {
                previewRefreshOperation = source;
                try
                {
                    var update = await Task.Run(() =>
                        ReadUpdatedPreview(path, previousPage, previousFragment, lineIndex, source.Token));
                    if (source.IsCancellationRequested || IsDisposed || currentPage != previousPage || fragment != previousFragment)
                    {
                        return;
                    }

                    previewError = null;
                    UpdateErrorLink();
                    if (update.Page != null && update.Page != previousPage)
                    {
                        ApplyUpdatedPreview(update.Page, update.Fragment);
                    }
                }
                catch (OperationCanceledException) when (source.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex) when (LogCatalog.IsFileError(ex))
                {
                    if (!IsDisposed && !source.IsCancellationRequested)
                    {
                        previewError = path + " — " + ex.Message;
                        UpdateErrorLink();
                    }
                }
                finally
                {
                    previewRefreshOperation = null;
                }
            }
        }

        private static (LogPage Page, LineFragment Fragment) ReadUpdatedPreview(string path,
            LogPage previous, LineFragment openFragment, int index, CancellationToken token)
        {
            LogPage page = LogReader.LoadPage(path, token, previous, previous.Hit);
            if (page == null || page == previous || page.FileReplaced || openFragment == null ||
                page.Version.Length <= previous.Version.Length || index >= page.Lines.Count)
            {
                return (page, null);
            }
            return (page, LogReader.LoadFragment(path, page, index, openFragment.Position, token));
        }

        private void ApplyUpdatedPreview(LogPage page, LineFragment updatedFragment)
        {
            LogPage previous = currentPage;
            bool appended = !page.FileReplaced && page.Version.Length > previous.Version.Length;
            currentPage = page;
            if (searchPage != null && (page.FileReplaced || (previous.Hit != null && !page.HasSameSelection(previous))))
            {
                InvalidateResults();
            }

            if (updatedFragment != null)
            {
                if (updatedFragment.Text == fragment.Text)
                {
                    fragment = updatedFragment;
                }
                else
                {
                    DisplayFragment(fragmentLine, updatedFragment, preserveSelection: true);
                }
            }
            else if (!appended || fragment != null || page.Text != previous.Text)
            {
                DisplayPage(preserveSelection: fragment == null && appended);
            }
            UpdateControls();
        }
    }
}
