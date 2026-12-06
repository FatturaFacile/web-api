// <copyright file="AgingCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The aging of the open items of one customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Buckets">The open amount by bucket.</param>
/// <param name="TotalOpen">The total open amount.</param>
/// <param name="TotalOverdue">The overdue amount.</param>
/// <param name="Items">The number of open items.</param>
/// <param name="CustomerName">The name of the customer.</param>
public sealed record AgingCustomerDto(
    Guid CustomerId,
    IReadOnlyDictionary<string, string> Buckets,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    int Items,
    string? CustomerName);
