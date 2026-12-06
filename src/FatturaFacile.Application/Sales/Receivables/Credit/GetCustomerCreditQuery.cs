// <copyright file="GetCustomerCreditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Evaluates and returns the credit profile of a customer ("GET /api/v1/invoicing/customer-credit/{customerId}").
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetCustomerCreditQuery(Guid CustomerId) : IQuery<CustomerCreditProfileDto>;
