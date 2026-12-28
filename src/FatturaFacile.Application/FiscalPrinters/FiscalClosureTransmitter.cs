// <copyright file="FiscalClosureTransmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Hands a closure to the Agenzia delle Entrate. A Swiss closure has no tax channel; a hardware RT without AdE cloud credentials transmits on
/// its own; with the simulated transport nothing is sent. Only the closure is changed: the caller saves.
/// </summary>
/// <param name="gateway">The device gateway.</param>
public sealed class FiscalClosureTransmitter(FiscalDeviceGateway gateway)
{
    private const string BaseUrlSetting = "ade_base_url";
    private const int MaxReason = 500;

    /// <summary>Whether the device has a channel to send a closure again.</summary>
    /// <param name="device">The device.</param>
    /// <returns><see langword="true"/> when it can.</returns>
    public bool CanSend(FiscalPrinterDevice device) =>
        string.Equals(gateway.Mode(device), FiscalDeviceGateway.Simulated, StringComparison.Ordinal) || gateway.Settings(device).ContainsKey(BaseUrlSetting);

    /// <summary>Sends the closure and records the answer.</summary>
    /// <param name="closure">The closure.</param>
    /// <param name="device">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task TransmitAsync(DailyCorrispettiviClosure closure, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(closure);
        ArgumentNullException.ThrowIfNull(device);
        if (!string.Equals(device.CountryCode, "IT", StringComparison.Ordinal))
        {
            Mark(closure, FiscalTransmissionStatuses.Accepted, closure.AdeTransmissionId, reason: null);
            return Task.CompletedTask;
        }

        if (string.Equals(gateway.Mode(device), FiscalDeviceGateway.Simulated, StringComparison.Ordinal))
        {
            var id = closure.AdeTransmissionId ?? string.Create(CultureInfo.InvariantCulture, $"SIM-Z-{closure.ZReportNumber}");
            Mark(closure, FiscalTransmissionStatuses.Transmitted, id, reason: null);
            return Task.CompletedTask;
        }

        if (!gateway.Settings(device).ContainsKey(BaseUrlSetting))
        {
            Mark(closure, FiscalTransmissionStatuses.Transmitted, closure.AdeTransmissionId, reason: null);
            return Task.CompletedTask;
        }

        return SendAsync(closure, device, cancellationToken);
    }

    private static void Mark(DailyCorrispettiviClosure closure, string status, string? transmissionId, string? reason)
    {
        closure.TransmissionStatus = status;
        closure.AdeTransmissionId = transmissionId is { Length: > 100 } ? transmissionId[..100] : transmissionId;
        closure.RejectionReason = reason is { Length: > MaxReason } ? reason[..MaxReason] : reason;
    }

    private static string? Text(JsonElement root, string name) =>
        root.ValueKind == JsonValueKind.Object && root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static void Apply(DailyCorrispettiviClosure closure, JsonElement answer)
    {
        var status = Text(answer, "stato")?.ToUpperInvariant() switch
        {
            "ACCEPTED" or "ACCETTATO" => FiscalTransmissionStatuses.Accepted,
            "REJECTED" or "SCARTATO" => FiscalTransmissionStatuses.Rejected,
            _ => string.Equals(Text(answer, "esito"), "OK", StringComparison.Ordinal) ? FiscalTransmissionStatuses.Transmitted : FiscalTransmissionStatuses.Rejected,
        };
        var reason = string.Equals(status, FiscalTransmissionStatuses.Rejected, StringComparison.Ordinal)
            ? Text(answer, "motivo") ?? Text(answer, "messaggio") ?? "rejected"
            : null;
        Mark(closure, status, Text(answer, "id_trasmissione") ?? closure.AdeTransmissionId, reason);
    }

    private async Task SendAsync(DailyCorrispettiviClosure closure, FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var payload = FiscalJson.Write(new
        {
            Formato = "COR10",
            device.MatricolaRt,
            NumeroChiusura = closure.ZReportNumber,
            Xml = closure.RawZXmlPayload,
        });
        try
        {
            var raw = await gateway.ExchangeAsync(device, "transmit", payload, cancellationToken).ConfigureAwait(false);
            using var document = JsonDocument.Parse(raw);
            Apply(closure, document.RootElement);
        }
        catch (FiscalDeviceUnreachableException exception)
        {
            Mark(closure, FiscalTransmissionStatuses.Pending, closure.AdeTransmissionId, exception.Message);
        }
        catch (JsonException)
        {
            Mark(closure, FiscalTransmissionStatuses.Pending, closure.AdeTransmissionId, "The answer of the service cannot be read.");
        }
    }
}
