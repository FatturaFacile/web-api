// <copyright file="UnpaidMatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>A return matched to a receivable.</summary>
/// <param name="EndToEndId">The reference.</param>
/// <param name="RemittanceItemId">The receivable.</param>
/// <param name="BatchId">The remittance.</param>
/// <param name="BatchNumber">Its number.</param>
/// <param name="InstallmentId">The installment.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ReasonCode">The ISO reason.</param>
/// <param name="ReasonSource">The code list of the bank.</param>
/// <param name="BankCharges">The bank charges.</param>
/// <param name="CustomerFault">Whether the reason is a fault of the customer.</param>
public sealed record UnpaidMatchDto(
    string EndToEndId,
    Guid RemittanceItemId,
    Guid BatchId,
    int BatchNumber,
    Guid InstallmentId,
    Guid CustomerId,
    decimal Amount,
    string ReasonCode,
    string ReasonSource,
    decimal BankCharges,
    bool CustomerFault);
