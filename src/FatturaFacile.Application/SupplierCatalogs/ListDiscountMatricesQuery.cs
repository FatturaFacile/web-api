// <copyright file="ListDiscountMatricesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Lists the discount rules.</summary>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="RuleType">The rule type.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListDiscountMatricesQuery(Guid? SupplierId, string? RuleType, string? Search, int? Page, int? PerPage) : IRequest<GridPagedResult<DiscountMatrixDto>>;
