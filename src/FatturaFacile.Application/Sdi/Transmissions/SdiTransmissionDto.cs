// <copyright file="SdiTransmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sdi.Transmissions;

/// <summary>
/// One transmission of the history.
/// </summary>
/// <param name="Id">The SDI state row.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The invoice number.</param>
/// <param name="InvoiceDate">The invoice date.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SdiStatus">The SDI status.</param>
/// <param name="SdiIdentifier">The identifier of the transmission.</param>
/// <param name="FileName">The file name.</param>
/// <param name="SentAt">When it was sent.</param>
/// <param name="DeliveredAt">When it was delivered.</param>
/// <param name="LastError">The last provider error of a failed transmission.</param>
/// <param name="CanRetry">Whether the invoice can be sent again.</param>
public sealed record SdiTransmissionDto(
    Guid Id,
    Guid InvoiceId,
    string InvoiceNumber,
    DateOnly InvoiceDate,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    string Currency,
    string SdiStatus,
    string? SdiIdentifier,
    string? FileName,
    DateTime? SentAt,
    DateTime? DeliveredAt,
    string? LastError,
    bool CanRetry);
