// <copyright file="ListCustomerCreditLimitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Lists the credit limits of a customer over time, the ones starting latest first
/// ("GET /api/v1/invoicing/receivables/customers/{customerId}/credit-limits").
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record ListCustomerCreditLimitsQuery(Guid CustomerId) : IQuery<IReadOnlyList<CreditLimitDto>>;
