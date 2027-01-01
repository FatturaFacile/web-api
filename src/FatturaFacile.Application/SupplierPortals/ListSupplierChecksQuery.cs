// <copyright file="ListSupplierChecksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists verifications, newest first.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CheckType">The kind.</param>
/// <param name="Result">The result.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListSupplierChecksQuery(Guid? SupplierId, string? CheckType, string? Result, int? Page, int? PerPage) : IRequest<GridPagedResult<SupplierCheckDto>>;
