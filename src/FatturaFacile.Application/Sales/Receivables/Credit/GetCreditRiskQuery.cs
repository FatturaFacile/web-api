// <copyright file="GetCreditRiskQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Gets the composite credit risk of a customer ("GET /api/v1/invoicing/receivables/customers/{customerId}/risk").
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetCreditRiskQuery(Guid CustomerId) : IQuery<CreditRiskDto>;
