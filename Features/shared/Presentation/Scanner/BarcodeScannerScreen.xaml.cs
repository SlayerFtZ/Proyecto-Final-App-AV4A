using AppFinalAv4A.Core.Ui;
using ZXing.Net.Maui;

namespace AppFinalAv4A.Features.Shared.Presentation.Scanner;

/// <summary>
/// Pantalla modal de la cámara. Devuelve el primer código leído por el TaskCompletionSource
/// que le pasa BarcodeScannerService (o null si se cierra sin leer).
/// </summary>
public partial class BarcodeScannerScreen : ContentPage
{
    readonly TaskCompletionSource<string?> _result;

    // ZXing reporta lecturas en un hilo de fondo y puede reportar varias seguidas:
    // solo la primera cuenta (0 = esperando, 1 = ya se leyó / se cerró).
    int _finished;

    // Se completa cuando el modal terminó de cerrarse (no solo cuando empezó a cerrarse).
    readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    bool _closing;

    public BarcodeScannerScreen(TaskCompletionSource<string?> result)
    {
        InitializeComponent();
        _result = result;

        CameraView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormats.OneDimensional,   // EAN-13, EAN-8, UPC, Code128...
            AutoRotate = true,
            Multiple = false,
            TryHarder = true
        };
    }

    /// <summary>Termina cuando la pantalla ya salió de la pila de navegación.</summary>
    public Task Closed => _closed.Task;

    void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        var value = e.Results?.FirstOrDefault(r => !string.IsNullOrWhiteSpace(r.Value))?.Value?.Trim();
        if (value is null)
            return;

        if (Interlocked.Exchange(ref _finished, 1) == 1)
            return;

        // La UI y la navegación solo desde el hilo principal.
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try { HapticFeedback.Default.Perform(HapticFeedbackType.Click); } catch { /* sin vibración */ }
            _result.TrySetResult(value);
            await CloseAsync();
        });
    }

    async void OnCloseTapped(object? sender, TappedEventArgs e)
    {
        if (Interlocked.Exchange(ref _finished, 1) == 1)
            return;

        _result.TrySetResult(null);
        await CloseAsync();
    }

    void OnTorchTapped(object? sender, TappedEventArgs e)
    {
        CameraView.IsTorchOn = !CameraView.IsTorchOn;
        TorchIcon.Text = CameraView.IsTorchOn ? Icons.TorchOn : Icons.TorchOff;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // Botón "atrás" del sistema: se cierra sin resultado.
        _result.TrySetResult(null);

        // Cierre por el botón atrás del sistema: CloseAsync no corre, se da un margen a la animación.
        if (!_closing)
            _ = Task.Delay(400).ContinueWith(_ => _closed.TrySetResult());

        CameraView.IsTorchOn = false;
        CameraView.Handler?.DisconnectHandler();   // libera la cámara
    }

    async Task CloseAsync()
    {
        _closing = true;
        try
        {
            if (Navigation.ModalStack.Contains(this))
                await Navigation.PopModalAsync();   // termina al acabar la animación
        }
        finally
        {
            _closed.TrySetResult();
        }
    }
}
