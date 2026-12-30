// <copyright file="ListVatRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Rows of the IVA warehouse register in progressive order.
/// </summary>
/// <param name="AuthorizationId">Authorization filter.</param>
/// <param name="MovementType">Movement type filter.</param>
/// <param name="ProductId">Product filter.</param>
/// <param name="DateFrom">First day included.</param>
/// <param name="DateTo">Last day included.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListVatRegisterQuery(
    Guid? AuthorizationId,
    string? MovementType,
    Guid? ProductId,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int Page,
    int PerPage) : IRequest<GridPagedResult<VatRegisterDto>>;
