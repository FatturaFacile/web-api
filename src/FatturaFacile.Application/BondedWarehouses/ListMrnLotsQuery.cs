// <copyright file="ListMrnLotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A page of bonded lots, newest entry first.
/// </summary>
/// <param name="Mrn">Part of the MRN.</param>
/// <param name="Taric">Start of the TARIC code.</param>
/// <param name="Origin">Country of origin.</param>
/// <param name="Status">Customs status.</param>
/// <param name="AuthorizationId">Authorization.</param>
/// <param name="ProductId">Product.</param>
/// <param name="DeclarationType">Declaration type.</param>
/// <param name="RegimeType">Regime of the authorization.</param>
/// <param name="HasBalance">Only lots with a balance.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListMrnLotsQuery(
    string? Mrn,
    string? Taric,
    string? Origin,
    string? Status,
    Guid? AuthorizationId,
    Guid? ProductId,
    string? DeclarationType,
    string? RegimeType,
    bool HasBalance,
    int Page,
    int PerPage) : IRequest<GridPagedResult<MrnLotDto>>;
