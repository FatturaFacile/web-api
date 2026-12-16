// <copyright file="ListCurrencyFxRevaluationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Lists the revaluations, the latest period first.</summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListCurrencyFxRevaluationsQuery(GridRequest Grid) : IQuery<GridResult<CurrencyFxRevaluationDto>>;
