// <copyright file="ArubaSimulatedInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>An invoice the simulator makes appear among the received ones.</summary>
/// <param name="Filename">The name of the invoice file.</param>
/// <param name="SdiId">The identifier of the invoice at the SDI.</param>
/// <param name="Xml">The XML of the invoice.</param>
/// <param name="Sender">The sender.</param>
/// <param name="Receiver">The receiver.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="TotalDocument">The total of the invoice.</param>
public sealed record ArubaSimulatedInvoice(
    string Filename,
    string SdiId,
    ReadOnlyMemory<byte> Xml,
    ArubaPartyDto Sender,
    ArubaPartyDto Receiver,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    decimal TotalDocument);
