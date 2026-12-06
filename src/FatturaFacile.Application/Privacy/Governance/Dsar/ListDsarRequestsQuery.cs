// <copyright file="ListDsarRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Lists the data subject requests, closest deadline first ("GET /api/v1/privacy/dsar").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">Restricts the requests to a status, when not blank.</param>
public sealed record ListDsarRequestsQuery(GridRequest Grid, string? Status = null) : IQuery<GridResult<DsarRequestDto>>;
