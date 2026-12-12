// <copyright file="ListEffectsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Lists the effects, earliest due first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Filters">The module filters.</param>
public sealed record ListEffectsQuery(GridRequest Grid, EffectFilters Filters) : IQuery<GridResult<EffectDto>>;
