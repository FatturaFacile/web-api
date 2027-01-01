// <copyright file="ListComplianceSuppliersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The compliance of the suppliers with an onboarding.</summary>
/// <param name="Blocked">Only blocked or only compliant ones.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListComplianceSuppliersQuery(bool? Blocked, int? Page, int? PerPage) : IRequest<GridPagedResult<ComplianceSupplierSummaryDto>>;
