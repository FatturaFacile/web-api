// <copyright file="XmlFiscalProtocolBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>The XML dialects of the Italian RT: requests differ, answers share a "response" with "success" and "addInfo".</summary>
public abstract class XmlFiscalProtocolBuilder : IFiscalProtocolBuilder
{
    private static readonly string[] ResponseNames = ["response", "Response", "CustomResponse", "RchResponse"];

    /// <inheritdoc/>
    public abstract string Protocol { get; }

    /// <inheritdoc/>
    public bool ReportsZClosure => true;

    /// <summary>Gets the name of the answer element.</summary>
    protected abstract string ResponseRoot { get; }

    /// <inheritdoc/>
    public abstract string BuildReceipt(PreparedReceipt receipt, FiscalPrinterDevice device);

    /// <inheritdoc/>
    public abstract string BuildStatusRequest();

    /// <inheritdoc/>
    public abstract string BuildZClosure(FiscalPrinterDevice device, DateOnly date);

    /// <inheritdoc/>
    public ZReportTotals ParseZReport(string raw)
    {
        var response = Load(raw);
        var info = response?.Element("addInfo");
        if (info is null || !string.Equals(response!.Attribute("success")?.Value, "true", StringComparison.OrdinalIgnoreCase) || Number(info, "zRepNumber") is not { } number)
        {
            throw Refused(info?.Element("message")?.Value ?? response?.Attribute("status")?.Value ?? "invalid_response");
        }

        var rows = info.Elements("vat").Select(row => new VatBreakdownRow(
            Amount(row.Attribute("rate")?.Value),
            string.IsNullOrEmpty(row.Attribute("nature")?.Value) ? null : row.Attribute("nature")!.Value,
            int.TryParse(row.Attribute("department")?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var department) ? department : null,
            Amount(row.Attribute("net")?.Value),
            Amount(row.Attribute("vat")?.Value),
            Amount(row.Attribute("gross")?.Value))).ToList();
        return new ZReportTotals(
            number,
            Number(info, "receipts") ?? 0,
            Number(info, "voids") ?? 0,
            Number(info, "returns") ?? 0,
            Amount(info.Element("cash")?.Value),
            Amount(info.Element("electronic")?.Value),
            Amount(info.Element("total")?.Value),
            rows);
    }

    /// <inheritdoc/>
    public DeviceReceiptResult ParseReceiptResponse(string raw)
    {
        var response = Load(raw);
        if (response?.Attribute("success") is not { } success)
        {
            return new DeviceReceiptResult(Understood: false, Accepted: false);
        }

        var info = response.Element("addInfo");
        return new DeviceReceiptResult(
            Understood: true,
            Accepted: string.Equals(success.Value, "true", StringComparison.OrdinalIgnoreCase),
            Number(info, "fiscalReceiptNumber"),
            Number(info, "zRepNumber"),
            info?.Element("message")?.Value ?? response.Attribute("status")?.Value);
    }

    /// <inheritdoc/>
    public DeviceStatusReport ParseStatus(string raw)
    {
        var response = Load(raw);
        if (!string.Equals(response?.Attribute("success")?.Value, "true", StringComparison.OrdinalIgnoreCase))
        {
            return new DeviceStatusReport(FiscalDeviceStatuses.Error, FirmwareVersion: null, 0, PaperOk: true, ZClosureRequired: false);
        }

        var info = response!.Element("addInfo");
        var state = info?.Element("deviceStatus")?.Value;
        var firmware = info?.Element("firmware")?.Value;
        return new DeviceStatusReport(
            state is not null && FiscalDeviceStatuses.All.Contains(state, StringComparer.Ordinal) ? state : FiscalDeviceStatuses.Error,
            string.IsNullOrEmpty(firmware) ? null : firmware,
            Number(info, "memoryUsed") ?? 0,
            !string.Equals(info?.Element("paper")?.Value, "out", StringComparison.Ordinal),
            string.Equals(info?.Element("zRequired")?.Value, "true", StringComparison.Ordinal));
    }

    /// <inheritdoc/>
    public string SimulateReceiptResponse(int zClosureNumber, int progressiveNumber) =>
        Answer(string.Create(CultureInfo.InvariantCulture, $"<fiscalReceiptNumber>{progressiveNumber}</fiscalReceiptNumber><zRepNumber>{zClosureNumber}</zRepNumber>"));

    /// <inheritdoc/>
    public string SimulateStatusResponse(DeviceStatusReport status)
    {
        ArgumentNullException.ThrowIfNull(status);
        return Answer(string.Create(
            CultureInfo.InvariantCulture,
            $"<deviceStatus>{status.Status}</deviceStatus><firmware>{Escape(status.FirmwareVersion)}</firmware><memoryUsed>{status.FiscalMemoryUsedPercent}</memoryUsed><paper>{(status.PaperOk ? "ok" : "out")}</paper><zRequired>{(status.ZClosureRequired ? "true" : "false")}</zRequired>"));
    }

    /// <summary>Escapes a value for XML.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The escaped text.</returns>
    protected static string Escape(string? value) => SecurityElement.Escape(value ?? string.Empty);

    /// <summary>Formats a day.</summary>
    /// <param name="date">The day.</param>
    /// <returns>The ISO date.</returns>
    protected static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Formats an amount with two decimals.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    protected static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>The description of a line with its quantity, as printed.</summary>
    /// <param name="line">The line.</param>
    /// <returns>At most 46 characters.</returns>
    protected static string LineText(ReceiptLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var text = Cut(line.Description, 38);
        return line.Quantity == 1m ? text : Cut(string.Create(CultureInfo.InvariantCulture, $"{text} x{line.Quantity:0.####}"), 46);
    }

    private static FieldRuleViolationException Refused(string message) =>
        FiscalRule.Broken("fiscal_device_id", "z_closure_refused", "The device refused the Z closure.", ("message", message));

    private static decimal Amount(string? value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) ? amount : 0m;

    private static string Cut(string value, int length) => value.Length <= length ? value : value[..length];

    private static int? Number(XElement? parent, string name) =>
        int.TryParse(parent?.Element(name)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static XElement? Load(string raw)
    {
        var clean = string.Concat((raw ?? string.Empty).Where(c => !char.IsControl(c) || c is '\t' or '\n' or '\r')).Trim();
        if (clean.Length == 0)
        {
            return null;
        }

        try
        {
            // DTD processing is prohibited by default, so no external entity is resolved.
            var root = XDocument.Parse(clean).Root;
            return root?.DescendantsAndSelf().FirstOrDefault(e => ResponseNames.Contains(e.Name.LocalName, StringComparer.Ordinal)) ?? root;
        }
        catch (XmlException)
        {
            return null;
        }
    }

    private string Answer(string info) =>
        $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><{ResponseRoot} success=\"true\" status=\"0\"><addInfo>{info}</addInfo></{ResponseRoot}>";
}
