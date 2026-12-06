// <copyright file="GetCustomerLedgerAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Computes the aging of the invoices of a customer ledger.
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetCustomerLedgerAgingQuery(Guid CustomerId) : IQuery<CustomerLedgerAgingDto>;
