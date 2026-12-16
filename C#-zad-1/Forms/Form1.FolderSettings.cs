using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace C__zad_1
{
    public partial class Form1
    {
        private readonly string folderSettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Przegladarka-logow", "foldery.txt");

        private async Task RestoreFolders()
        {
            string[] paths;
            try
            {
                paths = File.ReadAllLines(folderSettingsPath)
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
            catch (FileNotFoundException)
            {
                return;
            }
            catch (DirectoryNotFoundException)
            {
                return;
            }
            catch (Exception ex) when (LogCatalog.IsFileError(ex))
            {
                AddErrors(new[] { "Odczyt zapisanej listy folderów: " + ex.Message });
                status.Text = "Nie udało się przywrócić listy folderów.";
                return;
            }

            if (paths.Length > 0)
            {
                folders.Items.AddRange(paths);
                folders.SelectedIndex = 0;
                await RefreshFiles(paths, 0);
            }
        }

        private void SaveFolders(string[] paths)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(folderSettingsPath));
                FileStorage.Save(folderSettingsPath, true, temporary => File.WriteAllLines(temporary, paths));
            }
            catch (Exception ex) when (LogCatalog.IsFileError(ex))
            {
                AddErrors(new[] { "Zapis listy folderów: " + ex.Message });
                status.Text = "Nie udało się zapisać listy folderów.";
            }
        }
    }
}
