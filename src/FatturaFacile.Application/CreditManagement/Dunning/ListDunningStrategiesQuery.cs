// <copyright file="ListDunningStrategiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Lists the dunning strategies with their steps, the default one first.</summary>
/// <param name="Grid">The paging and column filters.</param>
public sealed record ListDunningStrategiesQuery(GridRequest Grid) : IQuery<GridResult<DunningStrategyDto>>;
