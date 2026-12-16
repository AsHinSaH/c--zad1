using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__zad_1
{
    public partial class Form1
    {
        private readonly List<SearchPosition> resultHistory = new List<SearchPosition>();
        private SearchPage searchPage;
        private int SelectedResult => results.CurrentCell?.RowIndex ?? -1;

        private async void SearchOnEnter(object sender, KeyEventArgs args)
        {
            if (args.KeyCode == Keys.Enter)
            {
                args.SuppressKeyPress = true;
                if (searchFile.Enabled || searchAll.Enabled)
                {
                    await StartSearch(searchFile.Enabled && !args.Control);
                }
            }
        }

        private async Task StartSearch(bool inFile)
        {
            string path = inFile ? currentFile : null;
            string[] directories = inFile ? null : folders.Items.Cast<string>().ToArray();
            SearchQuery query;
            try
            {
                query = new SearchQuery(phrase.Text, matchCase.Checked, everyOccurrence: inFile,
                    useRegex: useRegex.Checked, singleFilePath: path);
            }
            catch (ArgumentException ex)
            {
                ShowOperationMessage("Nieprawidłowe wyrażenie regularne. Popraw wzorzec.", ex.Message);
                phrase.Focus();
                return;
            }

            Catalog previous = catalog;
            bool loaded = await Run("Wyszukiwanie…",
                token => LogCatalog.FirstPage(directories, previous, query, token),
                ShowFirstPage);
            if (loaded && searchPage.Hits.Count > 0)
            {
                await OpenResult(0);
            }
        }

        private void ShowFirstPage((CatalogUpdate Scan, SearchPage Page) result)
        {
            if (result.Scan != null)
            {
                ApplyScan(result.Scan);
            }
            if (result.Page.Hits.Count == 0)
            {
                ClearHighlight();
            }
            resultHistory.Clear();
            resultHistory.Add(result.Page.Start);
            errors.Clear();
            DisplayResults(result.Page);
        }

        private bool CanMoveResult(int direction)
        {
            if (searchPage == null)
            {
                return false;
            }
            if (direction < 0)
            {
                return SelectedResult > 0 || resultHistory.Count > 1;
            }
            return SelectedResult + 1 < searchPage.Hits.Count || searchPage.Next != null;
        }

        private async Task MoveResult(int direction)
        {
            if (!CanMoveResult(direction))
            {
                return;
            }
            int index = SelectedResult + direction;
            if (index >= 0 && index < searchPage.Hits.Count)
            {
                await OpenResult(index);
                return;
            }
            SearchPosition target = direction < 0 ? resultHistory[resultHistory.Count - 2] : searchPage.Next;
            SearchPage current = searchPage;
            await Run("Wczytywanie strony wyników…",
                token => ReadResultPage(current, target, direction, token),
                result =>
                {
                    if (result.Preview == null)
                    {
                        InvalidateResults();
                        return;
                    }
                    if (direction < 0)
                    {
                        resultHistory.RemoveAt(resultHistory.Count - 1);
                    }
                    else
                    {
                        resultHistory.Add(target);
                    }
                    DisplayResults(result.Page);
                    SearchHit hit = result.Page.Hits[result.Index];
                    ShowPage(hit.File, result.Preview, hit);
                    SelectDisplayedResult(hit, result.Index);
                }, "Nie udało się odczytać strony. Sprawdź dostęp do pliku i spróbuj ponownie.");
        }

        private static (SearchPage Page, LogPage Preview, int Index) ReadResultPage(
            SearchPage current, SearchPosition target, int direction, CancellationToken token)
        {
            try
            {
                var page = LogCatalog.Search(current.Files, target, current.Query, token);
                token.ThrowIfCancellationRequested();
                if (page.Hits.Count == 0)
                {
                    return default;
                }
                int index = direction < 0 ? page.Hits.Count - 1 : 0;
                SearchHit hit = page.Hits[index];
                var preview = LogReader.LoadPage(hit.File, token, hit: hit);
                return (page, preview, index);
            }
            catch (LogChangedException)
            {
                return default;
            }
        }

        private void ClearHighlight()
        {
            if (currentPage?.Hit != null)
            {
                previewRefreshOperation?.Cancel();
                currentPage = currentPage.WithoutHit();
                if (fragment == null)
                {
                    preview.SelectionLength = 0;
                }
            }
        }

        private void InvalidateResults(string message = "Treść pliku zmieniła się. Ponów wyszukiwanie.")
        {
            ClearHighlight();
            searchPage = null;
            resultHistory.Clear();
            results.DataSource = null;
            ShowResultList();
            status.Text = message;
        }

        private void DisplayResults(SearchPage page)
        {
            AddErrors(page.Errors);
            searchPage = page;
            ShowResultList();
            results.DataSource = page.Hits;
            results.ClearSelection();
            tabs.SelectedTab = resultsTab;
            status.Text = page.Hits.Count == 0 ? "Brak wyników dla podanej frazy." : "Wybierz wynik, aby otworzyć plik.";
        }

        private async Task OpenResult(int index)
        {
            if (searchPage == null || index < 0 || index >= searchPage.Hits.Count || operation != null)
            {
                return;
            }
            SearchHit hit = searchPage.Hits[index];
            await OpenPage(hit.File, hit);
            SelectDisplayedResult(hit, index);
        }

        private void SelectDisplayedResult(SearchHit hit, int index)
        {
            if (IsDisposed || searchPage == null)
            {
                return;
            }

            int shown = currentPage?.Hit == hit ? index : searchPage.Hits.IndexOf(currentPage?.Hit);
            if (shown >= 0)
            {
                results.CurrentCell = results.Rows[shown].Cells[0];
                results.Rows[shown].Selected = true;
            }
            else
            {
                results.CurrentCell = null;
                results.ClearSelection();
            }
        }
    }
}
