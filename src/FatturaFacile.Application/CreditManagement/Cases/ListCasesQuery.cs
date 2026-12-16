// <copyright file="ListCasesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Lists the collection cases, the latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Status">The status to keep, as sent.</param>
/// <param name="CustomerId">The customer to keep, as sent.</param>
/// <param name="CollectorId">The collector to keep, as sent.</param>
/// <param name="Priority">The priority to keep, as sent.</param>
public sealed record ListCasesQuery(GridRequest Grid, string? Status, string? CustomerId, string? CollectorId, string? Priority) : IQuery<GridResult<CollectionCaseDto>>;
