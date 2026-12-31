// <copyright file="ListCguLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Engagements and releases of the guarantee, newest first.
/// </summary>
/// <param name="AuthorizationId">Authorization filter.</param>
/// <param name="Direction">Direction filter.</param>
/// <param name="DateFrom">First day included.</param>
/// <param name="DateTo">Last day included.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListCguLedgerQuery(
    Guid? AuthorizationId,
    string? Direction,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int Page,
    int PerPage) : IRequest<GridPagedResult<CguLedgerDto>>;
