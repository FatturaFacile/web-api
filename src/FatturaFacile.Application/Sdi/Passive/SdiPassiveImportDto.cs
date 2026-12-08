// <copyright file="SdiPassiveImportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Purchases.PassiveInvoices;

namespace FatturaFacile.Application.Sdi.Passive;

/// <summary>
/// The outcome of the upload of a supplier file.
/// </summary>
/// <param name="Invoices">The received invoices, absent for a preview.</param>
/// <param name="SignatureVerified">Whether the signature verifies, <see langword="null"/> for an unsigned file.</param>
/// <param name="PreviewHtml">The readable form of the file.</param>
public sealed record SdiPassiveImportDto(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ReceivedPassiveInvoiceDto>? Invoices,
    bool? SignatureVerified,
    string PreviewHtml);
