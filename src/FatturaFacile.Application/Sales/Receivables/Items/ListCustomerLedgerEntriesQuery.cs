// <copyright file="ListCustomerLedgerEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Lists the ledger entries of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomerLedgerEntriesQuery(Guid CustomerId, GridRequest Grid) : IQuery<GridResult<CustomerLedgerEntryDto>>;
