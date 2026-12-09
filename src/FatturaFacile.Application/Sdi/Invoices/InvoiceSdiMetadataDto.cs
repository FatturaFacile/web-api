// <copyright file="InvoiceSdiMetadataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The SDI state of an invoice, without the file.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="TransmissionFormat">The transmission format.</param>
/// <param name="SdiIdentifier">The identifier of the transmission.</param>
/// <param name="SdiStatus">The SDI status.</param>
/// <param name="FileName">The file name.</param>
/// <param name="SentAt">When the file was sent.</param>
/// <param name="DeliveredAt">When the file was delivered.</param>
/// <param name="TransmissionClaimedAt">When a request took the invoice to send it.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last change.</param>
public sealed record InvoiceSdiMetadataDto(
    Guid Id,
    Guid? TenantId,
    Guid InvoiceId,
    string TransmissionFormat,
    string? SdiIdentifier,
    string SdiStatus,
    string? FileName,
    DateTime? SentAt,
    DateTime? DeliveredAt,
    DateTime? TransmissionClaimedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
