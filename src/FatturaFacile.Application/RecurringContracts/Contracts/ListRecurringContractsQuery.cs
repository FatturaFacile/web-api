// <copyright file="ListRecurringContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Lists the recurring contracts as a grid page, narrowed by the filters of the legacy API.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The legacy filters.</param>
public sealed record ListRecurringContractsQuery(GridRequest Grid, RecurringContractFilter Filter) : IQuery<GridResult<RecurringContractDto>>;
