// <copyright file="SdiOutboundLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// One transmission to the SDI channel.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="Provider">The channel.</param>
/// <param name="Action">What was done.</param>
/// <param name="Status">"success" or "failed".</param>
/// <param name="SdiUuid">The identifier of the transmission.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Response">The answer of the channel.</param>
/// <param name="Error">Why the channel refused the file.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last change.</param>
public sealed record SdiOutboundLogDto(
    Guid Id,
    Guid? TenantId,
    Guid? InvoiceId,
    string Provider,
    string Action,
    string Status,
    string? SdiUuid,
    string? FileName,
    JsonElement? Response,
    string? Error,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
