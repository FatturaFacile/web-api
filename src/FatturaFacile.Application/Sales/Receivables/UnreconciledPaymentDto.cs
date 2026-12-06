// <copyright file="UnreconciledPaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A payment received from a customer that is not tied to an invoice and is not fully allocated yet.
/// </summary>
/// <param name="LedgerEntryId">The payment entry of the customer ledger.</param>
/// <param name="Reference">The reference of the payment.</param>
/// <param name="Date">The date of the payment.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Amount">The amount of the payment.</param>
/// <param name="Unallocated">The part still to be allocated.</param>
public sealed record UnreconciledPaymentDto(
    Guid LedgerEntryId,
    string? Reference,
    DateOnly Date,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal Amount,
    [property: FixedScaleDecimal(2)] decimal Unallocated);
