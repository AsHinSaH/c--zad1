using System.Threading.Tasks;

namespace C__zad_1
{
    public partial class Form1
    {
        private LineFragment resultLineFragment;

        private Task ToggleResultLine()
        {
            if (resultLineFragment == null)
            {
                return LoadResultLine(new FragmentPosition());
            }

            ShowResultList();
            status.Text = "Wybierz wynik, aby otworzyć plik.";
            UpdateControls();
            return Task.CompletedTask;
        }

        private Task NavigateResults(int direction)
        {
            if (resultLineFragment == null)
            {
                return MoveResult(direction);
            }

            return LoadResultLine(direction < 0 ? resultLineFragment.Position.Previous : resultLineFragment.Next);
        }

        private Task LoadResultLine(FragmentPosition position)
        {
            if (position == null || searchPage == null || SelectedResult < 0 || SelectedResult >= searchPage.Hits.Count)
            {
                return Task.CompletedTask;
            }

            SearchHit hit = searchPage.Hits[SelectedResult];
            return Run("Odczyt treści wyniku…",
                token => LogReader.LoadResultFragment(hit, position, searchPage.Query.Comparison, token), value =>
                {
                    if (value == null)
                    {
                        InvalidateResults();
                        return;
                    }
                    resultLineFragment = value;
                    results.Visible = false;
                    resultLineText.Text = value.Text;
                    resultLineText.SelectionStart = 0;
                    resultLineText.ScrollToCaret();
                    resultLineText.Visible = true;
                    resultInfo.Text = value.Describe(hit.Line);
                    status.Text = "Treść wiersza wyniku";
                });
        }

        private void ShowResultList()
        {
            resultLineFragment = null;
            resultLineText.Visible = false;
            resultLineText.Clear();
            results.Visible = true;
            resultInfo.Text = searchPage == null
                ? string.Empty
                : searchPage.Hits.Count == 0 ? "Brak wyników"
                : $"Strona {resultHistory.Count:N0}   |   Wyniki na stronie: {searchPage.Hits.Count:N0}";
        }
    }
}
