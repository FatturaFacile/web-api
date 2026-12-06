// <copyright file="ListDataBreachIncidentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Lists the data breach incidents, newest detection first ("GET /api/v1/privacy/breaches").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListDataBreachIncidentsQuery(GridRequest Grid) : IQuery<GridResult<DataBreachIncidentDto>>;
