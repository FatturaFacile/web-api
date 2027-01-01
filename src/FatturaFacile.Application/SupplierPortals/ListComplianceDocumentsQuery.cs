// <copyright file="ListComplianceDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The documents of the suppliers by verification status.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="RequirementId">The requirement.</param>
/// <param name="VerificationStatus">PENDING_REVIEW, APPROVED, REJECTED, EXPIRED or SUPERSEDED.</param>
/// <param name="Criticality">BLOCKING or WARNING.</param>
/// <param name="ExpiringWithinDays">Approved documents expiring within the days.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListComplianceDocumentsQuery(Guid? SupplierId, Guid? RequirementId, string? VerificationStatus, string? Criticality, int? ExpiringWithinDays, int? Page, int? PerPage) : IRequest<GridPagedResult<DocumentSubmissionDto>>;
