// <copyright file="BlockedCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A customer blocked by the credit policy.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Reason">Why the customer is blocked.</param>
/// <param name="Exposure">The projected exposure.</param>
/// <param name="Limit">The granted limit.</param>
public sealed record BlockedCustomerDto(
    Guid CustomerId,
    string? Reason,
    [property: FixedScaleDecimal(2)] decimal Exposure,
    [property: FixedScaleDecimal(2)] decimal Limit);
