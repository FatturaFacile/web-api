// <copyright file="CustomerLedgerAgingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The aging of the sub-ledger of a customer.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="AgingBuckets">The amounts by bucket.</param>
public sealed record CustomerLedgerAgingDto(
    Guid CustomerId,
    Guid? TenantId,
    LedgerAgingBucketsDto AgingBuckets);
