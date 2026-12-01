using AppFinalAv4A.Core.Localization;
using AppFinalAv4A.Features.Shared.Presentation.Dialogs.Interfaces;

namespace AppFinalAv4A.Features.Shared.Presentation.Scanner;

public sealed class BarcodeScannerService : IBarcodeScannerService
{
    readonly IAppDialogService _dialogs;
    readonly ILocalizationService _loc;

    public BarcodeScannerService(IAppDialogService dialogs, ILocalizationService loc)
    {
        _dialogs = dialogs;
        _loc = loc;
    }

    public async Task<string?> ScanAsync()
    {
        // Windows o equipos sin cámara.
        if (!ZXing.Net.Maui.BarcodeScanning.IsSupported)
        {
            await _dialogs.ShowErrorAsync(_loc.GetString("This device can't scan barcodes."));
            return null;
        }

        // Permiso de cámara en tiempo de ejecución (Android 6+ / iOS).
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.Camera>();

        if (status != PermissionStatus.Granted)
        {
            await _dialogs.ShowErrorAsync(
                _loc.GetString("Allow camera access in your phone settings to scan barcodes."),
                _loc.GetString("Camera permission"));
            return null;
        }

        // La pantalla completa el TaskCompletionSource al leer un código o al cerrarse.
        var result = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);

        var screen = new BarcodeScannerScreen(result);
        await MainThread.InvokeOnMainThreadAsync(() => Shell.Current.Navigation.PushModalAsync(screen));

        var code = await result.Task;

        // Quien llama suele navegar a otra pantalla con el código. Si lo hace mientras el modal aún
        // se cierra, Shell restaura la navegación anterior y descarta la pantalla nueva (volvía a Home).
        await Task.WhenAny(screen.Closed, Task.Delay(TimeSpan.FromSeconds(3)));
        return code;
    }
}
