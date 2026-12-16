using Microsoft.Extensions.Logging;

namespace ElectronicsStore.Reports;

internal static class ReportOutput
{
    public static void Save(string path, ILogger logger, Action<Stream> write)
    {
        string? temporaryPath = null;
        try
        {
            var destination = Path.GetFullPath(path);
            var temporary = Path.Combine(Path.GetDirectoryName(destination)!, $"{Guid.NewGuid():N}.report.tmp");
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.ReadWrite))
            {
                temporaryPath = temporary;
                write(stream);
            }

            File.Move(temporary, destination, overwrite: true);
            temporaryPath = null;
            logger.LogInformation("Отчёт сохранён: {Path}", destination);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при формировании отчёта {Path}", path);
            throw;
        }
        finally
        {
            if (temporaryPath is not null)
            {
                try
                {
                    File.Delete(temporaryPath);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    logger.LogWarning(ex, "Не удалось удалить временный файл отчёта {Path}", temporaryPath);
                }
            }
        }
    }
}
