// <copyright file="ListAuthorizationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A page of authorizations.
/// </summary>
/// <param name="RegimeType">Regime filter.</param>
/// <param name="AeoStatus">AEO filter.</param>
/// <param name="IsActive">Active filter.</param>
/// <param name="Search">Text in the codes and references.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListAuthorizationsQuery(string? RegimeType, string? AeoStatus, bool? IsActive, string? Search, int Page, int PerPage)
    : IRequest<GridPagedResult<AuthorizationDto>>;
