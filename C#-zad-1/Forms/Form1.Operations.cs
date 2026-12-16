using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace C__zad_1
{
    public partial class Form1
    {
        private readonly HashSet<string> errors = new HashSet<string>();
        private List<string> scanErrors = new List<string>();
        private string previewError;
        private string operationError;
        private CancellationTokenSource operation;

        private IEnumerable<string> CurrentErrors => errors.Union(scanErrors)
            .Union(new[] { previewError, operationError }.Where(message => message != null));

        private void UpdateErrorLink()
        {
            details.Visible = errors.Count > 0 || scanErrors.Count > 0 || previewError != null || operationError != null;
        }

        private void ShowOperationMessage(string message, string error = null)
        {
            if (IsDisposed)
            {
                return;
            }
            if (error != null)
            {
                operationError = error;
                UpdateErrorLink();
            }
            status.Text = message;
        }

        private async Task<bool> Run<T>(string message, Func<CancellationToken, T> work, Action<T> completed,
            string failureMessage = "Nie udało się odczytać danych.")
        {
            if (operation != null)
            {
                return false;
            }
            fileListRefreshOperation?.Cancel();
            previewRefreshOperation?.Cancel();
            using (var source = new CancellationTokenSource())
            {
                operation = source;
                status.Text = message;
                UpdateControls();
                try
                {
                    T value = await Task.Run(() => source.IsCancellationRequested ? default(T) : work(source.Token));
                    if (IsDisposed || source.IsCancellationRequested)
                    {
                        ShowOperationMessage("Operacja anulowana.");
                        return false;
                    }
                    operationError = null;
                    UpdateErrorLink();
                    completed(value);
                    return true;
                }
                catch (OperationCanceledException) when (source.IsCancellationRequested)
                {
                    ShowOperationMessage("Operacja anulowana.");
                }
                catch (RegexMatchTimeoutException)
                {
                    ShowOperationMessage("Przekroczono limit czasu dopasowania. Uprość wyrażenie regularne.");
                }
                catch (Exception ex) when (LogCatalog.IsFileError(ex))
                {
                    ShowOperationMessage(failureMessage, ex.Message);
                }
                finally
                {
                    operation = null;
                    if (!IsDisposed)
                    {
                        UpdateControls();
                    }
                }
            }
            return false;
        }

        private void CancelOperation()
        {
            operation?.Cancel();
            status.Text = "Anulowanie…";
            UpdateControls();
        }

        private void AddErrors(IEnumerable<string> messages)
        {
            errors.UnionWith(messages);
            UpdateErrorLink();
        }
    }
}
