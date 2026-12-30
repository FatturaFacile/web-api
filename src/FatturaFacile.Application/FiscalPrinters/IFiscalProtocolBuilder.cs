// <copyright file="IFiscalProtocolBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Writes and reads the dialect of one driver.</summary>
public interface IFiscalProtocolBuilder
{
    /// <summary>Gets the driver.</summary>
    public string Protocol { get; }

    /// <summary>Gets a value indicating whether the device answers a Z closure with its own totals.</summary>
    public bool ReportsZClosure { get; }

    /// <summary>Writes a document.</summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="device">The device.</param>
    /// <returns>The payload.</returns>
    public string BuildReceipt(PreparedReceipt receipt, FiscalPrinterDevice device);

    /// <summary>Writes a Z closure request.</summary>
    /// <param name="device">The device.</param>
    /// <param name="date">The closed day.</param>
    /// <returns>The payload.</returns>
    public string BuildZClosure(FiscalPrinterDevice device, DateOnly date);

    /// <summary>Reads the Z report of the device.</summary>
    /// <param name="raw">The answer.</param>
    /// <returns>The totals.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The device refused the closure or reports none.</exception>
    public ZReportTotals ParseZReport(string raw);

    /// <summary>Writes a status request.</summary>
    /// <returns>The payload.</returns>
    public string BuildStatusRequest();

    /// <summary>Reads the answer to a document.</summary>
    /// <param name="raw">The answer.</param>
    /// <returns>The result.</returns>
    public DeviceReceiptResult ParseReceiptResponse(string raw);

    /// <summary>Reads the answer to a status request.</summary>
    /// <param name="raw">The answer.</param>
    /// <returns>The report.</returns>
    public DeviceStatusReport ParseStatus(string raw);

    /// <summary>Writes the answer of a healthy device to a document.</summary>
    /// <param name="zClosureNumber">The open closure.</param>
    /// <param name="progressiveNumber">The next number.</param>
    /// <returns>The answer.</returns>
    public string SimulateReceiptResponse(int zClosureNumber, int progressiveNumber);

    /// <summary>Writes the answer of a device to a status request.</summary>
    /// <param name="status">The state.</param>
    /// <returns>The answer.</returns>
    public string SimulateStatusResponse(DeviceStatusReport status);
}
