using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C__zad_1
{
    public partial class Form1
    {
        private async void ExportResults(object sender, EventArgs args)
        {
            SearchPage requestedPage = searchPage;
            using (var dialog = new SaveFileDialog
            {
                Title = "Eksportuj wyniki wyszukiwania",
                Filter = "Pliki tekstowe (*.txt)|*.txt",
                DefaultExt = "txt",
                FileName = "wyniki.txt"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                await ExportPage(requestedPage, dialog.FileName);
            }
        }

        private Task ExportPage(SearchPage requestedPage, string path)
        {
            if (requestedPage == null || requestedPage != searchPage)
            {
                status.Text = "Wyniki zmieniły się. Ponów wyszukiwanie przed eksportem.";
                return Task.CompletedTask;
            }

            bool overwrite = File.Exists(path);
            return Run("Eksportowanie wyników…",
                token => LogCatalog.ExportToText(path, overwrite, requestedPage.Files, requestedPage.Query, token),
                report =>
                {
                    AddErrors(report.Errors);
                    status.Text = report.Errors.Count == 0
                        ? $"Wyeksportowano trafienia: {report.Count:N0}."
                        : $"Wyeksportowano trafienia: {report.Count:N0}. Nie udało się odczytać części plików.";
                }, failureMessage: "Nie udało się zapisać wyników.");
        }
    }
}
