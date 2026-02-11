using System.IO;
using System.Text.Json;

namespace DriveIndexer
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var appSettings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText("appsettings.json"));

            if(appSettings == null)
            {
                Logger.Log("Failed to load AppSettings");
                Logger.SaveFile(new AppSettings());

                return;
            }

            var indexedDrive = _indexDrive(appSettings);

            _saveResult(indexedDrive, appSettings);
            _cleanResultsDir(appSettings);

            Logger.SaveFile(appSettings);
        }

        private static IndexedDirectory _indexDrive(AppSettings appSettings)
        {
            var driveName = Path.GetPathRoot(appSettings.DriveToIndex);
            var driveDir = new IndexedDirectory(driveName!, appSettings.DriveToIndex);

            _indexDirectory(driveDir);

            return driveDir;
        }

        private static void _saveResult(IndexedDirectory indexedDirectory, AppSettings appSettings)
        {
            var outputPath = Path.Combine(appSettings.ResultsDir, $"index_{DateTime.Now:yyyy-MM-dd_HHmmss}.json");

            Directory.CreateDirectory(appSettings.ResultsDir);

            var json = JsonSerializer.Serialize(indexedDirectory);

            File.WriteAllText(outputPath, json);
        }

        private static void _cleanResultsDir(AppSettings appSettings)
        {
            var resultFiles = Directory.GetFiles(appSettings.ResultsDir)
                .Select(path => new FileInfo(path))
                .OrderByDescending(fileInfo => fileInfo.CreationTime)
                .ToList();

            var filesToDelete = resultFiles.Skip(appSettings.AmountOfResultsToKeep);

            foreach(var file in filesToDelete)
            {
                try
                {
                    file.Delete();

                    Logger.Log($"Deleted old result file: {file.FullName}");
                }
                catch(Exception ex)
                {
                    Logger.LogException($"Failed to delete file: {file.FullName}", ex);
                }
            }
        }

        private static void _indexDirectory(IndexedDirectory indexedDirectory)
        {
            Logger.Log($"Indexing directory: {indexedDirectory.Path}");

            try
            {
                var directories = Directory.GetDirectories(indexedDirectory.Path);

                foreach(var directory in directories)
                {
                    var name = Path.GetFileName(directory);
                    var indexedSubDirectory = new IndexedDirectory(name!, directory);

                    _indexDirectory(indexedSubDirectory);

                    indexedDirectory.SubDirectories.Add(indexedSubDirectory);
                }

                var files = Directory.GetFiles(indexedDirectory.Path);

                foreach(var file in files)
                {
                    var name = Path.GetFileNameWithoutExtension(file);
                    var extension = Path.GetExtension(file);

                    var indexedFile = new IndexedFile(name!, file, extension);

                    indexedDirectory.Files.Add(indexedFile);
                }
            }
            catch(UnauthorizedAccessException ex)
            {
                indexedDirectory.CanAccess = false;
                indexedDirectory.EncounteredException = ex;

                Logger.LogException($"No access to directory '{indexedDirectory.Path}'", ex);
            }
            catch(Exception ex)
            {
                indexedDirectory.EncounteredException = ex;

                Logger.LogException(ex);
            }
        }
    }
}