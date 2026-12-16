using System.Windows.Forms;

namespace C__zad_1
{
    public partial class Form1
    {
        private void UpdateSearchButtons()
        {
            bool ready = operation == null && phrase.TextLength > 0;
            searchFile.Enabled = ready && currentFile != null;
            searchAll.Enabled = ready && folders.Items.Count > 0;
        }

        private void UpdateControls()
        {
            bool idle = operation == null;
            folders.Enabled = addFolder.Enabled = idle;
            removeFolder.Enabled = idle && folders.SelectedIndex >= 0;
            refresh.Enabled = idle && folders.Items.Count > 0;
            phrase.Enabled = matchCase.Enabled = useRegex.Enabled = idle;
            cancel.Enabled = operation?.IsCancellationRequested == false;

            UpdateSearchButtons();
            UpdatePreviewControls(idle);
            UpdateResultControls(idle);
        }

        private void UpdatePreviewControls(bool idle)
        {
            fullLine.Enabled = idle && currentPage?.Lines.Count > 0;
            if (fragment != null)
            {
                fullLine.Text = "Wróć do stron";
                UpdateFragmentButtons(previousPage, nextPage, fragment, idle);
                return;
            }

            fullLine.Text = "Pełny wiersz";
            previousPage.Text = "Poprzednia strona";
            nextPage.Text = "Następna strona";
            previousPage.Enabled = idle && currentPage?.FirstLine > 1;
            nextPage.Enabled = idle && currentPage?.HasNext == true;
        }

        private void UpdateResultControls(bool idle)
        {
            showResultLine.Enabled = idle && searchPage != null && SelectedResult >= 0;
            exportResults.Enabled = idle && searchPage?.Hits.Count > 0;
            if (resultLineFragment != null)
            {
                showResultLine.Text = "Wróć do wyników";
                UpdateFragmentButtons(previousResult, nextResult, resultLineFragment, idle);
                return;
            }

            showResultLine.Text = "Treść wiersza";
            previousResult.Text = "Poprzedni wynik";
            nextResult.Text = "Następny wynik";
            previousResult.Enabled = idle && CanMoveResult(-1);
            nextResult.Enabled = idle && CanMoveResult(1);
        }

        private static void UpdateFragmentButtons(Button previous, Button next, LineFragment part, bool idle)
        {
            previous.Text = "Poprzedni fragment";
            next.Text = "Następny fragment";
            previous.Enabled = idle && part.Position.Previous != null;
            next.Enabled = idle && part.Next != null;
        }
    }
}
