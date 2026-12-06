// <copyright file="RfqInvitationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A supplier invitation as the API shows it (Laravel "RfqInvitationResource").
/// </summary>
/// <param name="Id">The invitation identifier.</param>
/// <param name="RfqId">The RFQ.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="SupplierCode">The supplier code.</param>
/// <param name="SupplierRating">The supplier rating grade.</param>
/// <param name="Status">The status.</param>
/// <param name="TokenExpiresAt">When the portal link expires.</param>
/// <param name="InvitedAt">When the supplier was invited.</param>
/// <param name="FirstViewedAt">When the supplier first opened the portal.</param>
/// <param name="SubmittedAt">When the bid was submitted.</param>
/// <param name="RespondedAt">When the supplier answered.</param>
/// <param name="DeclinedReason">The reason of a refusal.</param>
/// <param name="NotifiedOutcomeAt">When the outcome was notified.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record RfqInvitationDto(
    Guid Id,
    Guid RfqId,
    Guid SupplierId,
    string? SupplierName,
    string? SupplierCode,
    string? SupplierRating,
    string Status,
    DateTime? TokenExpiresAt,
    DateTime? InvitedAt,
    DateTime? FirstViewedAt,
    DateTime? SubmittedAt,
    DateTime? RespondedAt,
    string? DeclinedReason,
    DateTime? NotifiedOutcomeAt);
