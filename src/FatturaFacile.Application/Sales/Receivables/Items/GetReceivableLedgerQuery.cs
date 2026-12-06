// <copyright file="GetReceivableLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reads the receivables ledger of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Filter">The validated filters.</param>
public sealed record GetReceivableLedgerQuery(Guid CustomerId, ReceivablesFilter Filter) : IQuery<ReceivableLedgerDto>;
