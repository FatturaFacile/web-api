// <copyright file="SalesLineContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// What the discount policies look at on a sales line.
/// </summary>
/// <param name="ProductId">The product of the line.</param>
/// <param name="ContactId">The customer of the document.</param>
/// <param name="CustomerGroupId">The customer group of the customer, when known.</param>
/// <param name="Quantity">The line quantity.</param>
/// <param name="OrderAmount">The order amount, when known.</param>
/// <param name="ExplicitPolicyId">The policy named on the document, when any.</param>
public sealed record SalesLineContext(
    Guid ProductId,
    Guid? ContactId,
    Guid? CustomerGroupId,
    decimal Quantity,
    decimal? OrderAmount,
    Guid? ExplicitPolicyId);
