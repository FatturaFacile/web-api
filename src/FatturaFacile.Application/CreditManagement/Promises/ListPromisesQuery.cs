// <copyright file="ListPromisesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Lists the promises to pay by promised day.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="CaseId">The case to keep, as sent.</param>
/// <param name="Status">The status to keep, as sent.</param>
public sealed record ListPromisesQuery(GridRequest Grid, string? CaseId, string? Status) : IQuery<GridResult<PromiseToPayDto>>;
