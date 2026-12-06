// <copyright file="GetReceivablesCreditStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Gets the credit position of a customer: the limit in force, the exposure, the utilization, the block state and the
/// overrides ("GET /api/v1/invoicing/receivables/customers/{customerId}/credit").
/// </summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetReceivablesCreditStatusQuery(Guid CustomerId) : IQuery<CustomerCreditStatusDto>;
