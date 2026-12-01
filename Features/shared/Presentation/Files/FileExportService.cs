using AppFinalAv4A.Core.Network;
using AppFinalAv4A.Features.Shared.Presentation.Screens;
using CommunityToolkit.Maui.Storage;

namespace AppFinalAv4A.Features.Shared.Presentation.Files;

public sealed class FileExportService : IFileExportService
{
    // Subcarpeta propia de la caché: se limpia sola sin tocar otros archivos de la app.
    const string FolderName = "exports";

    public Task PreviewAsync(DownloadedFile file)
        => MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync(
            nameof(PdfPreviewScreen),
            new Dictionary<string, object> { [PdfPreviewScreen.FileParameter] = file }));

    public async Task<bool> SaveAsync(DownloadedFile file)
    {
        using var stream = new MemoryStream(file.Content);
        var result = await FileSaver.Default.SaveAsync(file.FileName, stream, CancellationToken.None);

        // Cerrar el selector sin elegir carpeta no es un error.
        return result.IsSuccessful;
    }

    public async Task ShareAsync(DownloadedFile file)
    {
        var folder = Path.Combine(FileSystem.CacheDirectory, FolderName);
        Directory.CreateDirectory(folder);
        DeleteOldFiles(folder);

        var path = Path.Combine(folder, file.FileName);
        await File.WriteAllBytesAsync(path, file.Content);

        // Share debe abrirse desde el hilo principal.
        await MainThread.InvokeOnMainThreadAsync(() => Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = file.FileName,
            File = new ShareFile(path, file.ContentType)
        }));
    }

    /// <summary>Borra exportaciones de más de un día para que la caché no crezca.</summary>
    static void DeleteOldFiles(string folder)
    {
        try
        {
            foreach (var old in Directory.EnumerateFiles(folder)
                         .Where(f => File.GetLastWriteTimeUtc(f) < DateTime.UtcNow.AddDays(-1)))
                File.Delete(old);
        }
        catch (IOException)
        {
            // Un archivo en uso no debe impedir la exportación actual.
        }
    }
}
