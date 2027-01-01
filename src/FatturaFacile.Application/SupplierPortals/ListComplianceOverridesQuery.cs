// <copyright file="ListComplianceOverridesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The emergency overrides, newest first.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Active">Only those in force.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListComplianceOverridesQuery(Guid? SupplierId, bool Active, int? Page, int? PerPage) : IRequest<GridPagedResult<ComplianceOverrideDto>>;
