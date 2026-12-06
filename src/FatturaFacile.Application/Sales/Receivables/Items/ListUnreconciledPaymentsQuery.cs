// <copyright file="ListUnreconciledPaymentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Lists the payments of a customer that are not fully allocated.
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record ListUnreconciledPaymentsQuery(Guid CustomerId) : IQuery<IReadOnlyList<UnreconciledPaymentDto>>;
