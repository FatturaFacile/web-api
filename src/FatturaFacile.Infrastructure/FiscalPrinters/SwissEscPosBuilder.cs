// <copyright file="SwissEscPosBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>Swiss ESC/POS receipt printers; the payload is base64.</summary>
public sealed class SwissEscPosBuilder : IFiscalProtocolBuilder
{
    private const int Columns = 42;
    private const string Init = "\u001b@";
    private const string Left = "\u001ba\u0000";
    private const string Center = "\u001ba\u0001";
    private const string BoldOn = "\u001bE\u0001";
    private const string BoldOff = "\u001bE\u0000";
    private const string Cut = "\u001dVB\u0000";

    /// <inheritdoc/>
    public string Protocol => FiscalDriverProtocols.SwissEscPos;

    /// <inheritdoc/>
    public bool ReportsZClosure => false;

    /// <inheritdoc/>
    public string BuildReceipt(PreparedReceipt receipt, FiscalPrinterDevice device)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(device);
        var title = receipt.Draft.DocumentType switch
        {
            FiscalDocumentTypes.VoidReceipt => "STORNO",
            FiscalDocumentTypes.ReturnReceipt => "RETOUR",
            _ => "KASSENBON",
        };
        var rule = new string('-', Columns);
        var text = new StringBuilder()
            .Append(Init).Append(Center).Append(BoldOn).Append(Ascii(device.Name)).Append('\n').Append(BoldOff).Append(title).Append('\n')
            .Append(Ascii(receipt.UidMwst)).Append('\n').Append(Left).Append(rule).Append('\n');
        if (receipt.OriginalReferenceText is { } reference)
        {
            _ = text.Append(Ascii(reference)).Append('\n');
        }

        foreach (var line in receipt.Draft.Lines)
        {
            var name = line.Description.Length <= 24 ? line.Description : line.Description[..24];
            var left = string.Create(CultureInfo.InvariantCulture, $"{Ascii(name)} {line.Quantity:0.####} x {line.UnitPrice:0.00}");
            _ = text.Append(Row(left, Money(line.Gross()))).Append('\n');
        }

        _ = text.Append(rule).Append('\n');
        foreach (var vat in receipt.VatBreakdown)
        {
            _ = text.Append(Row(string.Create(CultureInfo.InvariantCulture, $"MWST {vat.Rate:0.00}% / NETTO {vat.Net:0.00}"), Money(vat.Vat))).Append('\n');
        }

        _ = text.Append(BoldOn).Append(Row("TOTAL CHF", Money(receipt.TotalAmount))).Append('\n').Append(BoldOff);
        if (receipt.CashRoundingDelta != 0m)
        {
            _ = text.Append(Row("RUNDUNG 0.05", Money(receipt.CashRoundingDelta))).Append('\n');
        }

        if (receipt.CashAmount > 0m)
        {
            _ = text.Append(Row("BAR", Money(receipt.CashAmount))).Append('\n');
        }

        if (receipt.ElectronicAmount > 0m)
        {
            _ = text.Append(Row("KARTE / TWINT", Money(receipt.ElectronicAmount))).Append('\n');
        }

        return Encode(text.Append("\n\n").Append(Cut).ToString());
    }

    /// <inheritdoc/>
    public string BuildZClosure(FiscalPrinterDevice device, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(device);
        var day = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return Encode($"{Init}{Center}{BoldOn}TAGESABSCHLUSS {day}\n{BoldOff}{Ascii(device.Name)}\n\n\n{Cut}");
    }

    /// <inheritdoc/>
    public ZReportTotals ParseZReport(string raw) =>
        throw FiscalRule.Broken("fiscal_device_id", "z_closure_not_reported", "This device does not report a Z closure.");

    /// <inheritdoc/>
    public string BuildStatusRequest() => Encode("\u0010\u0004\u0001") /* DLE EOT 1: real-time printer status. */;

    /// <inheritdoc/>
    public DeviceReceiptResult ParseReceiptResponse(string raw)
    {
        var answer = (raw ?? string.Empty).Trim();
        if (answer.Length == 0)
        {
            // The printer is write-only: a delivered payload is a printed one.
            return new DeviceReceiptResult(Understood: true, Accepted: true);
        }

        var parts = answer.Split(';');
        return parts[0].ToUpperInvariant() switch
        {
            "OK" => new DeviceReceiptResult(Understood: true, Accepted: true, Number(parts, 1), Number(parts, 2)),
            "ERROR" => new DeviceReceiptResult(Understood: true, Accepted: false, Message: parts.Length > 1 ? parts[1] : answer),
            _ => new DeviceReceiptResult(Understood: false, Accepted: false),
        };
    }

    /// <inheritdoc/>
    public DeviceStatusReport ParseStatus(string raw)
    {
        var parts = (raw ?? string.Empty).Trim().Split(';');
        if (!string.Equals(parts[0], "STATUS", StringComparison.Ordinal) || parts.Length < 2)
        {
            // A write-only printer answers nothing; having accepted the request it is reachable.
            return new DeviceStatusReport(parts[0].Length == 0 ? FiscalDeviceStatuses.Online : FiscalDeviceStatuses.Error, FirmwareVersion: null, 0, PaperOk: true, ZClosureRequired: false);
        }

        return new DeviceStatusReport(
            FiscalDeviceStatuses.All.Contains(parts[1], StringComparer.Ordinal) ? parts[1] : FiscalDeviceStatuses.Error,
            parts.Length > 4 && parts[4].Length > 0 ? parts[4] : null,
            Number(parts, 3) ?? 0,
            parts.Length <= 2 || !string.Equals(parts[2], "out", StringComparison.Ordinal),
            parts.Length > 5 && string.Equals(parts[5], "1", StringComparison.Ordinal));
    }

    /// <inheritdoc/>
    public string SimulateReceiptResponse(int zClosureNumber, int progressiveNumber) =>
        string.Create(CultureInfo.InvariantCulture, $"OK;{progressiveNumber};{zClosureNumber}");

    /// <inheritdoc/>
    public string SimulateStatusResponse(DeviceStatusReport status)
    {
        ArgumentNullException.ThrowIfNull(status);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"STATUS;{status.Status};{(status.PaperOk ? "ok" : "out")};{status.FiscalMemoryUsedPercent};{status.FirmwareVersion};{(status.ZClosureRequired ? 1 : 0)}");
    }

    private static int? Number(string[] parts, int index) =>
        parts.Length > index && int.TryParse(parts[index], NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Encode(string text) => Convert.ToBase64String(Encoding.Latin1.GetBytes(text));

    private static string Row(string left, string right) => left + new string(' ', Math.Max(1, Columns - left.Length - right.Length)) + right;

    /// <summary>Transliterates to ASCII, dropping control characters so that no text can inject printer commands.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The safe text.</returns>
    private static string Ascii(string? text)
    {
        var expanded = (text ?? string.Empty)
            .Replace("ä", "ae", StringComparison.Ordinal).Replace("ö", "oe", StringComparison.Ordinal).Replace("ü", "ue", StringComparison.Ordinal)
            .Replace("Ä", "Ae", StringComparison.Ordinal).Replace("Ö", "Oe", StringComparison.Ordinal).Replace("Ü", "Ue", StringComparison.Ordinal)
            .Replace("ß", "ss", StringComparison.Ordinal)
            .Normalize(NormalizationForm.FormD);
        return string.Concat(expanded
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && !char.IsControl(c))
            .Select(c => c < 127 ? c : '?'));
    }
}
