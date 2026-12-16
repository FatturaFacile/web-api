// <copyright file="ListDisputesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Lists the disputes, the latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Status">The status to keep, as sent.</param>
/// <param name="CustomerId">The customer to keep, as sent.</param>
/// <param name="CaseId">The case to keep, as sent.</param>
public sealed record ListDisputesQuery(GridRequest Grid, string? Status, string? CustomerId, string? CaseId) : IQuery<GridResult<DisputeDto>>;
