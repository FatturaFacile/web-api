// <copyright file="GetCustomerStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the statement of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Filter">The validated filters (from, to, currency).</param>
public sealed record GetCustomerStatementQuery(Guid CustomerId, ReceivablesFilter Filter) : IQuery<CustomerStatementDto>;
