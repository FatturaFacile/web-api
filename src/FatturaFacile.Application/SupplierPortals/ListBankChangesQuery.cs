// <copyright file="ListBankChangesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists bank detail changes, newest first.</summary>
/// <param name="Status">The status.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListBankChangesQuery(string? Status, Guid? SupplierId, int? Page, int? PerPage) : IRequest<GridPagedResult<SupplierBankChangeDto>>;
