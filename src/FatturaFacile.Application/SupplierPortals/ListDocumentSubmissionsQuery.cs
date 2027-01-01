// <copyright file="ListDocumentSubmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists submitted documents.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Status">The status.</param>
/// <param name="Page">The page.</param>
/// <param name="RequirementId">The requirement.</param>
/// <param name="ExpiringWithinDays">Only documents expiring within these days.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListDocumentSubmissionsQuery(Guid? SupplierId, string? Status, int? Page, int? PerPage, Guid? RequirementId = null, int? ExpiringWithinDays = null) : IRequest<GridPagedResult<DocumentSubmissionDto>>;
