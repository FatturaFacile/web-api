// <copyright file="DossierRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A required document and where the supplier stands with it.</summary>
/// <param name="Requirement">The requirement.</param>
/// <param name="Status">APPROVED, PENDING_REVIEW, REJECTED, EXPIRED or MISSING.</param>
/// <param name="Reason">Why it is not satisfied: missing, rejected or expired.</param>
/// <param name="IsBlocking">Whether it stops orders and payments.</param>
/// <param name="DaysToExpiry">The days left.</param>
/// <param name="Override">The override that lifts the block.</param>
/// <param name="Document">The document that counts.</param>
/// <param name="PendingRenewal">A newer document waiting for review.</param>
public sealed record DossierRowDto(DossierRequirementDto Requirement, string Status, string? Reason, bool IsBlocking, int? DaysToExpiry, ComplianceOverrideDto? Override, DocumentSubmissionDto? Document, DocumentSubmissionDto? PendingRenewal);
