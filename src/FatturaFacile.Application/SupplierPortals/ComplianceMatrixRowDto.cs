// <copyright file="ComplianceMatrixRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A required document and the state of the latest one the supplier sent.</summary>
/// <param name="RequirementId">The requirement.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="IsMandatory">Whether it is mandatory.</param>
/// <param name="RequiresExpiry">Whether it expires.</param>
/// <param name="State">missing, pending_verification, valid, expiring, expired or rejected.</param>
/// <param name="SubmissionId">The latest document.</param>
/// <param name="DocumentNumber">Its number.</param>
/// <param name="IssuedAt">Issue date.</param>
/// <param name="ExpiresAt">Expiry date.</param>
/// <param name="DaysToExpiry">Days left.</param>
/// <param name="RejectionReason">Why it was refused.</param>
public sealed record ComplianceMatrixRowDto(Guid RequirementId, string Code, string Name, bool IsMandatory, bool RequiresExpiry, string State, Guid? SubmissionId, string? DocumentNumber, DateOnly? IssuedAt, DateOnly? ExpiresAt, int? DaysToExpiry, string? RejectionReason);
