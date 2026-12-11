// <copyright file="DepositDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// An earnest money or security deposit of a chain (Laravel "DepositResource").
/// </summary>
/// <param name="Id">The deposit.</param>
/// <param name="ChainId">The chain.</param>
/// <param name="InstallmentId">The installment that asked for it.</param>
/// <param name="DepositType">The kind of deposit.</param>
/// <param name="ReceiptNumber">The number of the receipt.</param>
/// <param name="IssueDate">The date of the receipt.</param>
/// <param name="PaymentDate">The day the money came in.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="VatExemptionCode">The VAT exemption code.</param>
/// <param name="MarcaDaBolloApplied">Whether the receipt bears the stamp duty.</param>
/// <param name="MarcaDaBolloAmount">The stamp duty.</param>
/// <param name="PaymentAccount">The account the money moves on.</param>
/// <param name="Status">The status.</param>
/// <param name="ConvertedInvoiceId">The advance invoice an imputed deposit became.</param>
/// <param name="JournalEntryId">The ledger entry of the receipt.</param>
/// <param name="ResolutionJournalEntryId">The ledger entry of the resolution.</param>
/// <param name="Resolution">The resolution.</param>
/// <param name="ResolvedAt">The day it was resolved.</param>
/// <param name="PenaltyAmount">The penalty of a double refund.</param>
/// <param name="Notes">The notes.</param>
public sealed record DepositDto(
    Guid Id,
    Guid ChainId,
    Guid? InstallmentId,
    string DepositType,
    string ReceiptNumber,
    DateOnly IssueDate,
    DateOnly? PaymentDate,
    [property: FixedScaleDecimal(2)] decimal Amount,
    string Currency,
    string? VatExemptionCode,
    bool MarcaDaBolloApplied,
    [property: FixedScaleDecimal(2)] decimal MarcaDaBolloAmount,
    string PaymentAccount,
    string Status,
    Guid? ConvertedInvoiceId,
    Guid? JournalEntryId,
    Guid? ResolutionJournalEntryId,
    string? Resolution,
    DateOnly? ResolvedAt,
    [property: FixedScaleDecimal(2)] decimal PenaltyAmount,
    string? Notes)
{
    /// <summary>Presents a deposit.</summary>
    /// <param name="deposit">The deposit.</param>
    /// <returns>The deposit as shown.</returns>
    public static DepositDto From(EarnestAndSecurityDeposit deposit)
    {
        ArgumentNullException.ThrowIfNull(deposit);
        return new DepositDto(
            deposit.Id,
            deposit.ChainId,
            deposit.InstallmentId,
            deposit.DepositType,
            deposit.ReceiptNumber,
            deposit.IssueDate,
            deposit.PaymentDate,
            deposit.Amount,
            deposit.Currency,
            deposit.VatExemptionCode,
            deposit.MarcaDaBolloApplied,
            deposit.MarcaDaBolloAmount,
            deposit.PaymentAccount,
            deposit.Status,
            deposit.ConvertedInvoiceId,
            deposit.JournalEntryId,
            deposit.ResolutionJournalEntryId,
            deposit.Resolution,
            deposit.ResolvedAt,
            deposit.PenaltyAmount,
            deposit.Notes);
    }
}
