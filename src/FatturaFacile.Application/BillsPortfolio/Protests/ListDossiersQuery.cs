// <copyright file="ListDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Lists the protest cases, latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Filters">The module filters.</param>
public sealed record ListDossiersQuery(GridRequest Grid, DossierFilters Filters) : IQuery<GridResult<DossierDto>>;
