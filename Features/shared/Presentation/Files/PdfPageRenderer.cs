namespace AppFinalAv4A.Features.Shared.Presentation.Files;

/// <summary>
/// Android: android.graphics.pdf.PdfRenderer. Windows: Windows.Data.Pdf.
/// Sin dependencias de terceros; en otras plataformas la vista previa no está disponible.
/// </summary>
public sealed class PdfPageRenderer : IPdfPageRenderer
{
#if ANDROID || WINDOWS
    public bool IsSupported => true;
#else
    public bool IsSupported => false;
#endif

#if ANDROID
    public Task<int> RenderAsync(byte[] pdf, int width, int maxPages, Action<byte[]> onPage, CancellationToken ct = default)
        => Task.Run(() =>
        {
            // PdfRenderer necesita un archivo (descriptor con búsqueda), no un arreglo en memoria.
            var temp = Path.Combine(FileSystem.CacheDirectory, "preview.pdf");
            File.WriteAllBytes(temp, pdf);

            using var descriptor = Android.OS.ParcelFileDescriptor.Open(
                new Java.IO.File(temp), Android.OS.ParcelFileMode.ReadOnly)!;
            using var renderer = new Android.Graphics.Pdf.PdfRenderer(descriptor);

            var total = renderer.PageCount;
            for (var i = 0; i < Math.Min(total, maxPages); i++)
            {
                ct.ThrowIfCancellationRequested();

                using var page = renderer.OpenPage(i)!;
                var height = (int)Math.Round(width * (double)page.Height / page.Width);
                using var bitmap = Android.Graphics.Bitmap.CreateBitmap(width, height, Android.Graphics.Bitmap.Config.Argb8888!)!;
                bitmap.EraseColor(Android.Graphics.Color.White);   // el PDF no pinta el fondo
                page.Render(bitmap, null, null, Android.Graphics.Pdf.PdfRenderMode.ForDisplay);

                using var output = new MemoryStream();
                bitmap.Compress(Android.Graphics.Bitmap.CompressFormat.Jpeg!, 85, output);
                onPage(output.ToArray());
            }

            return total;
        }, ct);
#elif WINDOWS
    public async Task<int> RenderAsync(byte[] pdf, int width, int maxPages, Action<byte[]> onPage, CancellationToken ct = default)
    {
        using var input = new global::Windows.Storage.Streams.InMemoryRandomAccessStream();
        await input.WriteAsync(System.Runtime.InteropServices.WindowsRuntime.WindowsRuntimeBufferExtensions.AsBuffer(pdf));
        input.Seek(0);

        var document = await global::Windows.Data.Pdf.PdfDocument.LoadFromStreamAsync(input);
        var total = (int)document.PageCount;

        for (var i = 0; i < Math.Min(total, maxPages); i++)
        {
            ct.ThrowIfCancellationRequested();

            using var page = document.GetPage((uint)i);
            using var output = new global::Windows.Storage.Streams.InMemoryRandomAccessStream();
            await page.RenderToStreamAsync(output, new global::Windows.Data.Pdf.PdfPageRenderOptions
            {
                DestinationWidth = (uint)width
            });

            output.Seek(0);
            using var memory = new MemoryStream();
            await output.AsStreamForRead().CopyToAsync(memory, ct);
            onPage(memory.ToArray());
        }

        return total;
    }
#else
    public Task<int> RenderAsync(byte[] pdf, int width, int maxPages, Action<byte[]> onPage, CancellationToken ct = default)
        => throw new PlatformNotSupportedException("La vista previa de PDF no está disponible en esta plataforma.");
#endif
}
