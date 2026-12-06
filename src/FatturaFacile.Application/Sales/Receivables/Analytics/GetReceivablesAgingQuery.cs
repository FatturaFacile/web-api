// <copyright file="GetReceivablesAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the aging of the receivables of the tenant or of one customer.
/// </summary>
/// <param name="CustomerId">Restricts the aging to a customer.</param>
/// <param name="Currency">The currency; the default currency of the tenant when empty.</param>
public sealed record GetReceivablesAgingQuery(Guid? CustomerId = null, string? Currency = null) : IQuery<ReceivablesAgingDto>;
