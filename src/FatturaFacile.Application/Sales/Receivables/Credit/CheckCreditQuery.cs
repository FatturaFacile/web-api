// <copyright file="CheckCreditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Checks the credit of an operation: an order confirmation or a delivery note issue
/// ("GET /api/v1/invoicing/receivables/credit-check"). The query string values arrive as text and are validated.
/// </summary>
/// <param name="CustomerId">The customer; <see cref="Guid.Empty"/> when the value is not an identifier.</param>
/// <param name="Scope">The operation, "order" (default) or "delivery_note".</param>
/// <param name="Amount">The amount the operation adds to the exposure (default zero).</param>
public sealed record CheckCreditQuery(Guid? CustomerId, string? Scope, string? Amount) : IQuery<CreditDecisionDto>;
