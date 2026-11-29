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

        await MainThread.InvokeOnMainThreadAsync(
            () => Shell.Current.Navigation.PushModalAsync(new BarcodeScannerScreen(result)));

        return await result.Task;
    }
}
