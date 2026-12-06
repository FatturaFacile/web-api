// <copyright file="ListCustomerSubledgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// Lists the open items of the customer subledger by due date.
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, filters, column values).</param>
/// <param name="CustomerId">The customer filter, when any.</param>
/// <param name="Status">The status filter, when any.</param>
public sealed record ListCustomerSubledgerQuery(GridRequest Grid, Guid? CustomerId = null, string? Status = null)
    : IQuery<GridResult<CustomerSubledgerItemDto>>;
