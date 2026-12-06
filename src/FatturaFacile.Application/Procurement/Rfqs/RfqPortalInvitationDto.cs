// <copyright file="RfqPortalInvitationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The invitation part of the bidding portal view.
/// </summary>
/// <param name="Id">The invitation.</param>
/// <param name="SupplierId">The invited supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Status">The status.</param>
/// <param name="TokenExpiresAt">When the link expires.</param>
/// <param name="FirstViewedAt">When the supplier first opened the link.</param>
/// <param name="SubmittedAt">When the supplier submitted a bid.</param>
/// <param name="DeclinedReason">Why the supplier declined.</param>
public sealed record RfqPortalInvitationDto(
    Guid Id,
    Guid SupplierId,
    string? SupplierName,
    string Status,
    DateTime? TokenExpiresAt,
    DateTime? FirstViewedAt,
    DateTime? SubmittedAt,
    string? DeclinedReason);
