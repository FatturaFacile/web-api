// <copyright file="WarrantyClaimDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// A warranty claim with the unit of its warranty and the number of its return authorisation (Laravel "WarrantyClaimResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ClaimNumber">The claim number.</param>
/// <param name="WarrantyId">The warranty.</param>
/// <param name="SerialNumber">The serial number of the warranty.</param>
/// <param name="LotNumber">The lot number of the warranty.</param>
/// <param name="RmaId">The return authorisation.</param>
/// <param name="RmaNumber">The number of the return authorisation.</param>
/// <param name="ClaimDate">The day of the claim.</param>
/// <param name="Description">What the customer claims.</param>
/// <param name="Status">The status.</param>
/// <param name="IsValid">Whether the warranty covered the claim date.</param>
/// <param name="ValidityNote">Why the warranty did not cover the date.</param>
/// <param name="DecisionNotes">The notes of the decision.</param>
/// <param name="DecidedAt">When the claim was accepted or refused.</param>
/// <param name="ResolvedAt">When the claim was settled.</param>
/// <param name="CreatedAt">When the record was created.</param>
/// <param name="UpdatedAt">When the record was last changed.</param>
public sealed record WarrantyClaimDto(
    Guid Id,
    string ClaimNumber,
    Guid WarrantyId,
    string? SerialNumber,
    string? LotNumber,
    Guid? RmaId,
    string? RmaNumber,
    DateOnly ClaimDate,
    string Description,
    string Status,
    bool IsValid,
    string? ValidityNote,
    string? DecisionNotes,
    DateTime? DecidedAt,
    DateTime? ResolvedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
