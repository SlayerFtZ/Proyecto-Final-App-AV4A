using AppFinalAv4A.Features.scanner.Domain.Entities;
using SkiaSharp;

namespace AppFinalAv4A.Features.scanner.Presentation.Services;

public sealed class PhotoService : IPhotoService
{
    // El backend rechaza imágenes de más de 5 MB; una foto de teléfono suele pasar de eso.
    const int MaxSide = 1280;
    const int JpegQuality = 80;

    public async Task<PhotoFile?> TakePhotoAsync()
    {
        // MediaPicker debe llamarse desde el hilo principal.
        var file = await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (MediaPicker.Default.IsCaptureSupported)
                return await MediaPicker.Default.CapturePhotoAsync();

            // Sin cámara (p. ej. Windows): se elige una foto del equipo.
            var picked = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 });
            return picked?.FirstOrDefault();
        });

        if (file is null)
            return null;

        using var source = new MemoryStream();
        await using (var stream = await file.OpenReadAsync())
            await stream.CopyToAsync(source);

        var bytes = await Task.Run(() => Compress(source.ToArray()));
        return new PhotoFile(bytes, "foto.jpg", "image/jpeg");
    }

    static byte[] Compress(byte[] original)
    {
        using var data = SKData.CreateCopy(original);
        using var codec = SKCodec.Create(data)
                          ?? throw new InvalidDataException("El archivo no es una imagen válida.");
        using var decoded = SKBitmap.Decode(codec)
                            ?? throw new InvalidDataException("No se pudo leer la imagen.");

        // SKBitmap.Decode ignora la orientación EXIF: se aplica a mano.
        using var oriented = Orient(decoded, codec.EncodedOrigin);

        var scale = Math.Min(1f, MaxSide / (float)Math.Max(oriented.Width, oriented.Height));
        var width = Math.Max(1, (int)Math.Round(oriented.Width * scale));
        var height = Math.Max(1, (int)Math.Round(oriented.Height * scale));

        using var resized = scale < 1f
            ? oriented.Resize(new SKImageInfo(width, height), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear))
            : oriented.Copy();

        using var image = SKImage.FromBitmap(resized);
        using var encoded = image.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
        return encoded.ToArray();
    }

    /// <summary>Rota la imagen según EXIF (fondo blanco, para que PNG con transparencia no quede negro).</summary>
    static SKBitmap Orient(SKBitmap source, SKEncodedOrigin origin)
    {
        var degrees = origin switch
        {
            SKEncodedOrigin.RightTop => 90,
            SKEncodedOrigin.BottomRight => 180,
            SKEncodedOrigin.LeftBottom => 270,
            _ => 0
        };
        var swap = degrees is 90 or 270;
        var target = new SKBitmap(swap ? source.Height : source.Width, swap ? source.Width : source.Height);

        using var canvas = new SKCanvas(target);
        canvas.Clear(SKColors.White);
        switch (degrees)
        {
            case 90:
                canvas.Translate(source.Height, 0);
                canvas.RotateDegrees(90);
                break;
            case 180:
                canvas.Translate(source.Width, source.Height);
                canvas.RotateDegrees(180);
                break;
            case 270:
                canvas.Translate(0, source.Width);
                canvas.RotateDegrees(270);
                break;
        }
        canvas.DrawBitmap(source, 0, 0);
        return target;
    }
}
