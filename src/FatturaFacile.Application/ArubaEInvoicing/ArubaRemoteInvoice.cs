// <copyright file="ArubaRemoteInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>An invoice as Aruba lists it.</summary>
/// <param name="Id">The identifier of the file at Aruba.</param>
/// <param name="Direction">The direction.</param>
/// <param name="Filename">The name of the invoice file.</param>
/// <param name="SdiId">The identifier of the invoice at the SDI.</param>
/// <param name="Status">The state.</param>
/// <param name="StatusCode">The numeric state code of Aruba.</param>
/// <param name="StatusDescription">The description of the state.</param>
/// <param name="DocType">The type of the document.</param>
/// <param name="InvoiceType">The type of the invoice.</param>
/// <param name="Sender">The sender.</param>
/// <param name="Receiver">The receiver.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="TotalDocument">The total of the invoice.</param>
/// <param name="IsSigned">Whether the file is signed.</param>
/// <param name="PddAvailable">Whether Aruba keeps the proof of preservation.</param>
/// <param name="CreatedAt">When Aruba created the file.</param>
/// <param name="UpdatedAt">When Aruba last changed the file.</param>
public sealed record ArubaRemoteInvoice(
    string Id,
    string Direction,
    string Filename,
    string? SdiId,
    string Status,
    int? StatusCode,
    string? StatusDescription,
    string? DocType,
    string? InvoiceType,
    ArubaPartyDto Sender,
    ArubaPartyDto Receiver,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    decimal? TotalDocument,
    [property: JsonPropertyName("signed")] bool IsSigned,
    bool PddAvailable,
    DateTime CreatedAt,
    DateTime UpdatedAt);
